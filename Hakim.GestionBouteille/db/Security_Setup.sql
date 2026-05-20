-- =============================================================================
-- Security Layer — SQL Setup Script
-- Creates UserSessions and LoginAttempts tables + stored procedures.
-- Run this ONCE against the GestionBouteille database.
-- =============================================================================


-- ── 1. UserSessions table ─────────────────────────────────────────────────────

IF OBJECT_ID('dbo.UserSessions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserSessions
    (
        Id           INT           IDENTITY(1,1) PRIMARY KEY,
        UserId       INT           NOT NULL,
        Username     NVARCHAR(100) NOT NULL,
        LoginTime    DATETIME      NOT NULL DEFAULT GETDATE(),
        LastActivity DATETIME      NOT NULL DEFAULT GETDATE(),
        IsActive     BIT           NOT NULL DEFAULT 1,
        MachineName  NVARCHAR(100) NULL
    );

    CREATE NONCLUSTERED INDEX IX_UserSessions_UserId   ON dbo.UserSessions (UserId);
    CREATE NONCLUSTERED INDEX IX_UserSessions_IsActive ON dbo.UserSessions (IsActive);

    PRINT 'Table UserSessions created.';
END
ELSE
    PRINT 'Table UserSessions already exists — skipped.';
GO


-- ── 2. sp_UserSessions_Insert ─────────────────────────────────────────────────

IF OBJECT_ID('dbo.sp_UserSessions_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UserSessions_Insert;
GO

CREATE PROCEDURE dbo.sp_UserSessions_Insert
    @UserId      INT,
    @Username    NVARCHAR(100),
    @MachineName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Mark any existing active sessions for this user as inactive
    UPDATE dbo.UserSessions
    SET    IsActive = 0
    WHERE  UserId   = @UserId AND IsActive = 1;

    -- Insert the new session
    INSERT INTO dbo.UserSessions (UserId, Username, MachineName)
    VALUES (@UserId, @Username, @MachineName);
END
GO


-- ── 3. sp_UserSessions_UpdateActivity ────────────────────────────────────────

IF OBJECT_ID('dbo.sp_UserSessions_UpdateActivity', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UserSessions_UpdateActivity;
GO

CREATE PROCEDURE dbo.sp_UserSessions_UpdateActivity
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.UserSessions
    SET    LastActivity = GETDATE()
    WHERE  UserId       = @UserId AND IsActive = 1;
END
GO


-- ── 4. sp_UserSessions_End ────────────────────────────────────────────────────

IF OBJECT_ID('dbo.sp_UserSessions_End', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UserSessions_End;
GO

CREATE PROCEDURE dbo.sp_UserSessions_End
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.UserSessions
    SET    IsActive = 0
    WHERE  UserId   = @UserId AND IsActive = 1;
END
GO


-- ── 5. sp_UserSessions_GetActive ──────────────────────────────────────────────

IF OBJECT_ID('dbo.sp_UserSessions_GetActive', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UserSessions_GetActive;
GO

CREATE PROCEDURE dbo.sp_UserSessions_GetActive
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        Id,
        UserId,
        Username,
        LoginTime,
        LastActivity,
        MachineName
    FROM  dbo.UserSessions
    WHERE IsActive = 1
    ORDER BY LoginTime DESC;
END
GO


-- ── 6. LoginAttempts table ────────────────────────────────────────────────────

IF OBJECT_ID('dbo.LoginAttempts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoginAttempts
    (
        Id           INT           IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(100) NOT NULL UNIQUE,
        AttemptCount INT           NOT NULL DEFAULT 0,
        LastAttempt  DATETIME      NOT NULL DEFAULT GETDATE(),
        LockedUntil  DATETIME      NULL          -- NULL = not locked
    );

    CREATE NONCLUSTERED INDEX IX_LoginAttempts_Username ON dbo.LoginAttempts (Username);

    PRINT 'Table LoginAttempts created.';
END
ELSE
    PRINT 'Table LoginAttempts already exists — skipped.';
GO


-- ── 7. sp_LoginAttempts_CheckLock ────────────────────────────────────────────
-- Returns one row with IsCurrentlyLocked (1/0).
-- Locked = LockedUntil is not NULL and still in the future.

IF OBJECT_ID('dbo.sp_LoginAttempts_CheckLock', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_LoginAttempts_CheckLock;
GO

CREATE PROCEDURE dbo.sp_LoginAttempts_CheckLock
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CASE
            WHEN LockedUntil IS NOT NULL AND LockedUntil > GETDATE() THEN 1
            ELSE 0
        END AS IsCurrentlyLocked
    FROM  dbo.LoginAttempts
    WHERE Username = @Username;

    -- If no row exists, return 0 (not locked)
    IF @@ROWCOUNT = 0
        SELECT 0 AS IsCurrentlyLocked;
END
GO


-- ── 8. sp_LoginAttempts_RegisterFailure ──────────────────────────────────────
-- Increments failure counter. Locks account for 10 min after 5 failures.

IF OBJECT_ID('dbo.sp_LoginAttempts_RegisterFailure', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_LoginAttempts_RegisterFailure;
GO

CREATE PROCEDURE dbo.sp_LoginAttempts_RegisterFailure
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.LoginAttempts WHERE Username = @Username)
    BEGIN
        UPDATE dbo.LoginAttempts
        SET
            AttemptCount = AttemptCount + 1,
            LastAttempt  = GETDATE(),
            LockedUntil  = CASE
                               WHEN AttemptCount + 1 >= 5
                               THEN DATEADD(MINUTE, 10, GETDATE())
                               ELSE NULL
                           END
        WHERE Username = @Username;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.LoginAttempts (Username, AttemptCount, LastAttempt)
        VALUES (@Username, 1, GETDATE());
    END
END
GO


-- ── 9. sp_LoginAttempts_Reset ─────────────────────────────────────────────────
-- Clears the counter on successful login or admin unlock.

IF OBJECT_ID('dbo.sp_LoginAttempts_Reset', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_LoginAttempts_Reset;
GO

CREATE PROCEDURE dbo.sp_LoginAttempts_Reset
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.LoginAttempts
    SET    AttemptCount = 0,
           LockedUntil  = NULL
    WHERE  Username     = @Username;
END
GO


-- =============================================================================
PRINT 'Security_Setup complete — UserSessions + LoginAttempts ready.';
-- =============================================================================
