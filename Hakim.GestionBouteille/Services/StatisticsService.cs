using System;
using System.Data;
using System.Data.SqlClient;
using Hakim.GestionBouteille.Shared;

namespace Hakim.GestionBouteille.Services
{
    /// <summary>
    /// Reads live KPI counts from the database for the dashboard.
    /// Uses the existing BottlesEntities table (Command column = UserTerminalCommands).
    /// All public methods return 0 on any error — never throw.
    /// </summary>
    public static class StatisticsService
    {
        // ── Maintenance command codes (resolved once at class init) ────────────

        private static readonly int _mainIn  = (int)UserTerminalCommands.ScanModeMaintenanceIn;
        private static readonly int _mainOut = (int)UserTerminalCommands.ScanModeMaintenanceOut;

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Total number of bottle records in the Bottles table.</summary>
        public static int GetTotalBottles()
        {
            return ExecuteScalar("SELECT COUNT(*) FROM Bottles", null);
        }

        /// <summary>
        /// Bottles in maintenance today:
        ///   COUNT(ScanModeMaintenanceIn today) - COUNT(ScanModeMaintenanceOut today)
        /// Clamped to 0 if data inconsistency produces a negative result.
        /// </summary>
        public static int GetMaintenanceCount()
        {
            const string sql =
                "SELECT " +
                "  (SELECT COUNT(*) FROM BottlesEntities WHERE Command = @mainIn  AND CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE)) - " +
                "  (SELECT COUNT(*) FROM BottlesEntities WHERE Command = @mainOut AND CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE))";

            int result = ExecuteScalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@mainIn",  _mainIn);
                cmd.Parameters.AddWithValue("@mainOut", _mainOut);
            });

            return Math.Max(0, result);
        }

        /// <summary>
        /// Bottles in active circulation today:
        ///   count of all scan events that are NOT maintenance operations
        ///   and whose CurrentDate falls on today's date.
        /// </summary>
        public static int GetCirculationCount()
        {
            const string sql =
                "SELECT COUNT(*) FROM BottlesEntities " +
                "WHERE Command NOT IN (@mainIn, @mainOut) " +
                "  AND CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE)";

            return ExecuteScalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@mainIn",  _mainIn);
                cmd.Parameters.AddWithValue("@mainOut", _mainOut);
            });
        }

        // ── Chart data queries ────────────────────────────────────────────────

        /// <summary>
        /// Returns operation counts grouped by Command for a date range.
        /// Columns: CommandId (int), Count (int).
        /// </summary>
        public static DataTable GetOperationsByType(DateTime from, DateTime to)
        {
            const string sql =
                "SELECT Command, COUNT(*) AS Count " +
                "FROM BottlesEntities " +
                "WHERE CAST(CurrentDate AS DATE) BETWEEN @From AND @To " +
                "GROUP BY Command " +
                "ORDER BY Count DESC";

            return ExecuteDataTable(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To",   to.Date);
            });
        }

        /// <summary>
        /// Returns daily scan totals for the last <paramref name="days"/> days.
        /// Columns: ScanDate (DateTime), Count (int).
        /// </summary>
        public static DataTable GetScansByDay(int days = 30)
        {
            const string sql =
                "SELECT CAST(CurrentDate AS DATE) AS ScanDate, COUNT(*) AS Count " +
                "FROM BottlesEntities " +
                "WHERE CurrentDate >= DATEADD(DAY, @Offset, CAST(GETDATE() AS DATE)) " +
                "GROUP BY CAST(CurrentDate AS DATE) " +
                "ORDER BY ScanDate";

            return ExecuteDataTable(sql,
                cmd => cmd.Parameters.AddWithValue("@Offset", -(days - 1)));
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private static int ExecuteScalar(string sql, Action<SqlCommand> addParams)
        {
            try
            {
                using (var conn = new SqlConnection(Configurations.ConnectionString))
                using (var cmd  = new SqlCommand(sql, conn))
                {
                    addParams?.Invoke(cmd);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return (result == null || result == DBNull.Value)
                        ? 0
                        : Convert.ToInt32(result);
                }
            }
            catch
            {
                return 0;
            }
        }

        private static DataTable ExecuteDataTable(string sql, Action<SqlCommand> addParams)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new SqlConnection(Configurations.ConnectionString))
                using (var cmd  = new SqlCommand(sql, conn))
                {
                    addParams?.Invoke(cmd);
                    conn.Open();
                    using (var adapter = new SqlDataAdapter(cmd))
                        adapter.Fill(dt);
                }
            }
            catch { /* return empty DataTable on error */ }
            return dt;
        }
    }
}
