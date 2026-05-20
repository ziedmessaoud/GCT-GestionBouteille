using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using BCrypt.Net;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Security;

namespace Hakim.GestionBouteille.Api.Services
{
    /// <summary>
    /// Handles login, token refresh and logout.
    /// Mirrors the desktop AuthService but returns full LoginResponse (with JWT + refresh token).
    /// Uses the same DB schema and stored procedures so both apps stay in sync.
    /// </summary>
    public class AuthApiService : IAuthService
    {
        readonly string               _conn    = ConfigurationManager.AppSettings["dbConnection2"] ?? "";
        readonly IRefreshTokenService _refresh = new RefreshTokenService();

        // ── Login ─────────────────────────────────────────────────────────────

        public LoginResponse Login(string username, string password,
                                   string deviceInfo, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username and password are required.");

            if (IsAccountLocked(username))
                throw new InvalidOperationException(
                    "Account locked due to too many failed attempts. Try again in 10 minutes.");

            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();

                int    userId   = 0;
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
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                        {
                            RegisterFailure(username);
                            throw new UnauthorizedAccessException("Invalid username or password.");
                        }
                        userId   = rd.GetInt32(0);
                        hash     = rd.IsDBNull(2) ? "" : rd.GetString(2);
                        roleId   = rd.GetInt32(3);
                        roleName = rd.IsDBNull(4) ? "Operator" : rd.GetString(4);
                    }
                }

                if (!BCrypt.Net.BCrypt.Verify(password, hash))
                {
                    RegisterFailure(username);
                    throw new UnauthorizedAccessException("Invalid username or password.");
                }

                var permissions = new List<string>();
                using (var cmd = new SqlCommand(
                    "SELECT PermissionCode FROM RolePermissions WHERE RoleId = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", roleId);
                    using (var rd = cmd.ExecuteReader())
                        while (rd.Read())
                            permissions.Add(rd.GetString(0));
                }

                ResetAttempts(username);

                string accessToken  = ApiJwtService.GenerateToken(userId, username, roleName, permissions);
                int    expiresIn    = ApiJwtService.GetAccessTokenLifetimeSeconds();
                string refreshToken = _refresh.Issue(userId, deviceInfo, ipAddress, out _);

                return new LoginResponse
                {
                    AccessToken  = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresIn    = expiresIn,
                    ExpiresAt    = DateTime.UtcNow.AddSeconds(expiresIn),
                    UserId       = userId,
                    Username     = username,
                    Role         = roleName,
                    Permissions  = permissions,
                };
            }
        }

        // ── Refresh ───────────────────────────────────────────────────────────

        public LoginResponse Refresh(string rawRefreshToken, string deviceInfo, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(rawRefreshToken))
                throw new ArgumentException("Refresh token is required.");

            var record = _refresh.Lookup(rawRefreshToken);

            if (record == null || record.ExpiryDate < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token is invalid or expired.");

            if (record.IsRevoked)
            {
                // Token was already used — reuse attack detected: revoke entire family
                _refresh.RevokeFamily(record.FamilyId);
                throw new InvalidOperationException("Refresh token reuse detected. All sessions revoked.");
            }

            // Mark the consumed token as revoked (one-time use)
            _refresh.RevokeToken(rawRefreshToken);

            // Load the user to rebuild claims (role/permissions may have changed)
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();

                int    userId   = 0;
                string username = null;
                int    roleId   = 0;
                string roleName = null;

                using (var cmd = new SqlCommand(
                    @"SELECT u.Id, u.Name, u.RoleId, r.Name AS RoleName
                      FROM Users u
                      INNER JOIN Roles r ON r.Id = u.RoleId
                      WHERE u.Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", record.UserId);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                            throw new UnauthorizedAccessException("User not found.");
                        userId   = rd.GetInt32(0);
                        username = rd.GetString(1);
                        roleId   = rd.GetInt32(2);
                        roleName = rd.IsDBNull(3) ? "Operator" : rd.GetString(3);
                    }
                }

                var permissions = new List<string>();
                using (var cmd = new SqlCommand(
                    "SELECT PermissionCode FROM RolePermissions WHERE RoleId = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", roleId);
                    using (var rd = cmd.ExecuteReader())
                        while (rd.Read())
                            permissions.Add(rd.GetString(0));
                }

                string newAccess  = ApiJwtService.GenerateToken(userId, username, roleName, permissions);
                int    expiresIn  = ApiJwtService.GetAccessTokenLifetimeSeconds();
                // Issue a rotated refresh token in the same family
                string newRefresh = _refresh.IssueInFamily(userId, record.FamilyId, deviceInfo, ipAddress);

                return new LoginResponse
                {
                    AccessToken  = newAccess,
                    RefreshToken = newRefresh,
                    ExpiresIn    = expiresIn,
                    ExpiresAt    = DateTime.UtcNow.AddSeconds(expiresIn),
                    UserId       = userId,
                    Username     = username,
                    Role         = roleName,
                    Permissions  = permissions,
                };
            }
        }

        // ── Logout ────────────────────────────────────────────────────────────

        public void Logout(string rawRefreshToken)
        {
            if (string.IsNullOrWhiteSpace(rawRefreshToken)) return;
            _refresh.RevokeToken(rawRefreshToken);
        }

        // ── Brute-force helpers (same stored procs as the desktop) ────────────

        bool IsAccountLocked(string username)
        {
            try
            {
                using (var conn = new SqlConnection(_conn))
                using (var cmd  = new SqlCommand("sp_LoginAttempts_CheckLock", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    using (var rd = cmd.ExecuteReader())
                        if (rd.Read()) return rd.GetInt32(rd.GetOrdinal("IsCurrentlyLocked")) == 1;
                }
            }
            catch { }
            return false;
        }

        void RegisterFailure(string username)
        {
            try
            {
                using (var conn = new SqlConnection(_conn))
                using (var cmd  = new SqlCommand("sp_LoginAttempts_RegisterFailure", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        void ResetAttempts(string username)
        {
            try
            {
                using (var conn = new SqlConnection(_conn))
                using (var cmd  = new SqlCommand("sp_LoginAttempts_Reset", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }
}
