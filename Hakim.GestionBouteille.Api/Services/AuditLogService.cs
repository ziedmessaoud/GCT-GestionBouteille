using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class AuditLogService : IAuditLogService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        public PagedResult<AuditLogDto> GetPaged(int page, int size, string module, string actionType)
        {
            size = (size < 1 || size > 100) ? 20 : size;
            int offset = page * size;

            const string where = @"
                WHERE (@module     IS NULL OR Module     = @module)
                  AND (@actionType IS NULL OR ActionType = @actionType)";

            string countSql = $"SELECT COUNT(1) FROM AuditLogs {where}";
            string dataSql  = $@"
                SELECT Id, UserId, Username, ActionType, Module,
                       Description, EntityId, CreatedAt, MachineName, IPAddress
                FROM AuditLogs {where}
                ORDER BY CreatedAt DESC
                OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

            var p = new
            {
                module     = string.IsNullOrEmpty(module)     ? (string)null : module,
                actionType = string.IsNullOrEmpty(actionType) ? (string)null : actionType,
                offset,
                size,
            };

            using (var conn = new SqlConnection(_conn))
            {
                int total = conn.ExecuteScalar<int>(countSql, p);
                var items = conn.Query<AuditLogDto>(dataSql, p).AsList();
                return new PagedResult<AuditLogDto>
                {
                    Items      = items,
                    Page       = page,
                    PageSize   = size,
                    TotalCount = total,
                };
            }
        }

        public PagedResult<AuditLogDto> GetByUser(int userId, int page, int size)
        {
            size = (size < 1 || size > 100) ? 20 : size;
            int offset = page * size;

            const string countSql = "SELECT COUNT(1) FROM AuditLogs WHERE UserId = @userId";
            const string dataSql  = @"
                SELECT Id, UserId, Username, ActionType, Module,
                       Description, EntityId, CreatedAt, MachineName, IPAddress
                FROM AuditLogs
                WHERE UserId = @userId
                ORDER BY CreatedAt DESC
                OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

            using (var conn = new SqlConnection(_conn))
            {
                int total = conn.ExecuteScalar<int>(countSql, new { userId });
                var items = conn.Query<AuditLogDto>(dataSql, new { userId, offset, size }).AsList();
                return new PagedResult<AuditLogDto>
                {
                    Items      = items,
                    Page       = page,
                    PageSize   = size,
                    TotalCount = total,
                };
            }
        }
    }
}
