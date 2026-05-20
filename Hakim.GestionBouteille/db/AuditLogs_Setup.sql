-- =============================================================================
-- Audit Logging System — SQL Setup Script
-- Run this against the GestionBouteille database ONCE before deploying the app.
-- =============================================================================

-- ── 1. Table ─────────────────────────────────────────────────────────────────

IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE AuditLogs
    (
        Id          INT            IDENTITY(1,1) PRIMARY KEY,
        UserId      INT            NULL,
        Username    NVARCHAR(100)  NULL,
        ActionType  NVARCHAR(50)   NOT NULL,
        Module      NVARCHAR(100)  NULL,
        Description NVARCHAR(255)  NULL,
        EntityId    INT            NULL,
        CreatedAt   DATETIME       NOT NULL DEFAULT GETDATE(),
        MachineName NVARCHAR(100)  NULL,
        IPAddress   NVARCHAR(50)   NULL
    );

    -- Index for fast queries by user and by date
    CREATE NONCLUSTERED INDEX IX_AuditLogs_UserId    ON AuditLogs (UserId);
    CREATE NONCLUSTERED INDEX IX_AuditLogs_CreatedAt ON AuditLogs (CreatedAt DESC);

    PRINT 'Table AuditLogs created.';
END
ELSE
    PRINT 'Table AuditLogs already exists — skipped.';
GO

-- ── 2. proc_AuditLogs_Insert ─────────────────────────────────────────────────

IF OBJECT_ID('dbo.proc_AuditLogs_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.proc_AuditLogs_Insert;
GO

CREATE PROCEDURE dbo.proc_AuditLogs_Insert
    @UserId      INT,
    @Username    NVARCHAR(100),
    @ActionType  NVARCHAR(50),
    @Module      NVARCHAR(100),
    @Description NVARCHAR(255),
    @EntityId    INT,
    @MachineName NVARCHAR(100),
    @IPAddress   NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO AuditLogs
        (UserId, Username, ActionType, Module, Description,
         EntityId, MachineName, IPAddress)
    VALUES
        (@UserId, @Username, @ActionType, @Module, @Description,
         @EntityId, @MachineName, @IPAddress);
END
GO

-- ── 3. proc_AuditLogs_SelectAll ──────────────────────────────────────────────

IF OBJECT_ID('dbo.proc_AuditLogs_SelectAll', 'P') IS NOT NULL
    DROP PROCEDURE dbo.proc_AuditLogs_SelectAll;
GO

CREATE PROCEDURE dbo.proc_AuditLogs_SelectAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, UserId, Username, ActionType, Module,
        Description, EntityId, CreatedAt, MachineName, IPAddress
    FROM AuditLogs
    ORDER BY CreatedAt DESC;
END
GO

-- ── 4. proc_AuditLogs_SelectByUser ───────────────────────────────────────────

IF OBJECT_ID('dbo.proc_AuditLogs_SelectByUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.proc_AuditLogs_SelectByUser;
GO

CREATE PROCEDURE dbo.proc_AuditLogs_SelectByUser
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, UserId, Username, ActionType, Module,
        Description, EntityId, CreatedAt, MachineName, IPAddress
    FROM AuditLogs
    WHERE UserId = @UserId
    ORDER BY CreatedAt DESC;
END
GO

-- ── 5. proc_AuditLogs_SelectByDate ───────────────────────────────────────────

IF OBJECT_ID('dbo.proc_AuditLogs_SelectByDate', 'P') IS NOT NULL
    DROP PROCEDURE dbo.proc_AuditLogs_SelectByDate;
GO

CREATE PROCEDURE dbo.proc_AuditLogs_SelectByDate
    @FromDate DATETIME,
    @ToDate   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, UserId, Username, ActionType, Module,
        Description, EntityId, CreatedAt, MachineName, IPAddress
    FROM AuditLogs
    WHERE CreatedAt BETWEEN @FromDate AND @ToDate
    ORDER BY CreatedAt DESC;
END
GO

-- =============================================================================
PRINT 'AuditLogs setup complete.';
-- =============================================================================
