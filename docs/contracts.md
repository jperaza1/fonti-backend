# Contratos API

La fuente canónica es el código de controladores y sus DTOs: `cod.auth/Controllers/`, `cod.data/Controllers/` y los casos/DTOs de `cod.application/`. `cod.data` publica Swagger según el README. La guía existente `FRONTEND.md` registra el patrón consumido por Angular: `api/v2/{Controller}/{Action}` y bases de URL por host.

`cod.auth` cubre autenticación, usuarios, tenants y roles; `cod.data` cubre operaciones de negocio. Las convenciones concretas de autenticación, errores y payloads deben leerse del endpoint relevante antes de cambiarlas; no se asume una política global uniforme.

El backend mantiene la definición autoritativa. Coordina con `fonti-app` los cambios incompatibles y actualiza `FRONTEND.md` cuando cambie una integración documentada. No se identificó un artefacto OpenAPI versionado como fuente independiente.
