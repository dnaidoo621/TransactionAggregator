FROM mcr.microsoft.com/dotnet/aspnet:8.0

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

WORKDIR /app

# Copy pre-built application
COPY ./publish .

# Security: non-root user
RUN useradd -m apiuser && chown -R apiuser:apiuser /app
USER apiuser

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

HEALTHCHECK CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TransactionAggregation.API.dll"]