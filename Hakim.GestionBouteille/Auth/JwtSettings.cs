namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Central place to store JWT configuration values.
  /// Change SecretKey to a long random string before production deployment.
  /// </summary>
  internal static class JwtSettings
  {
    /// <summary>HMAC-SHA256 signing secret — at least 32 characters.</summary>
    internal const string SecretKey = "GCT-Bouteille-Secret-Key-2024!@#$";

    /// <summary>Token lifetime in hours.</summary>
    internal const int ExpiryHours = 8;

    /// <summary>Issuer claim written into every token.</summary>
    internal const string Issuer = "Hakim.GestionBouteille";
  }
}
