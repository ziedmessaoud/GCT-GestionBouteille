using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Infrastructure;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class EventService : IEventService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        // ── Paged events with filters ─────────────────────────────────────

        public PagedResult<EventDto> GetPaged(int page, int size, short? operation,
                                              string site, DateTime? from, DateTime? to)
        {
            size = (size < 1 || size > 100) ? 20 : size;
            int offset = page * size;

            const string where = @"
                WHERE (@operation IS NULL OR be.Command    = @operation)
                  AND (@site      IS NULL OR be.LastFillerSite = @site)
                  AND (@from      IS NULL OR be.CurrentDate   >= @from)
                  AND (@to        IS NULL OR be.CurrentDate   <= @to)";

            string countSql = $"SELECT COUNT(1) FROM BottlesEntities be {where}";
            string dataSql  = $@"
                SELECT be.Id, be.Uid, be.Command,
                       be.LastFillerSite AS Site, be.Manufacturer,
                       be.Weight, be.ControlResult,
                       be.CurrentDate, be.PreviousDate, be.NextDate
                FROM BottlesEntities be {where}
                ORDER BY be.CurrentDate DESC
                OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

            var p = new
            {
                operation,
                site      = string.IsNullOrEmpty(site) ? (string)null : site,
                from,
                to,
                offset,
                size
            };

            using (var conn = new SqlConnection(_conn))
            {
                int total = conn.ExecuteScalar<int>(countSql, p);
                var items = conn.Query<EventDto>(dataSql, p).AsList();
                foreach (var ev in items)
                    ev.Operation = OperationHelper.CommandToName(ev.Command);
                return new PagedResult<EventDto>
                {
                    Items      = items,
                    Page       = page,
                    PageSize   = size,
                    TotalCount = total,
                };
            }
        }

        // ── Today's events ────────────────────────────────────────────────

        public List<EventDto> GetToday(short? operation, string site)
        {
            const string sql = @"
                SELECT be.Id, be.Uid, be.Command,
                       be.LastFillerSite AS Site, be.Manufacturer,
                       be.Weight, be.ControlResult,
                       be.CurrentDate, be.PreviousDate, be.NextDate
                FROM BottlesEntities be
                WHERE CAST(be.CurrentDate AS DATE) = CAST(GETDATE() AS DATE)
                  AND (@operation IS NULL OR be.Command       = @operation)
                  AND (@site      IS NULL OR be.LastFillerSite = @site)
                ORDER BY be.CurrentDate DESC";

            using (var conn = new SqlConnection(_conn))
            {
                var items = conn.Query<EventDto>(sql, new
                {
                    operation,
                    site = string.IsNullOrEmpty(site) ? (string)null : site
                }).AsList();
                foreach (var ev in items)
                    ev.Operation = OperationHelper.CommandToName(ev.Command);
                return items;
            }
        }

        public List<EventDto> GetRecent(int count)
        {
            if (count < 1 || count > 100) count = 10;

            string sql = $@"
                SELECT TOP {count}
                    be.Id, be.Uid, be.Command,
                    be.LastFillerSite AS Site, be.Manufacturer,
                    be.Weight, be.ControlResult,
                    be.CurrentDate, be.PreviousDate, be.NextDate
                FROM BottlesEntities be
                ORDER BY be.CurrentDate DESC";

            using (var conn = new SqlConnection(_conn))
            {
                var items = conn.Query<EventDto>(sql).AsList();
                foreach (var ev in items)
                    ev.Operation = OperationHelper.CommandToName(ev.Command);
                return items;
            }
        }

        public List<OperationCountDto> GetByType(DateTime? from, DateTime? to)
        {
            const string sql = @"
                SELECT Command, COUNT(1) AS Count
                FROM BottlesEntities
                WHERE (@from IS NULL OR CurrentDate >= @from)
                  AND (@to   IS NULL OR CurrentDate <= @to)
                GROUP BY Command
                ORDER BY Count DESC";

            using (var conn = new SqlConnection(_conn))
            {
                var rows = conn.Query<dynamic>(sql, new { from, to }).AsList();
                var result = new List<OperationCountDto>();
                foreach (var row in rows)
                {
                    short cmd = (short)row.Command;
                    result.Add(new OperationCountDto
                    {
                        Command   = cmd,
                        Operation = OperationHelper.CommandToName(cmd),
                        Count     = (int)row.Count,
                    });
                }
                return result;
            }
        }
    }
}
