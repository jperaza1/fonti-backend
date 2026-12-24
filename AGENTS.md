# Instrucciones del backend Fonti

- Rol: API y servicios de autenticación de Fonti; este repositorio es la fuente canónica de contratos API.
- El frontend relacionado es `fonti-app`, checkout confirmado en la distribución WSL `Ubuntu-22.04`. Para localizarlo, consulta el checkout `fonti-app` en esa distribución; la ruta puede variar entre máquinas.
- Consulta primero [docs/README.md](docs/README.md). `README.md`, `INIT.md` y `FRONTEND.md` conservan guías existentes y específicas.
- Solución: `cod.base.template.sln`. Hosts: `cod.auth/cod.auth.csproj` y `cod.data/cod.data.csproj`.
- Comandos documentados: `dotnet restore cod.base.template.sln`; `dotnet run --project cod.auth/cod.auth.csproj`; `dotnet run --project cod.data/cod.data.csproj`. Requieren SDK .NET 5 y configuración local; no se ejecutaron como parte de esta inicialización.
- Mantén cambios de UI y consumo de API en el repositorio frontend. Coordina todo cambio incompatible de contratos; actualiza su documentación de integración.
- No incluyas secretos, valores locales de configuración ni datos de producción en el código o la documentación.
