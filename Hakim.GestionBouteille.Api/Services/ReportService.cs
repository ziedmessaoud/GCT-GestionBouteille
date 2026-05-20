using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Infrastructure;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class ReportService : IReportService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        public PagedResult<ReportEntryDto> GetHistory(int page, int size,
                                                      DateTime? from, DateTime? to,
                                                      short? operation, string site)
        {
            size = (size < 1 || size > 100) ? 20 : size;
            int offset = page * size;

            const string where = @"
                WHERE (@operation IS NULL OR be.Command        = @operation)
                  AND (@site      IS NULL OR be.LastFillerSite = @site)
                  AND (@from      IS NULL OR be.CurrentDate   >= @from)
                  AND (@to        IS NULL OR be.CurrentDate   <= @to)";

            string countSql = $"SELECT COUNT(1) FROM BottlesEntities be {where}";
            string dataSql  = $@"
                SELECT be.Id, be.Uid, be.Command,
                       be.LastFillerSite                           AS Site,
                       be.Manufacturer,
                       be.Weight, be.ControlResult,
                       be.CurrentDate                             AS EventDate,
                       ISNULL(bt.Name, CAST(b.Type AS NVARCHAR))  AS TypeName
                FROM BottlesEntities be
                LEFT JOIN Bottles b       ON b.Uid  = be.Uid
                LEFT JOIN BottlesTypes bt ON bt.Id  = b.Type
                {where}
                ORDER BY be.CurrentDate DESC
                OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

            var p = new
            {
                operation,
                site   = string.IsNullOrEmpty(site) ? (string)null : site,
                from,
                to,
                offset,
                size,
            };

            using (var conn = new SqlConnection(_conn))
            {
                int total = conn.ExecuteScalar<int>(countSql, p);
                var items = conn.Query<ReportEntryDto>(dataSql, p).AsList();
                foreach (var item in items)
                    item.Operation = OperationHelper.CommandToName(item.Command);
                return new PagedResult<ReportEntryDto>
                {
                    Items      = items,
                    Page       = page,
                    PageSize   = size,
                    TotalCount = total,
                };
            }
        }

        public List<PeriodBucketDto> GetDailySummary(int days)
        {
            if (days < 1 || days > 365) days = 30;

            const string sql = @"
                SELECT FORMAT(CurrentDate, 'yyyy-MM-dd') AS Label,
                       COUNT(1)                          AS Count
                FROM BottlesEntities
                WHERE CurrentDate >= DATEADD(DAY, -@days, CAST(GETDATE() AS DATE))
                GROUP BY FORMAT(CurrentDate, 'yyyy-MM-dd')
                ORDER BY Label";

            using (var conn = new SqlConnection(_conn))
                return conn.Query<PeriodBucketDto>(sql, new { days }).AsList();
        }
    }
}
