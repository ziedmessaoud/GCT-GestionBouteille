using System;
using System.Collections.Generic;
using System.Text;

namespace Hakim.GestionBouteille.Shared
{
  [Serializable]
  public class StatisticData
  {
    #region fields

    public readonly Byte Type;
    
    public long InComming;
    public long OutComming;
    
    public long Filling;

    public long RejectingIn;
    public long RejectingOut;

    public long PaintingIn;
    public long PaintingOut;

    public long MaintenanceIn;
    public long MaintenanceOut;

    public long ReplacementIn;
    public long ReplacementOut;

    public long PressureOK;
    public long PressureFailure;

    #endregion

    #region constructor

    public StatisticData(byte type)
    {
      Type = type;
    }
    #endregion

  #region methods


    public long GetValue(ushort command)
    {
      switch (command)
      {
        case 0:
          return Total;

        case (ushort)UserTerminalCommands.ScanModeInComming:
          return InComming;

        case (ushort)UserTerminalCommands.ScanModeOutComming:
          return OutComming; 

        case (ushort)UserTerminalCommands.ScanModeFilling:
          return Filling; 

        case (ushort)UserTerminalCommands.ScanModeRejectingIn:
          return RejectingIn;
 
        case (ushort)UserTerminalCommands.ScanModeRejectingOut:
          return RejectingOut;

        case (ushort)UserTerminalCommands.ScanModePaintingIn:
          return PaintingIn;

        case (ushort)UserTerminalCommands.ScanModePaintingOut:
          return PaintingOut;

        case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
          return MaintenanceIn;

        case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
          return MaintenanceOut;

        case (ushort)UserTerminalCommands.ScanModeReplacementIn:
          return ReplacementIn;

        case (ushort)UserTerminalCommands.ScanModeReplacementOut:
          return ReplacementOut;

        case (ushort)UserTerminalCommands.ScanModePressureTest:
          return PressureOK;

        default:
          return 0;
      }
    }

  #endregion

    #region properties
    public long Total
    {
      get
      {
        return InComming + OutComming + Filling + RejectingIn + RejectingOut + PaintingIn + PaintingOut +
          MaintenanceIn + MaintenanceOut + ReplacementIn + ReplacementOut + PressureOK + PressureFailure;
      }
    }
  #endregion



  }
}
