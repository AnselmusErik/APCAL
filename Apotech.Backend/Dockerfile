# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file and restore dependencies (layer cached)
COPY ["Apotech.Backend.csproj", "./"]
RUN dotnet restore "Apotech.Backend.csproj"

# Copy remaining source code and publish release build
COPY . .
RUN dotnet publish "Apotech.Backend.csproj" -c Release -o /app/publish --no-restore

# Stage 2: Production Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for container health check
USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

# Run as non-root user for security best practices
USER app

# Configure ASP.NET Core port and environment
ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build --chown=app:app /app/publish .

ENTRYPOINT ["dotnet", "Apotech.Backend.dll"]
