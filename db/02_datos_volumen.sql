USE Helpdesk;
GO

-- Datos de prueba
-- operador@helpdesk.com / demo1 y admin@helpdesk.com / demo2

DECLARE @Ahora DATETIME2(7) = SYSUTCDATETIME();

INSERT INTO dbo.Users (Email, DisplayName, PasswordHash, Role)
VALUES
    (N'operador@helpdesk.com', N'Operador Demo',      N'AQAAAAEAACcQAAAAEHGNELyZjzlcz5Mn2ZaRAe/II278ZrEwxzCWPCS27KtLVncbYpm85gvv5ck7OofpIA==', 1),
    (N'admin@helpdesk.com',    N'Administrador Demo', N'AQAAAAEAACcQAAAAEM0QwNKpliSs0UOXJhunGIV+zur0xUIhb14imWBhcSDPRrOODQ6jQ6NetSyM6ZIr3Q==', 2);

INSERT INTO dbo.Tickets (Title, Description, Priority, Status, CreatedAt, UpdatedAt, CreatedBy)
VALUES
    (N'No funciona la VPN', N'Desde esta mañana la VPN corporativa rechaza mis credenciales.',
     3, 2, DATEADD(DAY, -3, @Ahora), DATEADD(DAY, -2, @Ahora), N'operador@helpdesk.com'),
    (N'Impresora del piso 3 atascada', N'La impresora compartida del piso 3 muestra error de atasco de papel.',
     1, 1, DATEADD(DAY, -2, @Ahora), NULL, N'operador@helpdesk.com'),
    (N'Error al facturar en el ERP', N'Al emitir facturas el ERP devuelve un error de timeout y no genera el documento.',
     4, 3, DATEADD(DAY, -1, @Ahora), DATEADD(HOUR, -4, @Ahora), N'admin@helpdesk.com'),
    (N'Solicitud de buzón compartido', N'Necesitamos un buzón compartido para el equipo de compras.',
     2, 1, DATEADD(HOUR, -5, @Ahora), NULL, N'operador@helpdesk.com');

DECLARE @Vpn INT = (SELECT Id FROM dbo.Tickets WHERE Title = N'No funciona la VPN');
DECLARE @Erp INT = (SELECT Id FROM dbo.Tickets WHERE Title = N'Error al facturar en el ERP');

INSERT INTO dbo.Comments (TicketId, Text, CreatedAt, CreatedBy)
VALUES
    (@Vpn, N'Reinicié el cliente VPN y el problema continúa.',    DATEADD(DAY, -2, @Ahora),  N'operador@helpdesk.com'),
    (@Vpn, N'Estamos revisando el servidor de autenticación.',    DATEADD(DAY, -1, @Ahora),  N'admin@helpdesk.com'),
    (@Erp, N'Se aumentó el timeout del servicio de facturación.', DATEADD(HOUR, -4, @Ahora), N'admin@helpdesk.com');
GO

-- Opcional: genera 100.000 tickets y unos 20.000 comentarios para probar los indices.
-- Ejecutar despues de 01_esquema.sql. Ver docs/documentacion.md (seccion Rendimiento) para como medir.


SET NOCOUNT ON;

DECLARE @Total INT = 100000;

WITH Numeros AS (
    SELECT TOP (@Total) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS N
    FROM sys.all_objects AS a
    CROSS JOIN sys.all_objects AS b
)
INSERT INTO dbo.Tickets (Title, Description, Priority, Status, CreatedAt, UpdatedAt, CreatedBy)
SELECT
    N'Ticket de prueba ' + CAST(N AS NVARCHAR(10)),
    N'Descripción de prueba para medir rendimiento, número ' + CAST(N AS NVARCHAR(10)),
    1 + ABS(CHECKSUM(NEWID())) % 4,
    1 + ABS(CHECKSUM(NEWID())) % 4,
    DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % 129600), SYSUTCDATETIME()),   -- ultimos 90 dias
    NULL,
    CASE WHEN N % 2 = 0 THEN N'operador@helpdesk.com' ELSE N'admin@helpdesk.com' END
FROM Numeros;

-- un comentario de cada 5 tickets
INSERT INTO dbo.Comments (TicketId, Text, CreatedAt, CreatedBy)
SELECT Id, N'Comentario de prueba', DATEADD(MINUTE, 30, CreatedAt), CreatedBy
FROM dbo.Tickets
WHERE Title LIKE N'Ticket de prueba %' AND Id % 5 = 0;
GO