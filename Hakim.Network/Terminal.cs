using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace Hakim.Network
{
  [Serializable]
  public class Terminal : Object, ICloneable
  {
    #region Fields

    public readonly string Name;
    internal readonly EndPointData EndPointData;
    public ConnectionState State;

    #endregion

    #region constructors

    public Terminal() : this("", 0) { }

    public Terminal(string hostName, int port) : this("", hostName, port, ConnectionState.Disconnected) { }

    public Terminal(string name, string hostName, int port) : this(name, hostName, port, ConnectionState.Disconnected) { }
    public Terminal(string name, string hostName, int port, ConnectionState state)
    {
      Name = name;
      //Version temporaire  à cause due probleme de xp Home & dns.GethostEntry
      
      IPAddress ip = new IPAddress(0);
      if (IPAddress.TryParse(hostName, out ip)){
        EndPointData = new EndPointData(new IPEndPoint(ip, port));
      } else {
        EndPointData = new EndPointData(hostName, port);
      }
      State = state;
    }
    
    #endregion

    #region properties

    public string UniqueId
    {
      get
      {
        return EndPointData.UniqueId; 
      }
    }
    internal bool IsConnectingd
    {
      get
      {
        return State == ConnectionState.Connecting;
      }
    }

    internal bool IsConnected
    {
      get
      {
        return State == ConnectionState.Connected;
      }
    }

    internal bool IsDisconnected
    {
      get
      {
        return State == ConnectionState.Disconnected;
      }
    }
    #endregion

    #region public methods

    public Terminal Clone()
    {
      return (Terminal)MemberwiseClone();
    }

    #endregion

    #region overrides

    public override bool Equals(Object obj)
    {
      return Equals(obj as Terminal);
    }

    public bool Equals(Terminal terminal){
      return terminal != null && terminal.UniqueId == UniqueId;
    }


    #endregion

    #region ICloneable Members

    object ICloneable.Clone()
    {
      return Clone();
    }

    #endregion
  }
}
