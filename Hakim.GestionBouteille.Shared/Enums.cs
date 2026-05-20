using System;
using System.Collections.Generic;
using System.Text;
using Hakim.Network;

namespace Hakim.GestionBouteille.Shared
{

  public enum UserTerminalCommands : ushort
  {
    GetBouteilleId = TerminalCommands.UserCommand + 1,  // L: 01 H:90
    ScanModeInComming = TerminalCommands.UserCommand + 2,// L: 02 H:90
    ScanModeOutComming = TerminalCommands.UserCommand + 3,// L: 03 H:90
    ScanModeRejectingIn = TerminalCommands.UserCommand + 4,// L: 04 H:90
    ScanModeFilling = TerminalCommands.UserCommand + 5,// L: 05 H:90
    ScanModePaintingIn = TerminalCommands.UserCommand + 6,// L: 06 H:90
    ScanModeMaintenanceIn = TerminalCommands.UserCommand + 7,// L: 07 H:90
    ScanModeReplacementIn = TerminalCommands.UserCommand + 8,// L: 08 H:90
    ScanModePressureTest = TerminalCommands.UserCommand + 9,// L: 09 H:90
    ReadChipData = TerminalCommands.UserCommand + 10,// L: 10 H:90// L:A H:90
    SaveChipData = TerminalCommands.UserCommand + 11,// L: 11 H:90//L:B H:90 
    ScanModeRejectingOut = TerminalCommands.UserCommand + 12,// L: 12 H:90 //L:C H:90
    ScanModePaintingOut = TerminalCommands.UserCommand + 13,// L: 13 H:90  // L:D H:90
    ScanModeMaintenanceOut = TerminalCommands.UserCommand + 14,// L: 14 H:90 // L:E H:90
    ScanModeReplacementOut = TerminalCommands.UserCommand + 15,// L: 15 H:90 // L:F H:90
  }

  public enum UserServerCommands : ushort
  {
    GetStatisticData = ServerCommands.UserCommand + 1, // get statistics of one type
    GetStatistics = ServerCommands.UserCommand + 2, // get statistics of all type
  }

  public enum BottleEntityType
  {
    Full = 0,
    Light = 1,
  }
}
