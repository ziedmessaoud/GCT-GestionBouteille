using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        readonly string _conn       = ConfigurationManager.AppSettings["dbConnection2"] ?? "";
        readonly int    _expiryDays = int.TryParse(
            ConfigurationManager.AppSettings["JwtRefreshTokenDays"], out int d) ? d : 30;

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Generates and persists a brand-new refresh token (new family).</summary>
        public string Issue(int userId, string deviceInfo, string ipAddress, out Guid familyId)
        {
            familyId = Guid.NewGuid();
            return IssueInFamily(userId, familyId, deviceInfo, ipAddress);
        }

        /// <summary>Generates and persists a rotated refresh token within an existing family.</summary>
        public string IssueInFamily(int userId, Guid familyId, string deviceInfo, string ipAddress)
        {
            string raw   = GenerateSecureToken();
            string hash  = ComputeSha256(raw);
            DateTime exp = DateTime.UtcNow.AddDays(_expiryDays);

            using (var conn = new SqlConnection(_conn))
            using (var cmd  = new SqlCommand("sp_RefreshTokens_Insert", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId",     userId);
                cmd.Parameters.AddWithValue("@TokenHash",  hash);
                cmd.Parameters.AddWithValue("@FamilyId",   familyId);
                cmd.Parameters.AddWithValue("@ExpiryDate", exp);
                cmd.Parameters.AddWithValue("@DeviceInfo", (object)deviceInfo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IPAddress",  (object)ipAddress  ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return raw;
        }

        /// <summary>
        /// Returns the stored record for a raw token (for validation).
        /// Caller is responsible for checking IsRevoked and ExpiryDate.
        /// </summary>
        public RefreshTokenRecord Lookup(string rawToken)
        {
            string hash = ComputeSha256(rawToken);

            using (var conn = new SqlConnection(_conn))
            using (var cmd  = new SqlCommand("sp_RefreshTokens_Validate", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TokenHash", hash);
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new RefreshTokenRecord
                    {
                        Id         = rd.GetInt32(rd.GetOrdinal("Id")),
                        UserId     = rd.GetInt32(rd.GetOrdinal("UserId")),
                        TokenHash  = rd.GetString(rd.GetOrdinal("TokenHash")),
                        FamilyId   = rd.GetGuid(rd.GetOrdinal("FamilyId")),
                        ExpiryDate = rd.GetDateTime(rd.GetOrdinal("ExpiryDate")),
                        IsRevoked  = rd.GetBoolean(rd.GetOrdinal("IsRevoked")),
                        CreatedAt  = rd.GetDateTime(rd.GetOrdinal("CreatedAt")),
                        DeviceInfo = rd.IsDBNull(rd.GetOrdinal("DeviceInfo")) ? null : rd.GetString(rd.GetOrdinal("DeviceInfo")),
                        IPAddress  = rd.IsDBNull(rd.GetOrdinal("IPAddress"))  ? null : rd.GetString(rd.GetOrdinal("IPAddress")),
                    };
                }
            }
        }

        /// <summary>Revokes all tokens in a family (reuse-attack response).</summary>
        public void RevokeFamily(Guid familyId)
        {
            using (var conn = new SqlConnection(_conn))
            using (var cmd  = new SqlCommand("sp_RefreshTokens_RevokeFamily", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FamilyId", familyId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Revokes a single token by its raw value (logout or post-rotation mark).</summary>
        public void RevokeToken(string rawToken)
        {
            string hash = ComputeSha256(rawToken);

            using (var conn = new SqlConnection(_conn))
            using (var cmd  = new SqlCommand("sp_RefreshTokens_RevokeToken", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TokenHash", hash);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ── Crypto helpers ────────────────────────────────────────────────────

        static string GenerateSecureToken()
        {
            var bytes = new byte[32];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        static string ComputeSha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
