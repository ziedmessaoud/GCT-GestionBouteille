using System;
using System.Data;
using System.Data.SqlClient;

using Hakim.GestionBouteille.Shared;

namespace Hakim.GestionBouteille.Data
{
	/// <summary>
	/// Concrete AuditLogs entity.
	/// Use <c>new AuditLogs()</c> + set properties + <c>Insert()</c> to write a log entry.
	/// Use the static <c>LoadAll / LoadByUser / LoadByDate</c> methods to read logs.
	/// </summary>
	public class AuditLogs : _AuditLogs
	{
		// ── Constructor ───────────────────────────────────────────────────────

		public AuditLogs()
		{
			App.InitBusinessEntity(this);
			// Prepare an empty row so properties can be set immediately
			base.AddNew();
		}

		// ── Insert (write one audit record) ───────────────────────────────────

		/// <summary>
		/// Persists this log entry to the database via proc_AuditLogs_Insert.
		/// Returns true on success, false on error.
		/// </summary>
		public bool Insert()
		{
			try
			{
				Save();
				return true;
			}
			catch
			{
				return false;
			}
		}

		// ── Static query helpers ──────────────────────────────────────────────

		/// <summary>Loads all audit log records ordered by CreatedAt DESC.</summary>
		public static DataTable LoadAll()
		{
			return Execute("[proc_AuditLogs_SelectAll]", null);
		}

		/// <summary>Loads audit logs for a specific user.</summary>
		public static DataTable LoadByUser(int userId)
		{
			return Execute("[proc_AuditLogs_SelectByUser]",
				cmd => cmd.Parameters.AddWithValue("@UserId", userId));
		}

		/// <summary>Loads audit logs within a date range (inclusive).</summary>
		public static DataTable LoadByDate(DateTime from, DateTime to)
		{
			return Execute("[proc_AuditLogs_SelectByDate]", cmd =>
			{
				cmd.Parameters.AddWithValue("@FromDate", from);
				cmd.Parameters.AddWithValue("@ToDate",   to);
			});
		}

		/// <summary>Loads audit logs filtered by optional username and/or date range.</summary>
		public static DataTable LoadByFilter(string username, DateTime? from, DateTime? to)
		{
			const string sql =
				"SELECT Id, UserId, Username, ActionType, Module, Description, " +
				"       EntityId, CreatedAt, MachineName, IPAddress " +
				"FROM   dbo.AuditLogs " +
				"WHERE  (NULLIF(@Username,'') IS NULL OR Username LIKE '%' + @Username + '%') " +
				"  AND  (@FromDate IS NULL OR CreatedAt >= @FromDate) " +
				"  AND  (@ToDate   IS NULL OR CreatedAt <  @ToDate) " +
				"ORDER BY CreatedAt DESC";

			var dt = new DataTable();
			using (var conn = new SqlConnection(Configurations.ConnectionString))
			using (var cmd  = new SqlCommand(sql, conn))
			{
				cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value =
					string.IsNullOrEmpty(username) ? (object)DBNull.Value : (object)username;
				cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value =
					from.HasValue ? (object)from.Value : DBNull.Value;
				cmd.Parameters.Add("@ToDate",   SqlDbType.DateTime).Value =
					to.HasValue   ? (object)to.Value   : DBNull.Value;
				conn.Open();
				new SqlDataAdapter(cmd).Fill(dt);
			}
			return dt;
		}

		// ── Private ADO.NET helper ────────────────────────────────────────────

		private static DataTable Execute(string spName, Action<SqlCommand> addParams)
		{
			var dt = new DataTable();
			try
			{
				using (var conn = new SqlConnection(Configurations.ConnectionString))
				{
					conn.Open();
					using (var cmd = new SqlCommand(spName, conn))
					{
						cmd.CommandType = CommandType.StoredProcedure;
						addParams?.Invoke(cmd);
						using (var adapter = new SqlDataAdapter(cmd))
							adapter.Fill(dt);
					}
				}
			}
			catch
			{
				/* return empty DataTable on error */
			}
			return dt;
		}
	}
}
