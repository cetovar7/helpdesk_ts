-- Rollback: elimina todo lo que crean los scripts (base Helpdesk con sus tablas, indices y datos).
-- Se puede ejecutar varias veces; si la base no existe, no hace nada.
-- Ejecutar conectado a master. Para volver a crearla, ejecutar 01_esquema.sql.

USE master;
GO

IF DB_ID(N'Helpdesk') IS NOT NULL
BEGIN
    -- cierra las conexiones abiertas para poder borrar la base
    ALTER DATABASE Helpdesk SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

    -- al borrar la base se van tambien las tablas (Comments, Tickets, Users) y los indices
    DROP DATABASE Helpdesk;
END
GO
