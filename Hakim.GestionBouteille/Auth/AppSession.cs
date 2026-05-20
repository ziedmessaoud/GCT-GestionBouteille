using System.Collections.Generic;

namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Kept for backward compatibility. Delegates to SessionManager.
  /// Use SessionManager directly in new code.
  /// </summary>
  public static class AppSession
  {
    public static int    UserId   => SessionManager.UserId;
    public static string Username => SessionManager.Username;
    public static string Role     => SessionManager.RoleName;
    public static string Token    => SessionManager.Token;

    public static bool IsAuthenticated => SessionManager.IsAuthenticated;
    public static bool IsAdmin         => SessionManager.IsAdmin;

    public static void Clear() => SessionManager.Clear();
  }
}
