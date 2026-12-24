# Arquitectura

La solución está en ASP.NET Core 5 (`net5.0`). `cod.auth` aloja autenticación y usuarios; `cod.data` aloja la API de negocio. Según el README del proyecto, el flujo pasa de controladores a casos de uso en `cod.application` y `cod.domain`; `cod.persistence` contiene EF Core y migraciones, y `cod.infraestructure` servicios transversales.

Puntos de entrada verificados: `cod.auth/Controllers/` y `cod.data/Controllers/`; proyectos: `cod.auth`, `cod.data`, `cod.application`, `cod.domain`, `cod.persistence` y `cod.infraestructure`. El detalle de rutas de integración está en [contracts.md](contracts.md) y `FRONTEND.md`.

Proveedor de base de datos: SQL Server según el README. Topología desplegada y límites de tenant requieren revisión específica antes de documentarlos aquí.
