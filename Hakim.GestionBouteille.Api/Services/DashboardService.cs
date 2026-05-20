using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Infrastructure;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class DashboardService : IDashboardService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        public DashboardSummaryDto GetSummary()
        {
            // KPIs + today breakdown + last 5 events (Terminals queried separately to be resilient)
            const string sql = @"
                SELECT
                    (SELECT COUNT(DISTINCT Uid) FROM BottlesEntities)                       AS TotalBottles,
                    (SELECT COUNT(1) FROM BottlesEntities
                     WHERE CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE))             AS EventsToday,
                    (SELECT COUNT(1) FROM BottlesEntities
                     WHERE CurrentDate >= DATEADD(DAY, 1-DAY(GETDATE()),
                                                  CAST(GETDATE() AS DATE)))                 AS EventsThisMonth,
                    (SELECT MAX(CurrentDate) FROM BottlesEntities)                          AS LastEventAt;

                SELECT Command, COUNT(1) AS Count
                FROM   BottlesEntities
                WHERE  CAST(CurrentDate AS DATE) = CAST(GETDATE() AS DATE)
                GROUP  BY Command
                ORDER  BY Count DESC;

                SELECT TOP 5
                    be.Id, be.Uid, be.Command,
                    be.LastFillerSite AS Site,
                    be.Manufacturer,
                    be.Weight, be.ControlResult,
                    be.CurrentDate, be.PreviousDate, be.NextDate
                FROM BottlesEntities be
                ORDER BY be.CurrentDate DESC;";

            int totalTerminals = 0;
            try
            {
                using (var c2 = new SqlConnection(_conn))
                    totalTerminals = c2.ExecuteScalar<int>("SELECT COUNT(1) FROM Terminals");
            }
            catch { /* Terminals table may not exist in this environment */ }

            using (var conn = new SqlConnection(_conn))
            using (var multi = conn.QueryMultiple(sql))
            {
                var header = multi.ReadFirst<dynamic>();
                var byCmds = multi.Read<dynamic>().AsList();
                var recent = multi.Read<EventDto>().AsList();

                var byOperation = new List<OperationCountDto>();
                foreach (var row in byCmds)
                {
                    short cmd = Convert.ToInt16(row.Command);
                    byOperation.Add(new OperationCountDto
                    {
                        Command   = cmd,
                        Operation = OperationHelper.CommandToName(cmd),
                        Count     = Convert.ToInt32(row.Count),
                    });
                }

                foreach (var ev in recent)
                    ev.Operation = OperationHelper.CommandToName(ev.Command);

                return new DashboardSummaryDto
                {
                    TotalBottles     = Convert.ToInt32(header.TotalBottles),
                    EventsToday      = Convert.ToInt32(header.EventsToday),
                    EventsThisMonth  = Convert.ToInt32(header.EventsThisMonth),
                    TotalTerminals   = totalTerminals,
                    LastEventAt      = header.LastEventAt as DateTime?,
                    TodayByOperation = byOperation,
                    RecentEvents     = recent,
                };
            }
        }
    }
}
