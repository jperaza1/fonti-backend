# Proyecto

Fonti expone servicios REST para autenticación y operaciones de negocio. El repositorio contiene la solución `cod.base.template.sln`, los hosts `cod.auth` y `cod.data`, y capas de dominio, aplicación, persistencia e infraestructura. El README existente describe ventas, cafeterías, inventario, producción, compras y catálogos.

Este backend posee los contratos API canónicos. El frontend Angular relacionado es `fonti-app`, localizado por su nombre de checkout en Ubuntu-22.04; la ruta local se resuelve en esa distribución y no se fija aquí para conservar portabilidad.

Las reglas detalladas de integración y módulos se mantienen en [FRONTEND.md](../FRONTEND.md). Cambios de contrato deben coordinarse con el frontend antes de introducir incompatibilidades.
