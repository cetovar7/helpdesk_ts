# Helpdesk

Sistema de tickets de soporte. API en .NET 8, frontend en Angular y base de datos en SQL Server.

## Carpetas

- `backend/Helpdesk`: la API.
- `frontend`: la aplicación web.
- `db`: scripts SQL (esquema, datos de volumen, consultas y rollback).
- `docs`: documentación.

## Para correrlo

Necesitas .NET 8, Node 22 y SQL Server. Resumen de los pasos:

1. Ejecutar `db/01_esquema.sql` en SSMS para crear la base.
2. Levantar la API: `cd backend/Helpdesk` y `dotnet run --project Helpdesk.Api --launch-profile https` (queda en `https://localhost:6200`).
3. Levantar el frontend: `cd frontend`, `npm install` y `npm start` (se abre en `http://localhost:4200`).

Usuarios de prueba: `operador@helpdesk.com` / `demo1` y `admin@helpdesk.com` / `demo2`.

## Documentación

La instalación completa, los endpoints, la base de datos, el frontend, el rendimiento y las decisiones están en [docs/documentacion.md](docs/documentacion.md).
