# Configuración local

Requisitos documentados: SDK .NET 5 y acceso a SQL Server configurado. El repositorio recomienda Windows para IIS Express y rutas locales de PDF.

```powershell
dotnet restore cod.base.template.sln
dotnet run --project cod.auth\cod.auth.csproj
dotnet run --project cod.data\cod.data.csproj
```

El README también documenta `dotnet ef database update --project cod.persistence --startup-project cod.data`; aplicarlo cambia una base de datos y requiere autorización y revisión propias. Estos comandos se documentan desde archivos existentes; no se ejecutaron en esta inicialización.

Nombres de configuración referenciados en el README: `ConnectionStrings:Default`, `JWT:Secret`, `JWT:ValidIssuer`, `JWT:ValidAudience`, `App:WebApplication` y `App:Pdfs`. Usa secretos locales o User Secrets. No copiar valores de `appsettings` al control de versiones ni a esta guía.
