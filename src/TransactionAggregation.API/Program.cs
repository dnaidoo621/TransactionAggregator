using AspNetCoreRateLimit;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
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
    // CONFIGURATION - Load merchant data from separate file
    // ========================================================================
    builder.Configuration.AddJsonFile(
        "merchantdata.json",
        optional: true,
        reloadOnChange: true);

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
    builder.Services.Configure<DemoUsersConfiguration>(builder.Configuration.GetSection(DemoUsersConfiguration.SectionName));
    builder.Services.Configure<PaginationConfiguration>(builder.Configuration.GetSection(PaginationConfiguration.SectionName));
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

## Authentication

This API uses **JWT Bearer Token** authentication.

### How to Authenticate:

1. **Get Test Users**: `GET /api/v1/auth/test-users` (optional)
2. **Login**: `POST /api/v1/auth/login` with credentials
3. **Copy the Access Token** from the response (just the token value)
4. **Click the ""Authorize"" button** below (🔓 green lock icon at the top right)
5. **Paste the token** directly into the value field (do NOT type 'Bearer')
6. **Click ""Authorize""** then **""Close""**
7. **Try protected endpoints** - you're now authenticated! 🎉

### Demo Credentials (Development Only):
- Username: `john.developer` | Password: `Demo@2025` | Role: Developer
- Username: `jane.admin` | Password: `Demo@2025` | Role: Admin  
- Username: `bob.analyst` | Password: `Demo@2025` | Role: Analyst

**Important:** When you click Authorize, just paste the token - Swagger automatically adds 'Bearer ' prefix!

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
2. Copy the `accessToken` from the response (just the token, not the word 'Bearer')
3. Click 'Authorize' button below (🔓 icon)
4. Paste the token directly into the 'Value' field
5. Click 'Authorize' then 'Close'

**Note:** Do NOT include the word 'Bearer' - Swagger adds it automatically!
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
    // ============================================================================
    // DATABASE MIGRATION 
    // Automatically apply pending migrations on startup
    // ============================================================================

    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();

        try
        {
            logger.LogInformation("Checking for pending database migrations...");

            var context = services.GetRequiredService<TransactionAggregation.Infrastructure.Persistence.TransactionDbContext>();

            // Check if database exists and is reachable
            var canConnect = await context.Database.CanConnectAsync();

            if (!canConnect)
            {
                logger.LogWarning("Cannot connect to database. Will retry on next startup.");
            }
            else
            {
                // Get pending migrations
                var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

                if (pendingMigrations.Any())
                {
                    logger.LogInformation(
                        "Found {Count} pending migrations: {Migrations}",
                        pendingMigrations.Count(),
                        string.Join(", ", pendingMigrations));

                    // Apply migrations
                    await context.Database.MigrateAsync();

                    logger.LogInformation("✅ Database migrations applied successfully");
                }
                else
                {
                    logger.LogInformation("✅ Database schema is up to date");
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ An error occurred while migrating the database");

            // In development, we might want to continue anyway
            // In production, you might want to fail fast: throw;
        }
    }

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

    Log.Information("✅ Transaction Aggregation API Started Successfully");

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