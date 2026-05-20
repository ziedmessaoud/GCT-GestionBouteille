namespace Hakim.GestionBouteille.Api.Infrastructure
{
    /// <summary>
    /// Single source of truth for mapping terminal command codes to human-readable names.
    /// Mirrors the UserTerminalCommands enum from Hakim.GestionBouteille.Shared.
    /// </summary>
    internal static class OperationHelper
    {
        internal static string CommandToName(int cmd)
        {
            switch (cmd)
            {
                case 2:  return "Incoming";
                case 3:  return "Outgoing";
                case 4:  return "Filling";
                case 5:  return "Rejecting In";
                case 6:  return "Rejecting Out";
                case 7:  return "Painting In";
                case 8:  return "Painting Out";
                case 9:  return "Maintenance In";
                case 10: return "Maintenance Out";
                case 11: return "Replacement In";
                case 12: return "Replacement Out";
                case 13: return "Pressure Test";
                default: return $"Command {cmd}";
            }
        }
    }
}
