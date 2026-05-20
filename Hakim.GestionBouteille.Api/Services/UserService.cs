using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class UserService : IUserService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        public PagedResult<UserDto> GetPaged(int page, int size, string filter, int? roleId)
        {
            size = (size < 1 || size > 100) ? 20 : size;
            int offset = page * size;

            const string countSql = @"
                SELECT COUNT(1) FROM Users u
                WHERE (@filter IS NULL OR u.Name LIKE '%' + @filter + '%')
                  AND (@roleId IS NULL OR u.RoleId = @roleId)";

            const string dataSql = @"
                SELECT u.Id, u.Name AS Username,
                       u.RoleId, r.Name AS RoleName
                FROM Users u
                LEFT JOIN Roles r ON r.Id = u.RoleId
                WHERE (@filter IS NULL OR u.Name LIKE '%' + @filter + '%')
                  AND (@roleId IS NULL OR u.RoleId = @roleId)
                ORDER BY u.Name
                OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

            var p = new
            {
                filter = string.IsNullOrEmpty(filter) ? (string)null : filter,
                roleId,
                offset,
                size
            };

            using (var conn = new SqlConnection(_conn))
            {
                int total = conn.ExecuteScalar<int>(countSql, p);
                var items = conn.Query<UserDto>(dataSql, p).AsList();

                // Load permissions per user
                foreach (var user in items)
                    user.Permissions = LoadPermissions(conn, user.RoleId);

                return new PagedResult<UserDto>
                {
                    Items      = items,
                    Page       = page,
                    PageSize   = size,
                    TotalCount = total,
                };
            }
        }

        public UserDto GetById(int id)
        {
            const string sql = @"
                SELECT u.Id, u.Name AS Username,
                       u.RoleId, r.Name AS RoleName
                FROM Users u
                LEFT JOIN Roles r ON r.Id = u.RoleId
                WHERE u.Id = @id";

            using (var conn = new SqlConnection(_conn))
            {
                var user = conn.QueryFirstOrDefault<UserDto>(sql, new { id });
                if (user != null)
                    user.Permissions = LoadPermissions(conn, user.RoleId);
                return user;
            }
        }

        public bool ChangePassword(int id, string currentPassword, string newPassword)
        {
            const string fetchSql = "SELECT Password FROM Users WHERE Id = @id";
            using (var conn = new SqlConnection(_conn))
            {
                string hash = conn.ExecuteScalar<string>(fetchSql, new { id });
                if (hash == null || !BCrypt.Net.BCrypt.Verify(currentPassword, hash))
                    return false;

                string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword, 12);
                conn.Execute("UPDATE Users SET Password = @newHash WHERE Id = @id",
                             new { newHash, id });
                return true;
            }
        }

        static List<string> LoadPermissions(SqlConnection conn, int roleId)
        {
            var perms = conn.Query<string>(
                "SELECT PermissionCode FROM RolePermissions WHERE RoleId = @roleId",
                new { roleId }).AsList();
            return perms;
        }
    }
}
