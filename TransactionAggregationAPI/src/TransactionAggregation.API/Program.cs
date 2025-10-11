using AspNetCoreRateLimit;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using TransactionAggregation.API.Configuration;
using TransactionAggregation.API.Middleware;
using TransactionAggregation.API.Services;
using TransactionAggregation.Infrastructure.DependencyInjection;

// ============================================================================
// Transaction Aggregation API - Financial Platform
// Architecture: Clean Architecture + CQRS + JWT Security
// Author: DarrenNaidoo_capitec
// Date: 2025-10-11
// ============================================================================

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("================================================");
    Log.Information("Starting Transaction Aggregation API");
    Log.Information("Security: JWT Bearer Token Authentication");
    Log.Information("================================================");

    var builder = WebApplication.CreateBuilder(args);

    // ========================================================================
    // LOGGING CONFIGURATION
    // ========================================================================
    builder.Host.UseSerilog((context, config) =>
        config.ReadFrom.Configuration(context.Configuration));

    // ========================================================================
    // JWT AUTHENTICATION & AUTHORIZATION
    // ========================================================================

    var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
    if (jwtSettings == null || string.IsNullOrEmpty(jwtSettings.SecretKey))
    {
        throw new InvalidOperationException("JWT settings are not configured properly");
    }

    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
    builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

        options.SaveToken = true;
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment(); // HTTPS in production
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = jwtSettings.ValidateIssuer,
            ValidateAudience = jwtSettings.ValidateAudience,
            ValidateLifetime = jwtSettings.ValidateLifetime,
            ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero // No tolerance for expired tokens
        };

        // JWT event handlers for logging
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Log.Warning(
                    "JWT authentication failed: {Error} - Path: {Path}, IP: {IpAddress}",
                    context.Exception.Message,
                    context.Request.Path,
                    context.HttpContext.Connection.RemoteIpAddress);
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                var userId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                Log.Debug("JWT token validated successfully for user: {UserId}", userId);
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                Log.Warning(
                    "JWT challenge issued - Path: {Path}, Error: {Error}",
                    context.Request.Path,
                    context.ErrorDescription);
                return Task.CompletedTask;
            }
        };
    });

    // Authorization policies
    builder.Services.AddAuthorization(options =>
    {
        // Policy: User must be authenticated
        options.AddPolicy("Authenticated", policy =>
            policy.RequireAuthenticatedUser());

        // Policy: Can read transactions
        options.AddPolicy("CanReadTransactions", policy =>
            policy.RequireClaim("permission", "transactions.read", "transactions.*"));

        // Policy: Can write/modify transactions
        options.AddPolicy("CanWriteTransactions", policy =>
            policy.RequireClaim("permission", "transactions.write", "transactions.*"));

        // Policy: Can refresh transactions from sources
        options.AddPolicy("CanRefreshTransactions", policy =>
            policy.RequireClaim("permission", "transactions.refresh", "transactions.*"));

        // Policy: Must be Developer or Admin role
        options.AddPolicy("DeveloperOrAdmin", policy =>
            policy.RequireRole("Developer", "Admin"));

        // Policy: Must be Admin
        options.AddPolicy("AdminOnly", policy =>
            policy.RequireRole("Admin"));
    });

    // ========================================================================
    // RATE LIMITING (DoS Protection)
    // ========================================================================
    builder.Services.AddMemoryCache();
    builder.Services.Configure<IpRateLimitOptions>(
        builder.Configuration.GetSection("IpRateLimiting"));
    builder.Services.AddInMemoryRateLimiting();
    builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

    // ========================================================================
    // CORS CONFIGURATION
    // ========================================================================
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("DefaultCorsPolicy", policy =>
        {
            var allowedOrigins = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>() ?? Array.Empty<string>();

            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .WithExposedHeaders(
                      "X-Correlation-ID",
                      "X-Process-Time",
                      "Authorization")
                  .AllowCredentials();
        });
    });

    // ========================================================================
    // APPLICATION SERVICES
    // ========================================================================

    // Infrastructure (Database, Repositories, Data Sources)
    builder.Services.AddInfrastructure(builder.Configuration);

    // MediatR (CQRS)
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(
            typeof(TransactionAggregation.Application.Queries.GetTransactionsQuery).Assembly));

    // FluentValidation
    builder.Services.AddValidatorsFromAssembly(
        typeof(TransactionAggregation.Application.Validators.GetTransactionsQueryValidator).Assembly);

    // Controllers
    builder.Services.AddControllers();

    // Health Checks
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<TransactionAggregation.Infrastructure.Persistence.TransactionDbContext>("database");

    // ========================================================================
    // API DOCUMENTATION (Swagger/OpenAPI)
    // ========================================================================
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Transaction Aggregation API",
        Version = "v1.0",
        Description = @"
**Financial Transaction Aggregation Platform**

A production-grade REST API demonstrating enterprise backend engineering principles for financial institutions.

## 🔐 Authentication

This API uses **JWT Bearer Token** authentication.

### How to Authenticate:

1. **Get Test Users**: `GET /api/v1/auth/test-users`
2. **Login**: `POST /api/v1/auth/login` with credentials
3. **Copy Access Token** from response
4. **Click ""Authorize"" button** below (green lock icon)
5. **Enter**: `Bearer {your_access_token}`
6. **Try endpoints** - you're now authenticated!

### Demo Credentials:
- Username: `john.developer` | Password: `Demo@2025` | Role: Developer
- Username: `jane.admin` | Password: `Demo@2025` | Role: Admin  
- Username: `bob.analyst` | Password: `Demo@2025` | Role: Analyst

## 🏗️ Architecture

- **Clean Architecture** (Domain, Application, Infrastructure, API)
- **CQRS Pattern** (MediatR for commands/queries)
- **Repository Pattern** (Data access abstraction)
- **JWT Security** (Role-based access control)
- **Rate Limiting** (DoS protection)
- **Audit Logging** (Serilog structured logs)

## 🚀 Key Features

- Multi-source transaction aggregation (parallel processing)
- Automatic duplicate detection
- Transaction categorization (ISO 18245 MCC codes)
- Advanced filtering and pagination
- Comprehensive audit trail
- Health checks for monitoring
",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Engineering Team",
            Email = "engineering@transactionaggregator.local"
        }
    });

    // JWT Bearer authentication in Swagger UI
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "Authorization",
        Description = @"
JWT Authorization header using the Bearer scheme.

**Instructions:**
1. Login via POST `/api/v1/auth/login`
2. Copy the `accessToken` from the response
3. Click 'Authorize' button below
4. Enter: `Bearer {your_token}` 
5. Click 'Authorize' and 'Close'
"
    });

        options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });

        // Enable XML comments if available
        var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }
    });

    // ========================================================================
    // BUILD APPLICATION
    // ========================================================================
    var app = builder.Build();

    // ========================================================================
    // MIDDLEWARE PIPELINE (Order is critical!)
    // ========================================================================

    // 1. Exception handling (must be first to catch all errors)
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // 2. Correlation ID (for distributed tracing)
    app.UseMiddleware<CorrelationIdMiddleware>();

    // 3. Request logging (audit trail)
    app.UseMiddleware<RequestLoggingMiddleware>();

    // 4. Swagger UI (always available for development/testing)
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Transaction Aggregation API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Transaction Aggregation API - Interactive Documentation";
        options.DisplayRequestDuration();
        options.EnableDeepLinking();
        options.EnableFilter();
        options.ShowExtensions();
    });

    // 5. HTTPS Redirection (production only)
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }

    // 6. CORS
    app.UseCors("DefaultCorsPolicy");

    // 7. Rate Limiting (before authentication)
    app.UseIpRateLimiting();

    // 8. Serilog Request Logging
    app.UseSerilogRequestLogging(options =>
    {
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].ToString());

            var userId = httpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                diagnosticContext.Set("UserId", userId);
            }
        };
    });

    // 9. Routing
    app.UseRouting();

    // 10. Authentication (verify JWT token)
    app.UseAuthentication();

    // 11. Authorization (check permissions)
    app.UseAuthorization();

    // 12. Map Controllers
    app.MapControllers();

    // 13. Health Checks
    app.MapHealthChecks("/health");

    // ========================================================================
    // STARTUP INFORMATION
    // ========================================================================
    var environment = app.Environment.EnvironmentName;
    var baseUrl = app.Environment.IsDevelopment() ? "http://localhost:5175" : "https://api.transactionaggregator.local";

    Log.Information("================================================");
    Log.Information("✅ Transaction Aggregation API Started Successfully");
    Log.Information("================================================");
    Log.Information("Environment: {Environment}", environment);
    Log.Information("Base URL: {BaseUrl}", baseUrl);
    Log.Information("");
    Log.Information("📚 Documentation:");
    Log.Information("  Swagger UI: {BaseUrl}/swagger", baseUrl);
    Log.Information("  OpenAPI Spec: {BaseUrl}/swagger/v1/swagger.json", baseUrl);
    Log.Information("");
    Log.Information("🏥 Health Checks:");
    Log.Information("  Health: {BaseUrl}/health", baseUrl);
    Log.Information("  Database: {BaseUrl}/health/database", baseUrl);
    Log.Information("");
    Log.Information("🔐 Authentication:");
    Log.Information("  Test Users: GET {BaseUrl}/api/v1/auth/test-users", baseUrl);
    Log.Information("  Login: POST {BaseUrl}/api/v1/auth/login", baseUrl);
    Log.Information("  Current User: GET {BaseUrl}/api/v1/auth/me", baseUrl);
    Log.Information("  Demo Password: Demo@2025 (all users)");
    Log.Information("");
    Log.Information("🔒 Security Features:");
    Log.Information("  ✅ JWT Bearer Token Authentication");
    Log.Information("  ✅ Role-Based Access Control (RBAC)");
    Log.Information("  ✅ Rate Limiting (100 req/min general, 10 req/min refresh)");
    Log.Information("  ✅ CORS Enabled");
    Log.Information("  ✅ Correlation ID Tracking");
    Log.Information("  ✅ Comprehensive Audit Logging");
    Log.Information("");
    Log.Information("🏗️ Architecture:");
    Log.Information("  ✅ Clean Architecture (4 layers)");
    Log.Information("  ✅ CQRS with MediatR");
    Log.Information("  ✅ Repository Pattern");
    Log.Information("  ✅ PostgreSQL Database");
    Log.Information("  ✅ Docker Compose Infrastructure");
    Log.Information("================================================");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "❌ Application terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}