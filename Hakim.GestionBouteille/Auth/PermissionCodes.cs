namespace Hakim.GestionBouteille.Auth
{
  /// <summary>
  /// Central registry of all permission code strings.
  /// Use these constants everywhere — never hard-code the strings.
  /// </summary>
  public static class PermissionCodes
  {
    // ── Data Management ───────────────────────────────────────────
    public const string ViewManufacturers = "VIEW_MANUFACTURERS";
    public const string EditManufacturers = "EDIT_MANUFACTURERS";

    public const string ViewFillers       = "VIEW_FILLERS";
    public const string EditFillers       = "EDIT_FILLERS";

    public const string ViewSites         = "VIEW_SITES";
    public const string EditSites         = "EDIT_SITES";

    public const string ViewBottleTypes   = "VIEW_BOTTLE_TYPES";
    public const string EditBottleTypes   = "EDIT_BOTTLE_TYPES";

    public const string ViewTerminals     = "VIEW_TERMINALS";
    public const string EditTerminals     = "EDIT_TERMINALS";

    public const string ViewOptions       = "VIEW_OPTIONS";
    public const string EditOptions       = "EDIT_OPTIONS";

    // ── Operations ────────────────────────────────────────────────
    public const string ViewReadingData   = "VIEW_READING_DATA";
    public const string AccessStatistics  = "ACCESS_STATISTICS";
    public const string AccessReports     = "ACCESS_REPORTS";
    public const string ProgramBottles    = "PROGRAM_BOTTLES";

    // ── Administration ────────────────────────────────────────────
    public const string ManageUsers       = "MANAGE_USERS";
    public const string ManageRoles       = "MANAGE_ROLES";
  }
}
