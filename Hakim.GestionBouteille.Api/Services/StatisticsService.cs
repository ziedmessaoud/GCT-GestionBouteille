using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using Hakim.GestionBouteille.Api.Infrastructure;
using Hakim.GestionBouteille.Api.Models.Requests;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class StatisticsService : IStatisticsService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        public StatsSummaryDto GetSummary()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(1) FROM BottlesEntities)                               AS TotalEvents,
                    (SELECT COUNT(1) FROM Bottles)                                       AS TotalBottles,
                    (SELECT COUNT(1) FROM BottlesEntities
                     WHERE CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE))          AS EventsToday,
                    (SELECT COUNT(1) FROM BottlesEntities
                     WHERE CurrentDate >= DATEADD(DAY, 1-DAY(GETDATE()),
                                                  CAST(GETDATE() AS DATE)))              AS EventsThisMonth;

                SELECT Command, COUNT(1) AS Count
                FROM BottlesEntities
                WHERE CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE)
                GROUP BY Command
                ORDER BY Count DESC;";

            using (var conn = new SqlConnection(_conn))
            using (var multi = conn.QueryMultiple(sql))
            {
                var header = multi.ReadFirst<dynamic>();
                var byCmd  = multi.Read<dynamic>();

                var byOperation = new List<OperationCountDto>();
                foreach (var row in byCmd)
                {
                    short cmd = Convert.ToInt16(row.Command);
                    byOperation.Add(new OperationCountDto
                    {
                        Command   = cmd,
                        Operation = OperationHelper.CommandToName(cmd),
                        Count     = Convert.ToInt32(row.Count),
                    });
                }

                return new StatsSummaryDto
                {
                    TotalEvents     = Convert.ToInt32(header.TotalEvents),
                    TotalBottles    = Convert.ToInt32(header.TotalBottles),
                    EventsToday     = Convert.ToInt32(header.EventsToday),
                    EventsThisMonth = Convert.ToInt32(header.EventsThisMonth),
                    ByOperation     = byOperation,
                };
            }
        }

        public StatsByPeriodDto GetByPeriod(PeriodRequest request)
        {
            var from    = request.From ?? DateTime.UtcNow.AddDays(-30);
            var to      = request.To   ?? DateTime.UtcNow;
            var groupBy = request.GroupBy ?? "day";

            string labelExpr;
            switch (groupBy.ToLowerInvariant())
            {
                case "week":
                    labelExpr = "CAST(DATEPART(YEAR, CurrentDate) AS NVARCHAR) + '-W' + RIGHT('0' + CAST(DATEPART(WEEK, CurrentDate) AS NVARCHAR), 2)";
                    break;
                case "month":
                    labelExpr = "FORMAT(CurrentDate, 'yyyy-MM')";
                    break;
                default:
                    labelExpr = "FORMAT(CurrentDate, 'yyyy-MM-dd')";
                    groupBy   = "day";
                    break;
            }

            string sql = $@"
                SELECT {labelExpr} AS Label, COUNT(1) AS Count
                FROM BottlesEntities
                WHERE CurrentDate >= @from AND CurrentDate <= @to
                GROUP BY {labelExpr}
                ORDER BY Label";

            using (var conn = new SqlConnection(_conn))
            {
                var buckets = conn.Query<PeriodBucketDto>(sql, new { from, to }).AsList();
                return new StatsByPeriodDto
                {
                    From    = from,
                    To      = to,
                    GroupBy = groupBy,
                    Total   = buckets.Count > 0 ? buckets.Sum(b => b.Count) : 0,
                    Buckets = buckets,
                };
            }
        }

        public StatsByOperationDto GetByOperation()
        {
            const string sql = @"
                SELECT Command,
                       SUM(CASE WHEN CurrentDate >= DATEADD(DAY, 1-DAY(GETDATE()), CAST(GETDATE() AS DATE))
                                THEN 1 ELSE 0 END) AS CurrentCount,
                       SUM(CASE WHEN CurrentDate >= DATEADD(MONTH, -1,
                                                     DATEADD(DAY, 1-DAY(GETDATE()), CAST(GETDATE() AS DATE)))
                                 AND CurrentDate  <  DATEADD(DAY, 1-DAY(GETDATE()), CAST(GETDATE() AS DATE))
                                THEN 1 ELSE 0 END) AS PreviousCount
                FROM BottlesEntities
                WHERE CurrentDate >= DATEADD(MONTH, -1,
                                      DATEADD(DAY, 1-DAY(GETDATE()), CAST(GETDATE() AS DATE)))
                GROUP BY Command
                ORDER BY CurrentCount DESC";

            using (var conn = new SqlConnection(_conn))
            {
                var rows = conn.Query<dynamic>(sql).AsList();
                var ops  = new List<OperationTrendDto>();
                foreach (var row in rows)
                {
                    short cmd      = Convert.ToInt16(row.Command);
                    int   current  = Convert.ToInt32(row.CurrentCount);
                    int   previous = Convert.ToInt32(row.PreviousCount);
                    double trend   = previous == 0
                        ? (current > 0 ? 100.0 : 0.0)
                        : Math.Round((current - previous) / (double)previous * 100.0, 1);

                    ops.Add(new OperationTrendDto
                    {
                        Command      = cmd,
                        Operation    = OperationHelper.CommandToName(cmd),
                        CurrentCount  = current,
                        PreviousCount = previous,
                        TrendPercent  = trend,
                    });
                }
                return new StatsByOperationDto { Operations = ops };
            }
        }
    }
}
