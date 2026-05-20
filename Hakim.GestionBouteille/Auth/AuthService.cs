using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Handles login and user management against the GestionBouteille database.
  /// Uses ADO.NET directly — no MyGeneration ORM.
  /// </summary>
  public static class AuthService
  {
    // ── Result type ───────────────────────────────────────────────

    public class AuthResult
    {
      public bool   Success { get; internal set; }
      public string Message { get; internal set; }
    }

    // ── Connection ────────────────────────────────────────────────

    public static string ConnectionString =>
      ConfigurationManager.AppSettings["dbConnection2"] ?? "";

    // ── Login ─────────────────────────────────────────────────────

    public static AuthResult Login(string username, string password)
    {
      if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        return Fail("Username and password are required.");

      if (string.IsNullOrEmpty(ConnectionString))
        return Fail("Database connection is not configured.");

      if (IsAccountLocked(username))
        return Fail("Compte verrouillé suite à trop de tentatives. Réessayez dans 10 minutes.");

      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        {
          conn.Open();

          // 1. Load user + role
          int    userId   = 0;
          string name     = null;
          string hash     = null;
          int    roleId   = 0;
          string roleName = null;

          using (var cmd = new SqlCommand(
            @"SELECT u.Id, u.Name, u.Password, u.RoleId, r.Name AS RoleName
              FROM Users u
              INNER JOIN Roles r ON r.Id = u.RoleId
              WHERE u.Name = @u", conn))
          {
            cmd.Parameters.AddWithValue("@u", username);
            using (var r = cmd.ExecuteReader())
            {
              if (!r.Read())
              {
                RegisterFailedAttempt(username);
                return Fail("Invalid username or password.");
              }

              userId   = r.GetInt32(0);
              name     = r.GetString(1);
              hash     = r.IsDBNull(2) ? "" : r.GetString(2);
              roleId   = r.GetInt32(3);
              roleName = r.IsDBNull(4) ? "Operator" : r.GetString(4);
            }
          }

          if (!PasswordHasher.Verify(password, hash))
          {
            RegisterFailedAttempt(username);
            return Fail("Invalid username or password.");
          }

          // 2. Load permissions for this role
          var permissions = new List<string>();
          using (var cmd = new SqlCommand(
            "SELECT PermissionCode FROM RolePermissions WHERE RoleId = @rid", conn))
          {
            cmd.Parameters.AddWithValue("@rid", roleId);
            using (var r = cmd.ExecuteReader())
              while (r.Read())
                permissions.Add(r.GetString(0));
          }

          // 3. Generate JWT and store session
          string token = JwtService.GenerateToken(userId, name, roleName);
          SessionManager.Set(userId, name, roleId, roleName, token, permissions);
          ResetAttempts(username);

          return new AuthResult { Success = true, Message = "OK" };
        }
      }
      catch (SqlException ex) { return Fail("Database error: " + ex.Message); }
      catch (Exception   ex) { return Fail("Unexpected error: " + ex.Message); }
    }

    // ── Create user (Admin only) ──────────────────────────────────

    public static string CreateUser(string username, string password, string role)
    {
      if (string.IsNullOrEmpty(username)) return "Username is required.";
      if (string.IsNullOrEmpty(password)) return "Password is required.";
      if (string.IsNullOrEmpty(role))     return "Role is required.";

      try
      {
        string hash = PasswordHasher.Hash(password);
        using (var conn = new SqlConnection(ConnectionString))
        {
          conn.Open();

          using (var check = new SqlCommand(
            "SELECT COUNT(1) FROM Users WHERE Name = @u", conn))
          {
            check.Parameters.AddWithValue("@u", username);
            if ((int)check.ExecuteScalar() > 0)
              return "A user with that username already exists.";
          }

          using (var cmd = new SqlCommand(
            @"INSERT INTO Users (Id, Name, Password, RoleId)
              VALUES ((SELECT ISNULL(MAX(Id),0)+1 FROM Users), @u, @p,
                      (SELECT Id FROM Roles WHERE Name = @r))", conn))
          {
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hash);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.ExecuteNonQuery();
          }
        }
        return null;
      }
      catch (SqlException ex) { return "Database error: " + ex.Message; }
      catch (Exception   ex) { return "Unexpected error: " + ex.Message; }
    }

    public static string ChangePassword(int userId, string newPassword)
    {
      if (string.IsNullOrEmpty(newPassword)) return "Password is required.";
      try
      {
        string hash = PasswordHasher.Hash(newPassword);
        using (var conn = new SqlConnection(ConnectionString))
        {
          conn.Open();
          using (var cmd = new SqlCommand(
            "UPDATE Users SET Password = @p WHERE Id = @id", conn))
          {
            cmd.Parameters.AddWithValue("@p",  hash);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
          }
        }
        return null;
      }
      catch (Exception ex) { return ex.Message; }
    }

    public static string UnlockAccount(string username)
    {
      if (string.IsNullOrEmpty(username)) return "Username required.";
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_LoginAttempts_Reset", conn))
        {
          cmd.CommandType = System.Data.CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@Username", username);
          conn.Open();
          cmd.ExecuteNonQuery();
        }
        return null;
      }
      catch (Exception ex) { return ex.Message; }
    }

    public static string DeleteUser(int userId)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        {
          conn.Open();
          using (var cmd = new SqlCommand("DELETE FROM Users WHERE Id = @id", conn))
          {
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
          }
        }
        return null;
      }
      catch (Exception ex) { return ex.Message; }
    }

    // ── Brute force protection ────────────────────────────────────

    static bool IsAccountLocked(string username)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_LoginAttempts_CheckLock", conn))
        {
          cmd.CommandType = System.Data.CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@Username", username);
          conn.Open();
          using (var r = cmd.ExecuteReader())
          {
            if (r.Read())
              return r.GetInt32(r.GetOrdinal("IsCurrentlyLocked")) == 1;
          }
        }
      }
      catch { /* non-critical — deny only when we're sure */ }
      return false;
    }

    static void RegisterFailedAttempt(string username)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_LoginAttempts_RegisterFailure", conn))
        {
          cmd.CommandType = System.Data.CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@Username", username);
          conn.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch { }
    }

    static void ResetAttempts(string username)
    {
      try
      {
        using (var conn = new SqlConnection(ConnectionString))
        using (var cmd  = new SqlCommand("sp_LoginAttempts_Reset", conn))
        {
          cmd.CommandType = System.Data.CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@Username", username);
          conn.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch { }
    }

    // ── Helpers ───────────────────────────────────────────────────

    static AuthResult Fail(string msg) =>
      new AuthResult { Success = false, Message = msg };
  }
}
