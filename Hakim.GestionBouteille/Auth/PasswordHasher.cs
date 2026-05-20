using System;

namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Wraps BCrypt.Net-Next for password hashing and verification.
  /// NuGet package: BCrypt.Net-Next  (packages.config)
  /// </summary>
  public static class PasswordHasher
  {
    // Cost factor 12 = ~250 ms per hash on modern hardware (good balance)
    private const int WorkFactor = 12;

    /// <summary>
    /// Hashes a plain-text password.  Call this when creating / updating a user.
    /// The returned string is 60 characters and safe to store in the database.
    /// </summary>
    public static string Hash(string plainPassword)
    {
      if (string.IsNullOrEmpty(plainPassword))
        throw new ArgumentException("Password cannot be empty.", "plainPassword");

      return BCrypt.Net.BCrypt.HashPassword(plainPassword, WorkFactor);
    }

    /// <summary>
    /// Verifies a plain-text password against a BCrypt hash stored in the database.
    /// Returns false (never throws) if the hash is malformed or the password is wrong.
    /// </summary>
    public static bool Verify(string plainPassword, string storedHash)
    {
      if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(storedHash))
        return false;

      try
      {
        return BCrypt.Net.BCrypt.Verify(plainPassword, storedHash);
      }
      catch
      {
        // BCrypt throws SaltParseException for non-BCrypt hashes (e.g. legacy plain text)
        return false;
      }
    }
  }
}
