# DevOps Guide — GCT Gestion Bouteille RFID

## Architecture Overview

```
ESP32 (RFID bridge)
    │  TCP/IP
    ▼
Hakim.GestionBouteille.Server  (WinForms server — port 5000)
    │  Internal calls
    ▼
Hakim.GestionBouteille.Api     (ASP.NET Web API 5 — .NET Framework 4.7.2)
    │  REST / JWT
    ▼
Hakim.GestionBouteille.Mobile  (Flutter — Android/iOS)
Hakim.GestionBouteille         (WinForms desktop client)
```

## Repository Structure

| Folder | Description |
|---|---|
| `Hakim.GestionBouteille/` | WinForms desktop client |
| `Hakim.GestionBouteille.Server/` | WinForms TCP server (manages RFID terminals) |
| `Hakim.GestionBouteille.Api/` | ASP.NET Web API 5 REST API |
| `Hakim.GestionBouteille.Data/` | Data access layer (Dapper + SQL Server) |
| `Hakim.GestionBouteille.Shared/` | Shared models and contracts |
| `Hakim.Network/` | TCP/IP networking library |
| `Hakim.GestionBouteille.Mobile/` | Flutter mobile application |
| `ESP32/` | Arduino firmware for RFID bridge |
| `SQL/` | Database scripts |
| `Libs/` | Local DevExpress DLL references |

## Branching Strategy

```
main        ← production-ready code only
  └── develop  ← integration branch
        ├── feature/xxx
        ├── fix/xxx
        └── hotfix/xxx
```

- **main**: only merged from `develop` via PR, after CI passes
- **develop**: all feature branches merge here first
- Branch naming: `feature/`, `fix/`, `hotfix/`, `chore/`

## CI/CD Pipeline (GitHub Actions)

File: `.github/workflows/ci.yml`

| Job | Runner | Trigger |
|---|---|---|
| `build-dotnet` | `windows-latest` | push/PR to main, develop |
| `build-flutter` | `ubuntu-latest` | push/PR to main, develop |
| `sonar` | `windows-latest` | push only |

### Required GitHub Secrets

| Secret | Description |
|---|---|
| `SONAR_TOKEN` | SonarCloud token (from sonarcloud.io) |

## Building Locally

### .NET Solution

```bash
# Requires Visual Studio 2019+ or Build Tools + NuGet CLI

nuget restore Hakim.sln
msbuild Hakim.sln /p:Configuration=Release /p:Platform="Any CPU" /m
```

### Flutter App

```bash
cd Hakim.GestionBouteille.Mobile
flutter pub get
flutter run              # debug on connected device
flutter build apk        # release APK
```

### ESP32 Firmware

Open `ESP32/sketch_nov24e/MBG/MBG.ino` in Arduino IDE.

Required libraries (install via Arduino Library Manager):
- MFRC522 (RFID)
- WiFi (built-in ESP32 board package)

## Docker (API)

> **Note**: Requires **Windows containers** (Docker Desktop → Switch to Windows containers)

```bash
# Build and start
docker-compose up --build

# API available at:
#   http://localhost:8080/api/

# SQL Server available at:
#   localhost:1433  (user: sa, password: GCT_Dev@2024!)
```

## SonarCloud Setup

1. Create account at https://sonarcloud.io
2. Import this GitHub repository
3. Copy the token → add as `SONAR_TOKEN` GitHub secret
4. Update `sonar-project.properties`:
   - Replace `YOUR_GITHUB_USERNAME` with your actual GitHub username

## Deployment (Production)

The API is hosted on IIS (Windows Server). For production deployment:

1. Build in Release mode
2. Publish to IIS virtual directory
3. Update `Web.config` connection strings
4. Configure JWT secret key via environment variable or IIS application settings

## Environment Variables / Config

| Key | Location | Description |
|---|---|---|
| `JwtSecretKey` | `Web.config` | JWT signing key |
| `ConnectionStrings:DefaultConnection` | `Web.config` | SQL Server connection string |
| `SA_PASSWORD` | `docker-compose.yml` | Dev SQL Server password |

> **Never commit** `appsettings.Production.json` or production `Web.config` with secrets.
