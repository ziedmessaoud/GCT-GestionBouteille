-- =============================================================================
-- Dashboard Statistics — SQL Reference
-- GestionBouteille project
-- =============================================================================
--
-- NOTE: No new table is required.
--
-- The existing [BottlesEntities] table already stores every RFID scan event.
-- The [Command] column holds the UserTerminalCommands enum value (INT):
--
--   ScanModeMaintenanceIn  = TerminalCommands.UserCommand + 7
--   ScanModeMaintenanceOut = TerminalCommands.UserCommand + 14
--
-- StatisticsService.cs resolves these values from the enum at runtime,
-- so the queries below work regardless of the base offset.
--
-- Run these statements ONLY if you need the stored procedures (optional).
-- The C# service uses inline SQL with SqlCommand/ExecuteScalar directly.
-- =============================================================================


-- =============================================================================
-- 1. Verify BottlesEntities exists (it always should)
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'BottlesEntities')
BEGIN
    -- Fallback: create a minimal BottleEvents table.
    -- This should NEVER be needed in a normal deployment.
    CREATE TABLE BottleEvents
    (
        Id          INT      IDENTITY PRIMARY KEY,
        BottleId    INT,
        CommandType INT,
        CreatedAt   DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_BottleEvents_CommandType ON BottleEvents (CommandType);
    CREATE INDEX IX_BottleEvents_CreatedAt   ON BottleEvents (CreatedAt DESC);

    PRINT 'WARNING: BottlesEntities was missing. Created fallback BottleEvents table.';
END
ELSE
BEGIN
    PRINT 'OK: BottlesEntities table exists.';
END
GO


-- =============================================================================
-- 2. Optional stored procedure: proc_Dashboard_GetStats
--    Returns total bottles, maintenance count, and circulation count
--    in a single round-trip.
--    @MainIn  and @MainOut are passed from C# (UserTerminalCommands cast to int).
-- =============================================================================
IF OBJECT_ID('proc_Dashboard_GetStats', 'P') IS NOT NULL
    DROP PROCEDURE proc_Dashboard_GetStats;
GO

CREATE PROCEDURE proc_Dashboard_GetStats
    @MainIn  INT,
    @MainOut INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TotalBottles  INT;
    DECLARE @MaintenanceIn INT;
    DECLARE @MaintenanceOut INT;

    SELECT @TotalBottles   = COUNT(*)
    FROM   Bottles;

    SELECT @MaintenanceIn  = COUNT(*)
    FROM   BottlesEntities
    WHERE  Command = @MainIn;

    SELECT @MaintenanceOut = COUNT(*)
    FROM   BottlesEntities
    WHERE  Command = @MainOut;

    DECLARE @Maintenance  INT = CASE
        WHEN (@MaintenanceIn - @MaintenanceOut) < 0 THEN 0
        ELSE (@MaintenanceIn - @MaintenanceOut)
    END;

    DECLARE @Circulation INT = (
        SELECT COUNT(*)
        FROM   BottlesEntities
        WHERE  Command NOT IN (@MainIn, @MainOut)
    );

    SELECT
        @TotalBottles AS TotalBottles,
        @Maintenance  AS InMaintenance,
        @Circulation  AS InCirculation;
END
GO


-- =============================================================================
-- 3. Useful diagnostic queries (run manually to verify counts)
-- =============================================================================

-- Count by operation type
SELECT
    Command,
    COUNT(*) AS EventCount
FROM BottlesEntities
GROUP BY Command
ORDER BY Command;

-- Quick KPI snapshot (substitute real enum values for @MainIn / @MainOut)
-- Example: if TerminalCommands.UserCommand = 36864 (0x9000):
--   ScanModeMaintenanceIn  = 36864 + 7  = 36871
--   ScanModeMaintenanceOut = 36864 + 14 = 36878
--
-- SELECT COUNT(*) AS TotalBottles   FROM Bottles;
-- SELECT COUNT(*) AS MaintenanceIn  FROM BottlesEntities WHERE Command = 36871;
-- SELECT COUNT(*) AS MaintenanceOut FROM BottlesEntities WHERE Command = 36878;
-- SELECT COUNT(*) AS Circulation    FROM BottlesEntities WHERE Command NOT IN (36871, 36878);
