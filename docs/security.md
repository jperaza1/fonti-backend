# Seguridad

El README identifica JWT y configuración de conexión SQL Server. Los nombres de claves y la política local están en [setup.md](setup.md); los valores no se deben copiar a documentación ni compartir con el frontend.

La UI no reemplaza controles de autorización del servidor. En una revisión estática parcial del 2026-12-24 se observó que `Invoice/UpdateDocumentId` y `Expense/UpdateDocumentId` son anónimos y actualizan el registro por el identificador recibido; además, el tenant se obtiene del header `App.TenantId`. Debe verificarse y corregirse la autorización y el aislamiento antes de publicar cambios del backend. No se ejecutaron pruebas dinámicas ni una auditoría completa.
