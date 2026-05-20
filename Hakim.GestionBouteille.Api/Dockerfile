# ─────────────────────────────────────────────────────────────────────────────
# Stage 1: Build
# Uses the full .NET Framework 4.7.2 SDK image on Windows Server Core
# ─────────────────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/framework/sdk:4.7.2-windowsservercore-ltsc2019 AS build

WORKDIR C:/app

# Copy solution and project files for NuGet restore (layer cache)
COPY Hakim.sln .
COPY Hakim.GestionBouteille.Api/Hakim.GestionBouteille.Api.csproj        Hakim.GestionBouteille.Api/
COPY Hakim.GestionBouteille.Data/Hakim.GestionBouteille.Data.csproj      Hakim.GestionBouteille.Data/
COPY Hakim.GestionBouteille.Shared/Hakim.GestionBouteille.Shared.csproj  Hakim.GestionBouteille.Shared/

# Restore NuGet packages
RUN nuget restore Hakim.sln

# Copy remaining source files
COPY Hakim.GestionBouteille.Api/     Hakim.GestionBouteille.Api/
COPY Hakim.GestionBouteille.Data/    Hakim.GestionBouteille.Data/
COPY Hakim.GestionBouteille.Shared/  Hakim.GestionBouteille.Shared/
COPY Libs/                           Libs/

# Build in Release mode
RUN msbuild Hakim.GestionBouteille.Api\Hakim.GestionBouteille.Api.csproj \
    /p:Configuration=Release \
    /p:Platform=AnyCPU \
    /p:DeployOnBuild=true \
    /p:PublishProfile=FolderProfile \
    /p:outdir=C:\publish \
    /m /verbosity:minimal

# ─────────────────────────────────────────────────────────────────────────────
# Stage 2: Runtime
# ASP.NET 4.7.2 on IIS — Windows Server Core LTSC 2019
# ─────────────────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.7.2-windowsservercore-ltsc2019 AS runtime

WORKDIR C:/inetpub/wwwroot

# Copy published output from build stage
COPY --from=build C:/publish/ .

# Expose port 80
EXPOSE 80

# IIS starts automatically in this base image
