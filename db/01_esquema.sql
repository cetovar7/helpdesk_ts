-- Base de datos Helpdesk (SQL Server / SQL Express)
-- Ejecutar completo, una sola vez, en SSMS o sqlcmd conectado a master.
--
-- Valores numericos:
--   Priority: 1 Low, 2 Medium, 3 High, 4 Critical
--   Status:   1 Open, 2 InProgress, 3 Resolved, 4 Closed
--   Role:     1 Operator, 2 Admin

IF DB_ID(N'Helpdesk') IS NULL
    CREATE DATABASE Helpdesk;
GO

USE Helpdesk;
GO

-- Tablas

CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1, 1) NOT NULL,
    Email        NVARCHAR(256)      NOT NULL,
    DisplayName  NVARCHAR(100)      NOT NULL,
    PasswordHash NVARCHAR(500)      NOT NULL,
    Role         INT                NOT NULL,

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

CREATE TABLE dbo.Tickets (
    Id          INT IDENTITY(1, 1) NOT NULL,
    Title       NVARCHAR(120)      NOT NULL,
    Description NVARCHAR(2000)     NOT NULL,
    Priority    INT                NOT NULL,
    Status      INT                NOT NULL CONSTRAINT DF_Tickets_Status DEFAULT (1),
    CreatedAt   DATETIME2(7)       NOT NULL,
    UpdatedAt   DATETIME2(7)       NULL,
    CreatedBy   NVARCHAR(256)      NOT NULL,

    CONSTRAINT PK_Tickets PRIMARY KEY (Id),
    CONSTRAINT FK_Tickets_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users (Email)
);
GO

CREATE TABLE dbo.Comments (
    Id        INT IDENTITY(1, 1) NOT NULL,
    TicketId  INT                NOT NULL,
    Text      NVARCHAR(1000)     NOT NULL,
    CreatedAt DATETIME2(7)       NOT NULL,
    CreatedBy NVARCHAR(256)      NOT NULL,

    CONSTRAINT PK_Comments PRIMARY KEY (Id),
    CONSTRAINT FK_Comments_Tickets_TicketId FOREIGN KEY (TicketId) REFERENCES dbo.Tickets (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comments_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users (Email)
);
GO

-- Indices (el detalle esta en docs/documentacion.md (seccion Rendimiento))

-- listado filtrado por estado y prioridad, ordenado por fecha
CREATE NONCLUSTERED INDEX IX_Tickets_Status_Priority_CreatedAt ON dbo.Tickets (Status, Priority, CreatedAt DESC) INCLUDE (Title, CreatedBy);

-- FK del creador y top de usuarios
CREATE NONCLUSTERED INDEX IX_Tickets_CreatedBy_CreatedAt ON dbo.Tickets (CreatedBy, CreatedAt);

-- comentarios de un ticket
CREATE NONCLUSTERED INDEX IX_Comments_TicketId_CreatedAt ON dbo.Comments (TicketId, CreatedAt);

-- orden por fecha y tickets atrasados
CREATE NONCLUSTERED INDEX IX_Tickets_CreatedAt ON dbo.Tickets (CreatedAt);