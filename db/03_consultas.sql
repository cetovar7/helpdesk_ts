-- Consultas (ejecutar cada una por separado en la base Helpdesk)

USE Helpdesk;
GO

-- 1) Listado paginado por estado y prioridad, con total de comentarios y nombre del creador
--    (si un filtro es NULL no se aplica)
DECLARE @Status   INT = 2;
DECLARE @Priority INT = NULL;
DECLARE @Page     INT = 1;
DECLARE @PageSize INT = 10;

SELECT t.Id, t.Title, t.Priority, t.Status, t.CreatedAt,
       u.DisplayName AS CreatedByName,
       (SELECT COUNT(*) FROM dbo.Comments AS c WHERE c.TicketId = t.Id) AS TotalComments
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u ON u.Email = t.CreatedBy
WHERE (@Status IS NULL OR t.Status = @Status)
  AND (@Priority IS NULL OR t.Priority = @Priority)
ORDER BY t.CreatedAt DESC, t.Id DESC
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY
OPTION (RECOMPILE);
GO

-- 2) Top 5 de usuarios que mas tickets crearon en el ultimo mes
SELECT TOP (5) u.Id, u.DisplayName, u.Email, COUNT(t.Id) AS TicketsCreated
FROM dbo.Users AS u
INNER JOIN dbo.Tickets AS t ON t.CreatedBy = u.Email
WHERE t.CreatedAt >= DATEADD(MONTH, -1, SYSUTCDATETIME())
GROUP BY u.Id, u.DisplayName, u.Email
ORDER BY COUNT(t.Id) DESC, u.DisplayName;
GO

-- 3) Busqueda por texto en titulo o descripcion
DECLARE @q        NVARCHAR(200) = N'13511';
DECLARE @Page     INT = 1;
DECLARE @PageSize INT = 10;
DECLARE @Pattern  NVARCHAR(420) = N'%' + @q + N'%';

SELECT t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName AS CreatedByName
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u ON u.Email = t.CreatedBy
WHERE t.Title LIKE @Pattern OR t.Description LIKE @Pattern
ORDER BY t.CreatedAt DESC, t.Id DESC
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY;
GO

-- 4) Tickets atrasados: creados hace mas de @Days dias y no cerrados
DECLARE @Days     INT = 2;
DECLARE @Page     INT = 1;
DECLARE @PageSize INT = 10;

SELECT t.Id, t.Title, t.Status, t.CreatedAt,
       DATEDIFF(DAY, t.CreatedAt, SYSUTCDATETIME()) AS DaysOpen,
       u.DisplayName AS CreatedByName,
       (SELECT COUNT(*) FROM dbo.Comments AS c WHERE c.TicketId = t.Id) AS TotalComments
FROM dbo.Tickets AS t
INNER JOIN dbo.Users AS u ON u.Email = t.CreatedBy
WHERE t.CreatedAt < DATEADD(DAY, -@Days, SYSUTCDATETIME()) AND t.Status <> 4
ORDER BY t.CreatedAt ASC, t.Id ASC
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY;
