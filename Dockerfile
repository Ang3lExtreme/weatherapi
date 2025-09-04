# Use the official .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set the working directory
WORKDIR /src

# Copy solution file
COPY WeatherAPI.sln ./

# Copy project files
COPY WeatherAPI.Core/WeatherAPI.Core/WeatherAPI.Core.csproj ./WeatherAPI.Core/WeatherAPI.Core/
COPY WeatherAPI.Infrastructure/WeatherAPI.Infrastructure/WeatherAPI.Infrastructure.csproj ./WeatherAPI.Infrastructure/WeatherAPI.Infrastructure/
COPY WeatherAPI.Application/WeatherAPI.Application/WeatherAPI.Application.csproj ./WeatherAPI.Application/WeatherAPI.Application/
COPY WeatherAPI.WebAPI/WeatherAPI.WebAPI/WeatherAPI.WebAPI.csproj ./WeatherAPI.WebAPI/WeatherAPI.WebAPI/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source code
COPY . .

# Build the application
WORKDIR /src/WeatherAPI.WebAPI/WeatherAPI.WebAPI
RUN dotnet build -c Release -o /app/build

# Publish the application
RUN dotnet publish -c Release -o /app/publish --no-restore

# Use the official .NET 8 runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Create a non-root user for security
RUN groupadd -r weatherapi && useradd -r -g weatherapi weatherapi
RUN chown -R weatherapi:weatherapi /app
USER weatherapi

# Expose the port the app runs on
EXPOSE 5000

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5000

# Add health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:5000/health || exit 1

# Set the entry point
ENTRYPOINT ["dotnet", "WeatherAPI.WebAPI.dll"]

