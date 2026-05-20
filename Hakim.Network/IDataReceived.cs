using System;
using System.Collections.Generic;
using System.Text;

namespace Hakim.Network
{
  internal interface IDataReceived
  {
    ConnectionDataEventHandler DataReceived
    {
      get;
      set;
    }
  }
}
