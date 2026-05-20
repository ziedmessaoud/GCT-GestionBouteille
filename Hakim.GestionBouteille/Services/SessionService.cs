using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Hakim.GestionBouteille.Services
{
  public class ActiveSession
  {
    public int      Id           { get; set; }
    public int      UserId       { get; set; }
    public string   Username     { get; set; }
    public DateTime LoginTime    { get; set; }
    public DateTime LastActivity { get; set; }
    public string   MachineName  { get; set; }
  }

  public static class SessionService
  {
    static string ConnectionString =>
      ConfigurationManager.AppSettings["dbConnection2"] ?? "";

    // ── Called on login ───────────────────────────────────────
    public static void StartSession(int userId, string username)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_UserSessions_Insert", conn))
        {
          cmd.CommandType = CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@UserId",      userId);
          cmd.Parameters.AddWithValue("@Username",    username);
          cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName);
          conn.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch { /* non-critical — never crash the app */ }
    }

    // ── Called on every user action ───────────────────────────
    public static void UpdateActivity(int userId)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_UserSessions_UpdateActivity", conn))
        {
          cmd.CommandType = CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@UserId", userId);
          conn.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch { }
    }

    // ── Called on logout ──────────────────────────────────────
    public static void EndSession(int userId)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_UserSessions_End", conn))
        {
          cmd.CommandType = CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@UserId", userId);
          conn.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch { }
    }

    // ── Called by inactivity timer ────────────────────────────
    public static DateTime GetLastActivity(int userId)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand(
          "SELECT TOP 1 LastActivity FROM UserSessions WHERE UserId=@UserId AND IsActive=1", conn))
        {
          cmd.Parameters.AddWithValue("@UserId", userId);
          conn.Open();
          var result = cmd.ExecuteScalar();
          return (result == null || result == DBNull.Value) ? DateTime.Now : (DateTime)result;
        }
      }
      catch { return DateTime.Now; }
    }

    // ── Returns false when session was ended (e.g. forced by admin) ──
    public static bool IsSessionActive(int userId)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand(
          "SELECT COUNT(1) FROM UserSessions WHERE UserId=@UserId AND IsActive=1", conn))
        {
          cmd.Parameters.AddWithValue("@UserId", userId);
          conn.Open();
          var result = cmd.ExecuteScalar();
          return result != null && (int)result > 0;
        }
      }
      catch { return true; } // on DB error, don't kick the user out
    }

    // ── Called by admin dashboard ─────────────────────────────
    public static List<ActiveSession> GetActiveUsers()
    {
      var sessions = new List<ActiveSession>();
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_UserSessions_GetActive", conn))
        {
          cmd.CommandType = CommandType.StoredProcedure;
          conn.Open();
          using (var reader = cmd.ExecuteReader())
          {
            while (reader.Read())
            {
              sessions.Add(new ActiveSession
              {
                Id           = reader.GetInt32(0),
                UserId       = reader.GetInt32(1),
                Username     = reader.GetString(2),
                LoginTime    = reader.GetDateTime(3),
                LastActivity = reader.GetDateTime(4),
                MachineName  = reader.IsDBNull(5) ? "" : reader.GetString(5),
              });
            }
          }
        }
      }
      catch { }
      return sessions;
    }
  }
}
