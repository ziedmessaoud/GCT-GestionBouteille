using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Infrastructure;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class BottleService : IBottleService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        // ── Paged bottle list (derived from scan history) ─────────────────

        public PagedResult<BottleDto> GetPaged(int page, int size, string filter,
                                               short? type, string manufacturer)
        {
            size = (size < 1 || size > 100) ? 20 : size;
            int offset = page * size;

            // Count distinct UIDs seen by RFID
            const string countSql = @"
                SELECT COUNT(DISTINCT be.Uid)
                FROM   BottlesEntities be
                WHERE  (@filter       IS NULL OR CAST(be.Uid AS NVARCHAR) LIKE '%' + @filter + '%')
                  AND  (@type         IS NULL OR be.Type = @type)
                  AND  (@manufacturer IS NULL OR be.Manufacturer = @manufacturer)";

            // Latest scan per UID, paginated
            const string dataSql = @"
                WITH latest AS (
                    SELECT be.Id, be.Uid, be.Type, be.Manufacturer, be.Weight,
                           be.ManufacturingDate, be.LastFillerSite, be.MinPressure, be.MaxPressure,
                           be.CurrentDate   AS LastFillingDate,
                           be.NextDate      AS NextMaintenanceDate,
                           ROW_NUMBER() OVER (PARTITION BY be.Uid ORDER BY be.CurrentDate DESC) AS rn
                    FROM   BottlesEntities be
                    WHERE  (@filter       IS NULL OR CAST(be.Uid AS NVARCHAR) LIKE '%' + @filter + '%')
                      AND  (@type         IS NULL OR be.Type = @type)
                      AND  (@manufacturer IS NULL OR be.Manufacturer = @manufacturer)
                )
                SELECT l.Id, l.Uid, l.Type,
                       ISNULL(bt.Name, CAST(l.Type AS NVARCHAR)) AS TypeName,
                       l.Manufacturer, l.Weight, l.MinPressure, l.MaxPressure,
                       l.ManufacturingDate, l.LastFillerSite, l.LastFillingDate,
                       l.NextMaintenanceDate,
                       NULL AS NextRejectingDate
                FROM   latest l
                LEFT JOIN BottlesTypes bt ON bt.Code = l.Type
                WHERE  l.rn = 1
                ORDER  BY l.LastFillingDate DESC
                OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

            var p = new
            {
                filter       = string.IsNullOrEmpty(filter) ? (string)null : filter,
                type,
                manufacturer = string.IsNullOrEmpty(manufacturer) ? (string)null : manufacturer,
                offset,
                size
            };

            using (var conn = new SqlConnection(_conn))
            {
                int total = conn.ExecuteScalar<int>(countSql, p);
                var items = conn.Query<BottleDto>(dataSql, p).AsList();
                return new PagedResult<BottleDto>
                {
                    Items      = items,
                    Page       = page,
                    PageSize   = size,
                    TotalCount = total,
                };
            }
        }

        // ── Single bottle by RFID UID (latest scan data) ──────────────────

        public BottleDto GetByUid(long uid)
        {
            const string sql = @"
                SELECT TOP 1
                       be.Id, be.Uid, be.Type,
                       ISNULL(bt.Name, CAST(be.Type AS NVARCHAR)) AS TypeName,
                       be.Manufacturer, be.Weight, be.MinPressure, be.MaxPressure,
                       be.ManufacturingDate, be.LastFillerSite,
                       be.CurrentDate AS LastFillingDate,
                       be.NextDate    AS NextMaintenanceDate,
                       NULL           AS NextRejectingDate
                FROM   BottlesEntities be
                LEFT JOIN BottlesTypes bt ON bt.Code = be.Type
                WHERE  be.Uid = @uid
                ORDER  BY be.CurrentDate DESC";

            using (var conn = new SqlConnection(_conn))
                return conn.QueryFirstOrDefault<BottleDto>(sql, new { uid });
        }

        // ── Full scan history for one bottle ──────────────────────────────

        public List<EventDto> GetHistory(long uid, short? operation)
        {
            const string sql = @"
                SELECT be.Id, be.Uid, be.Command,
                       be.LastFillerSite AS Site,
                       be.Manufacturer,
                       be.Weight, be.ControlResult,
                       be.CurrentDate, be.PreviousDate, be.NextDate
                FROM   BottlesEntities be
                WHERE  be.Uid = @uid
                  AND  (@operation IS NULL OR be.Command = @operation)
                ORDER  BY be.CurrentDate DESC";

            using (var conn = new SqlConnection(_conn))
            {
                var rows = conn.Query<EventDto>(sql, new { uid, operation }).AsList();
                foreach (var r in rows)
                    r.Operation = OperationHelper.CommandToName(r.Command);
                return rows;
            }
        }
    }
}
