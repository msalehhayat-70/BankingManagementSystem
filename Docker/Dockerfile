# ─────────────────────────────────────────────────────────────────────────────
# Banking Management System — Docker Backend (ASP.NET Core Web API)
#
# FIX: The previous Dockerfile separated "dotnet restore" and "dotnet publish"
# into two RUN steps with --no-restore on publish. This caused a cache poisoning
# problem: if the project was previously built on Windows (by Visual Studio),
# the cached project.assets.json inside obj/ referenced Windows NuGet fallback
# paths like 'C:\Program Files (x86)\Microsoft Visual Studio\Shared\NuGetPackages'
# which do not exist inside the Linux Docker container.
#
# SOLUTION:
#   1. Add a .dockerignore to exclude obj/ and bin/ from the build context.
#   2. Combine restore + publish into a single "dotnet publish" command
#      (dotnet publish runs restore automatically when no --no-restore flag).
#   3. This guarantees a clean Linux-native restore every time.
# ─────────────────────────────────────────────────────────────────────────────

# ── Stage 1: Build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file first for layer caching on unchanged dependencies
COPY BankingApi/BankingApi.csproj BankingApi/

# FIX: Single combined restore + publish step.
# Do NOT use --no-restore. Let dotnet publish do its own clean restore
# inside the Linux container, ignoring any Windows obj/bin artifacts.
COPY BankingApi/ BankingApi/

RUN dotnet publish BankingApi/BankingApi.csproj \
    -c Release \
    -o /app/publish \
    --property:UseAppHost=false

# ── Stage 2: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for the Docker health-check
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Create the data directory that maps to the Docker volume (banking.db lives here)
RUN mkdir -p /app/data

COPY --from=build /app/publish .

EXPOSE 5000

ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DB_PATH=/app/data/banking.db

ENTRYPOINT ["dotnet", "BankingApi.dll"]
