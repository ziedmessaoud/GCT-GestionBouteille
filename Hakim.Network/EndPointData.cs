using System;
using System.Collections.Generic;
using System.Text;
using System.Net;

namespace Hakim.Network
{
  [Serializable]
  public class EndPointData
  {
    #region Fields

    public IPEndPoint EndPoint; 

    #endregion

    #region constructors

    public EndPointData(string hostName, int port)
    {
      IPAddress address;
      if (!IPAddress.TryParse(hostName, out address))
        address = Dns.GetHostAddresses(hostName)[0];
      EndPoint = new IPEndPoint(address, port);
    }

    public EndPointData(IPEndPoint ipEndPoint)
    {
      EndPoint = ipEndPoint;
    }

    public EndPointData(Terminal terminal) : this(terminal.EndPointData.EndPoint) { }

    #endregion

    #region properties

    internal string UniqueId
    {
      get
      {
        return string.Format("{0}:{1}", EndPoint.Address, EndPoint.Port);   
      }
    }

    internal static EndPointData Empty
    {
      get
      {
        return new EndPointData(new IPEndPoint(0, 0));
      }
    }
    #endregion
    
    internal static bool IsEmpty(EndPointData data)
    {
      return (data == null) ||
             (data.EndPoint == null) ||
             (data.EndPoint.Address == null) ||
             (BitConverter.ToUInt32(data.EndPoint.Address.GetAddressBytes(), 0) == 0);
    }
  }
}
