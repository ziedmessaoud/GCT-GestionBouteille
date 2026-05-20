using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class TerminalService : ITerminalService
    {
        readonly string _conn = ConfigurationManager.AppSettings["dbConnection2"] ?? "";

        public List<TerminalDto> GetAll()
        {
            const string sql = @"
                SELECT CAST(Id AS NVARCHAR(50)) AS Id,
                       Name,
                       Code,
                       Ip,
                       Port,
                       ManageByServer AS ManagedByServer
                FROM Terminals
                ORDER BY Name";

            using (var conn = new SqlConnection(_conn))
                return conn.Query<TerminalDto>(sql).AsList();
        }
    }
}
