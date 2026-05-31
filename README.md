# GCT — Gas Cylinder Traceability

Système de traçabilité RFID des bouteilles de gaz — Hakim Technologie (Sfax, Tunisie)

## Architecture

Système 4 couches :
- **ESP32 Bridge** — passerelle WiFi/RS-232 vers terminaux RFID industriels
- **Hakim.GestionBouteille.Server** — serveur TCP/IP C#/.NET Framework 4.7.2
- **Hakim.GestionBouteille** — application desktop WinForms (DevExpress)
- **Hakim.GestionBouteille.Api** — API REST ASP.NET sécurisée JWT
- **Hakim.GestionBouteille.Mobile** — application Flutter Android/iOS

## Technologies

C# · .NET Framework 4.7.2 · WinForms · DevExpress · SQL Server 2019 · ASP.NET Web API · JWT · Flutter · Dart · ESP32 · RFID

## CI/CD

Pipeline GitHub Actions : compilation .NET · tests Flutter · OWASP Dependency-Check · Gitleaks · SonarCloud

## Brevet

PCT WO 2009/141735 A3 — Étiquette RFID pour surfaces métalliques (Mondher Hakim)
