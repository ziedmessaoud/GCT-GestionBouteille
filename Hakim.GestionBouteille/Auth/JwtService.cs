using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Real HS256 JWT using System.IdentityModel.Tokens.Jwt.
  /// </summary>
  public static class JwtService
  {
    static SymmetricSecurityKey Key =>
      new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings.SecretKey));

    // ── Public API ────────────────────────────────────────────────

    public static string GenerateToken(int userId, string username, string role)
    {
      var claims = new List<Claim>
      {
        new Claim(JwtRegisteredClaimNames.Sub,  username),
        new Claim("uid",                         userId.ToString()),
        new Claim(ClaimTypes.Role,               role),
        new Claim(JwtRegisteredClaimNames.Iss,   JwtSettings.Issuer),
        new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
      };

      var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken(
        issuer:             JwtSettings.Issuer,
        audience:           JwtSettings.Issuer,
        claims:             claims,
        notBefore:          DateTime.UtcNow,
        expires:            DateTime.UtcNow.AddHours(JwtSettings.ExpiryHours),
        signingCredentials: creds);

      return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Validates token and returns the principal, or null if invalid/expired.
    /// </summary>
    public static ClaimsPrincipal ValidateToken(string token)
    {
      if (string.IsNullOrEmpty(token)) return null;
      try
      {
        var handler = new JwtSecurityTokenHandler();
        var parameters = new TokenValidationParameters
        {
          ValidateIssuer           = true,
          ValidIssuer              = JwtSettings.Issuer,
          ValidateAudience         = true,
          ValidAudience            = JwtSettings.Issuer,
          ValidateLifetime         = true,
          IssuerSigningKey         = Key,
          ValidateIssuerSigningKey = true,
          ClockSkew                = TimeSpan.Zero,
        };

        SecurityToken validated;
        return handler.ValidateToken(token, parameters, out validated);
      }
      catch
      {
        return null;
      }
    }
  }
}
