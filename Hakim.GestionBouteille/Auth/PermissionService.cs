namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Single entry point for permission checks throughout the application.
  /// Admin role bypasses all permission checks automatically.
  /// </summary>
  public static class PermissionService
  {
    /// <summary>
    /// Returns true if the current user has the given permission code,
    /// or if they are an Admin (Admin has all permissions).
    /// </summary>
    public static bool Has(string code)
    {
      if (!SessionManager.IsAuthenticated) return false;
      if (SessionManager.IsAdmin)          return true;
      return SessionManager.Permissions.Contains(code);
    }
  }
}
