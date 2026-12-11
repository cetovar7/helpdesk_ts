# Documentación de Helpdesk

## 1. Descripción

Sistema de tickets de soporte. Los usuarios inician sesión, crean tickets, los filtran y buscan, cambian su estado y agregan comentarios.

- **API:** .NET 8, en `backend/Helpdesk`.
- **Frontend:** Angular 22 con Angular Material y Bootstrap, en `frontend`.
- **Base de datos:** SQL Server, scripts en `db`.

## 2. Requisitos e instalación

### Qué necesito

- Git
- .NET SDK 8
- Node.js 22 (con npm)
- SQL Server (con SQL Express alcanza) y SSMS para ejecutar los scripts

Angular CLI no hace falta instalarlo, ya viene en el proyecto.

### Pasos

1. Clonar:

```bash
git clone https://github.com/cetovar7/helpdesk_ts
cd helpdesk_ts
```

2. Crear la base: ejecutar `db/01_esquema.sql` en SSMS (ver sección 3).

3. Revisar la conexión en `backend/Helpdesk/Helpdesk.Api/appsettings.json`. Por defecto es `Server=.\SQLEXPRESS;Database=Helpdesk;Trusted_Connection=True;TrustServerCertificate=True;`. Se conecta con la autenticación de Windows, así que no pide usuario ni contraseña. Si tu instancia se llama distinto, se cambia ahí.

4. Levantar la API:

```bash
cd backend/Helpdesk
dotnet restore
dotnet build
dotnet run --project Helpdesk.Api --launch-profile https
```

La API queda en `https://localhost:6200` y Swagger en `https://localhost:6200/swagger`.

Si el navegador muestra una advertencia por el certificado HTTPS local, se confía en el certificado de desarrollo con `dotnet dev-certs https --trust`. Para detener la API, se presiona `Ctrl + C` en la misma consola.

5. Levantar el frontend, en otra terminal:

```bash
cd frontend
npm install
npm start
```

Se abre en `http://localhost:4200`.

### Usuarios de prueba

| Email | Contraseña | Rol |
|---|---|---|
| operador@helpdesk.com | demo1 | Operator |
| admin@helpdesk.com | demo2 | Admin |

### Si algo falla

- La API no arranca: revisar que se ejecutó `01_esquema.sql` (si se ejecutó a medias, correr `04_rollback.sql` y repetirlo) y que el nombre de la instancia es el correcto. El motivo queda en `backend/Helpdesk/Helpdesk.Api/logs`.
- El login falla: confirmar que la API está en `https://localhost:6200`.
- Error de CORS: `http://localhost:4200` tiene que estar en `Cors:AllowedOrigins` del `appsettings.json`.

## 3. Base de datos

SQL Server (probado con SQL Express). La base se crea a mano con los scripts; la API no la crea ni usa migraciones, solo se conecta.

- `db/01_esquema.sql`: crea la base, las tablas, los índices. Se ejecuta primero y completo, una sola vez.
- `db/02_datos_volumen.sql`: Los datos de prueba, y genera 100.000 tickets para.
- `db/03_consultas.sql`: las 4 consultas (listado, ranking de usuarios, búsqueda y tickets atrasados). Se ejecutan una por una.
- `db/04_rollback.sql`: borra la base `Helpdesk` (cierra las conexiones abiertas primero). Se puede ejecutar varias veces. Para empezar de cero se corre este y luego `01_esquema.sql` otra vez.

## 4. Backend

La API tiene cuatro capas: `Api` (controllers, errores, autenticación), `Application` (servicios y DTO), `Domain` (entidades, enums y reglas) e `Infrastructure` (EF Core y repositorios).

Todos los endpoints piden token (`Authorization: Bearer <token>`) menos el login.

| Método | Ruta | Para qué |
|---|---|---|
| POST | `/api/auth/login` | Iniciar sesión y recibir el token |
| GET | `/api/tickets?status=&priority=&q=&page=&pageSize=` | Listar con filtros y paginación |
| GET | `/api/tickets/{id}` | Ver un ticket |
| POST | `/api/tickets` | Crear ticket |
| PUT | `/api/tickets/{id}` | Editar ticket |
| PATCH | `/api/tickets/{id}/status` | Cambiar estado |
| GET | `/api/tickets/{id}/comments` | Ver comentarios |
| POST | `/api/tickets/{id}/comments` | Agregar comentario |

Prioridad y estado se mandan como número: prioridad 1 Low, 2 Medium, 3 High, 4 Critical; estado 1 Open, 2 InProgress, 3 Resolved, 4 Closed (el estado avanza en ese orden).

Ejemplos:

```http
POST https://localhost:6200/api/auth/login
Content-Type: application/json

{ "email": "operador@helpdesk.com", "password": "demo1" }
```

```http
POST https://localhost:6200/api/tickets
Authorization: Bearer <token>
Content-Type: application/json

{ "title": "No funciona la VPN", "description": "Desde ayer no me puedo conectar.", "priority": 3 }
```

Errores: 400 datos inválidos, 401 sin sesión, 404 no existe, 409 cambio de estado inválido, 500 error inesperado. Los warnings y errores se guardan con NLog en la carpeta `logs` de `Helpdesk.Api`.

## 5. Frontend

Necesita la API corriendo en `https://localhost:6200`. Si está en otra dirección, se cambia `apiUrl` en `src/environments/environment.ts`. Otros comandos: `npm run build` y `npm test`.

```
src/app
├── core/       servicios, interceptores, guard y modelos
├── shared/     componentes reutilizables (spinner, alertas, badges)
└── features/
    ├── auth/login
    └── tickets/   listado, detalle y crear
```

- El listado usa tabla y paginador de Angular Material.
- La búsqueda espera un momento (4 seg) antes de consultar y cancela la petición anterior.
- La sesión se guarda en `localStorage` hasta que vence el token.
- Los errores de la API se muestran con un mensaje claro desde un interceptor.

Pendiente: guardar los filtros y la página en la URL, y cachear el listado para no repetir peticiones.

## 6. Rendimiento

Índices principales:

- **IX_Tickets_Status_Priority_CreatedAt:** el listado filtra por estado y prioridad y ordena por fecha. Con este índice la consulta encuentra las filas ya ordenadas y trae el título y el creador del mismo índice, sin volver a la tabla.
- **IX_Tickets_CreatedBy_CreatedAt:** `CreatedBy` es una llave foránea, no se le crea índice solo.


Cosas que evité: llaves foráneas sin índice.

## 7. Decisiones

- **Capas:** cada una tiene su responsabilidad y las dependencias van hacia adentro (`Domain` no depende de nadie). Así quedó separado lo que pide una arquitectura en capas.
- **Reglas en Domain:** el flujo de estados, los largos de los campos y que un ticket cerrado no se modifica. Si algo no se cumple, el dominio lanza una excepción.
- **Errores en un solo lugar:** un manejador global (middleware) convierte las excepciones en respuestas con el mismo formato, y en el error 500 no muestra detalles internos.
- **JWT en vez de un header `X-User`:** un header sirve para mandar información adicional a mi parecer, es copo seguro. El token es más completo: el login devuelve el token con el rol y se le pueden agregar más datos de se necesario. La clave de `appsettings.json` es solo para desarrollo.
- **EF Core con scripts SQL, sin migraciones:** el esquema se aplico SQL normal en `db`. Si cambia una entidad hay que actualizar el script sql.
- **SQL Server Express:** por defecto `.\SQLEXPRESS`; para otro servidor solo se cambia la conexión. Descarté SQLite porque limitaría el proyecto si algún día crece en datos o funcionalidades.
- **Paginación en el servidor:** la API devuelve solo la página pedida, máximo 100 registros con el total. Descarté paginar en el frontend.
- **DTO:** la API recibe DTO con validaciones, nunca la entidad completa, para que nadie mande campos que no debe (como el creador o las fechas).
- **Enums como número:** igual que en la base. Descarté convertirlos a texto para no mantener dos listas.
