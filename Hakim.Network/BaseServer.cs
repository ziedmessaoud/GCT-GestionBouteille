using System;
using System.Collections.Generic;
using System.Text;

namespace Hakim.Network
{
  public class BaseServer : Object, IDataReceived
  {
    #region Fields

    ConnectionDataEventHandler dataReceived;

    #endregion

    #region protected Methods

    protected virtual void OnDataReceived(ConnectionDataEventArgs e)
    {
      if (DataReceived != null)
      {
        DataReceived(this, e);
      }
    }

    #endregion

    #region Send functions

    public void Send(UInt16 command)
    {
      Send(command, null as EndPointData);
    }

    public void Send(UInt16 command, EndPointData target)
    {
      ConnectionData data = new ConnectionData(command, EndPointData.Empty.EndPoint);
      data.Target = target;
      Send(data);
    }

    public void Send(UInt16 command, byte[] bytes)
    {
      Send(command, bytes, null);
    }

    public void Send(UInt16 command, byte[] bytes, EndPointData target)
    {
      ConnectionData data = new ConnectionData(command, EndPointData.Empty.EndPoint,
        Encoding.Default.GetString(bytes));
      data.Target = target;
      Send(data);
    }

    internal virtual void Send(ConnectionData data)
    {
    }
    
    #endregion

    #region IDataReceived Members

    public ConnectionDataEventHandler DataReceived
    {
      get
      {
        return dataReceived;
      }
      set
      {
        dataReceived = value;
      }
    }

    #endregion
  }
}
