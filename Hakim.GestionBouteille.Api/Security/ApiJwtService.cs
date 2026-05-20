using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Hakim.GestionBouteille.Api.Security
{
    /// <summary>
    /// JWT service for the API. Uses the same secret/issuer as the desktop JwtService
    /// so tokens are interoperable. Extends the token with a permissions claim.
    /// </summary>
    internal static class ApiJwtService
    {
        static string Secret  => ConfigurationManager.AppSettings["JwtSecret"]  ?? "GCT-Bouteille-Secret-Key-2024!@#$";
        static string Issuer  => ConfigurationManager.AppSettings["JwtIssuer"]  ?? "Hakim.GestionBouteille";
        static int    ExpiryMinutes => int.TryParse(ConfigurationManager.AppSettings["JwtAccessTokenMinutes"], out int m) ? m : 15;

        static SymmetricSecurityKey Key =>
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret));

        public static int GetAccessTokenLifetimeSeconds() => ExpiryMinutes * 60;

        // ── Token generation ──────────────────────────────────────────────

        public static string GenerateToken(int userId, string username, string roleName,
                                           IEnumerable<string> permissions)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub,  username),
                new Claim("uid",                         userId.ToString()),
                new Claim(ClaimTypes.Role,               roleName),
                new Claim(JwtRegisteredClaimNames.Iss,   Issuer),
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
                // Permissions embedded so the API doesn't hit the DB on every request
                new Claim("permissions", string.Join(",", permissions)),
            };

            var token = new JwtSecurityToken(
                issuer:             Issuer,
                audience:           Issuer,
                claims:             claims,
                notBefore:          DateTime.UtcNow,
                expires:            DateTime.UtcNow.AddMinutes(ExpiryMinutes),
                signingCredentials: new SigningCredentials(Key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ── Token validation ──────────────────────────────────────────────

        public static ClaimsPrincipal ValidateToken(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            try
            {
                var handler    = new JwtSecurityTokenHandler();
                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer           = true,
                    ValidIssuer              = Issuer,
                    ValidateAudience         = true,
                    ValidAudience            = Issuer,
                    ValidateLifetime         = true,
                    IssuerSigningKey         = Key,
                    ValidateIssuerSigningKey = true,
                    ClockSkew                = TimeSpan.Zero,
                };
                SecurityToken validated;
                return handler.ValidateToken(token, parameters, out validated);
            }
            catch { return null; }
        }

        // ── Claim helpers ─────────────────────────────────────────────────

        public static int GetUserId(ClaimsPrincipal principal)
        {
            var claim = principal?.FindFirst("uid")?.Value;
            return int.TryParse(claim, out int id) ? id : 0;
        }

        public static string GetUsername(ClaimsPrincipal principal) =>
            principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        public static string GetRole(ClaimsPrincipal principal) =>
            principal?.FindFirst(ClaimTypes.Role)?.Value;

        public static string[] GetPermissions(ClaimsPrincipal principal)
        {
            var claim = principal?.FindFirst("permissions")?.Value;
            return string.IsNullOrEmpty(claim)
                ? new string[0]
                : claim.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
