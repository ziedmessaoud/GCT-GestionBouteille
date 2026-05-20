using System;
using System.Collections.Generic;
using System.Text;

namespace Hakim.Network
{
  public enum ConnectionState
  {
    Disconnected = 0,
    Connecting = 1,
    Connected = 2,
  }

  public enum ConnectionType
  {
    none = 0,
    Terminal = 1,
    Client = 2,
    Server = 3
  }

  public enum TerminalCommands : ushort
  {
    MinCommand = 0x0000,
    UserCommand = 0x1000,
    MaxCommand = 0x1fff,

    GetDateTime = MinCommand + 1,
    SetDateTime = MinCommand + 2,
   }

  public enum ServerCommands : ushort
  {
    MinCommand = TerminalCommands.MaxCommand + 1,
    UserCommand = 0x3000,
    MaxCommand = 0x3fff,
    
    GetAllTerminals = MinCommand + 1,
    GetConnectedTerminals = MinCommand + 2,
    RegisterTerminalCommand = MinCommand + 3,
    UnRegisterTerminalCommand = MinCommand + 4,
  }


}
