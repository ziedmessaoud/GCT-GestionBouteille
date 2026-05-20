-- ============================================================
-- Refresh Token System
-- Run once on GestionBouteille database
-- ============================================================

-- ── Table ─────────────────────────────────────────────────────────────────────

IF OBJECT_ID('dbo.RefreshTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RefreshTokens
    (
        Id          INT              IDENTITY(1,1) NOT NULL,
        UserId      INT              NOT NULL,
        TokenHash   NVARCHAR(200)    NOT NULL,
        FamilyId    UNIQUEIDENTIFIER NOT NULL,
        ExpiryDate  DATETIME         NOT NULL,
        IsRevoked   BIT              NOT NULL CONSTRAINT DF_RefreshTokens_IsRevoked DEFAULT 0,
        CreatedAt   DATETIME         NOT NULL CONSTRAINT DF_RefreshTokens_CreatedAt DEFAULT GETDATE(),
        DeviceInfo  NVARCHAR(200)    NULL,
        IPAddress   NVARCHAR(50)     NULL,

        CONSTRAINT PK_RefreshTokens         PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_RefreshTokens_Hash    UNIQUE (TokenHash)
    );

    CREATE INDEX IX_RefreshTokens_FamilyId ON dbo.RefreshTokens (FamilyId);
    CREATE INDEX IX_RefreshTokens_UserId   ON dbo.RefreshTokens (UserId);
END
GO

-- ── sp_RefreshTokens_Insert ───────────────────────────────────────────────────
-- Stores a new refresh token (already hashed by the application layer).

IF OBJECT_ID('dbo.sp_RefreshTokens_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_RefreshTokens_Insert;
GO

CREATE PROCEDURE dbo.sp_RefreshTokens_Insert
    @UserId     INT,
    @TokenHash  NVARCHAR(200),
    @FamilyId   UNIQUEIDENTIFIER,
    @ExpiryDate DATETIME,
    @DeviceInfo NVARCHAR(200) = NULL,
    @IPAddress  NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.RefreshTokens (UserId, TokenHash, FamilyId, ExpiryDate, DeviceInfo, IPAddress)
    VALUES (@UserId, @TokenHash, @FamilyId, @ExpiryDate, @DeviceInfo, @IPAddress);
END
GO

-- ── sp_RefreshTokens_Validate ─────────────────────────────────────────────────
-- Returns the token record (including IsRevoked flag) for the given hash.
-- Caller must check: exists, not revoked, not expired.

IF OBJECT_ID('dbo.sp_RefreshTokens_Validate', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_RefreshTokens_Validate;
GO

CREATE PROCEDURE dbo.sp_RefreshTokens_Validate
    @TokenHash NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, UserId, TokenHash, FamilyId, ExpiryDate, IsRevoked, CreatedAt, DeviceInfo, IPAddress
    FROM   dbo.RefreshTokens
    WHERE  TokenHash = @TokenHash;
END
GO

-- ── sp_RefreshTokens_RevokeFamily ─────────────────────────────────────────────
-- Revokes every token belonging to a family (reuse-attack response).

IF OBJECT_ID('dbo.sp_RefreshTokens_RevokeFamily', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_RefreshTokens_RevokeFamily;
GO

CREATE PROCEDURE dbo.sp_RefreshTokens_RevokeFamily
    @FamilyId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.RefreshTokens
    SET    IsRevoked = 1
    WHERE  FamilyId  = @FamilyId;
END
GO

-- ── sp_RefreshTokens_RevokeToken ──────────────────────────────────────────────
-- Revokes a single token by hash (used during rotation: mark the consumed token).

IF OBJECT_ID('dbo.sp_RefreshTokens_RevokeToken', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_RefreshTokens_RevokeToken;
GO

CREATE PROCEDURE dbo.sp_RefreshTokens_RevokeToken
    @TokenHash NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.RefreshTokens
    SET    IsRevoked = 1
    WHERE  TokenHash = @TokenHash;
END
GO

-- ── sp_RefreshTokens_DeleteExpired ────────────────────────────────────────────
-- Housekeeping: removes tokens whose ExpiryDate has passed.
-- Schedule this via SQL Agent job or call from application startup.

IF OBJECT_ID('dbo.sp_RefreshTokens_DeleteExpired', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_RefreshTokens_DeleteExpired;
GO

CREATE PROCEDURE dbo.sp_RefreshTokens_DeleteExpired
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.RefreshTokens
    WHERE  ExpiryDate < GETDATE();
END
GO
