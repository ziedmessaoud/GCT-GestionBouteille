using System.Collections.Generic;

namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Holds the authenticated user's identity and permissions for the lifetime
  /// of the application session. Set once on login, cleared on logout.
  /// </summary>
  public static class SessionManager
  {
    // ── Identity ──────────────────────────────────────────────────
    public static int    UserId   { get; private set; }
    public static string Username { get; private set; }
    public static string Token    { get; private set; }

    // ── Role ──────────────────────────────────────────────────────
    public static int    RoleId   { get; private set; }
    public static string RoleName { get; private set; }

    // ── Permissions ───────────────────────────────────────────────
    public static List<string> Permissions { get; private set; } = new List<string>();

    // ── Helpers ───────────────────────────────────────────────────
    public static bool IsAuthenticated => !string.IsNullOrEmpty(Token);
    public static bool IsAdmin         => RoleName == "Admin";

    // ── Internal API (called by AuthService) ──────────────────────
    internal static void Set(int userId, string username,
                             int roleId, string roleName,
                             string token, List<string> permissions)
    {
      UserId      = userId;
      Username    = username;
      RoleId      = roleId;
      RoleName    = roleName;
      Token       = token;
      Permissions = permissions ?? new List<string>();
    }

    public static void Clear()
    {
      UserId      = 0;
      Username    = null;
      Token       = null;
      RoleId      = 0;
      RoleName    = null;
      Permissions = new List<string>();
    }
  }
}
