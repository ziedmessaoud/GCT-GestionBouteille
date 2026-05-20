using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net.Sockets;
using System.Diagnostics;
using System.Net;

namespace Hakim.Network
{
  public class Connection : Object, IDataReceived
  {
    #region Fields
    protected readonly ConnectionType ConnectionType;
    protected EndPointData EndPointData;
    protected string Name = "Connection";
    protected TcpClient Client;

    NetworkStream networkStream;
    bool abortConnectionThread;
    bool abortDequeueThread;
    bool running;
    string buffer = "";
    readonly Thread DequeueThread;
    Thread ConnectionThread;

    public ConnectionEventHandler BeginConnection;
    public ConnectionErrorEventHandler ConnectionError;
    public ConnectionEventHandler ConnectionEstablished;
    public ConnectionEventHandler ConnectionClosed;
    internal ConnectionEventHandler TerminateConnection;
    ConnectionDataEventHandler dataReceived;

    Object lockObject = new Object();
    protected readonly ManualResetEvent SyncEvent = new ManualResetEvent(false);

    readonly Queue<ConnectionData> OutQueue = new Queue<ConnectionData>();
    
    #endregion

    #region Constructor
    internal Connection(ConnectionType connectionType)
    {
      ConnectionType = connectionType;
      DequeueThread = new Thread(new ThreadStart(Dequeue));
      DequeueThread.Start();
    }

    #endregion

    #region internal Methods

    internal void Connect()
    {
      RefreshConnection();
    }

    internal void Close()
    {
      Debug.Print(string.Format("Connection {0} is closing", EndPointData.UniqueId)); 
      abortDequeueThread = true;
    }
    
    internal void RefreshConnection()
    {
      if (running)
      {
        return;
      }
      DoConnection();
    }

    #endregion

    #region private Methods

    void DoConnection() {
      ConnectionThread = new Thread(new ThreadStart(HandleConnection));
      ConnectionThread.Start();
    }

    #endregion

    #region Send functions

    public void Send(UInt16 command)
    {
      Send(command, null as EndPointData);
    }

    public void Send(UInt16 command, EndPointData target)
    {
      ConnectionData data = new ConnectionData(command, EndPointData.EndPoint);
      data.Target = target;
      Send(data);
    }

    public void Send(UInt16 command, byte[] bytes)
    {
      Send(command, bytes, null as EndPointData);
    }

    public void Send(UInt16 command, byte[] bytes, EndPointData target)
    {
      ConnectionData data = new ConnectionData(command, EndPointData.EndPoint,
        Encoding.Default.GetString(bytes));
      data.Target = target;
      Send(data);
    }

    public void Send(UInt16 command, List<EndPointData> targetList)
    {
      Send(command, null, targetList);
    }

    public void Send(UInt16 command, byte[] bytes, List<EndPointData> targetList)
    {
      foreach (EndPointData target in targetList)
      {
        Send(command, bytes, target);
      }
    }

    internal void Send(ConnectionData data)
    {
      if (OutQueue != null && data != null)
      {
        lock(OutQueue){
          OutQueue.Enqueue(data);
        }
      }
    }

    #endregion

    #region protected methods

    protected virtual void OnDataReceived(ConnectionDataEventArgs e)
    {
      if (DataReceived != null)
      {
        DataReceived(this, e);
      }
    }
    #endregion

    #region Properties

    public virtual bool IsConnected
    {
      get
      {
        return Client != null && Client.Connected;
      }
    }

    internal string UniqueID
    {
      get
      {
        return EndPointData.UniqueId;
      }
    }


    #endregion

    #region virtual methods

    protected virtual void OnBeginConnection(ConnectionEventArgs e){
      if (BeginConnection != null)
      {
        BeginConnection(this, e);
      }
    }

    protected virtual void OnConnectionEstablished(ConnectionEventArgs e) {
      if (ConnectionEstablished != null)
      {
        ConnectionEstablished(this, e);
      }
    }

    protected virtual void OnConnectionClosed(ConnectionEventArgs e)
    {
      if (ConnectionClosed != null)
      {
        ConnectionClosed(this, e);
      }
    }

    protected virtual void OnTerminateConnection(ConnectionEventArgs e) {
      if (TerminateConnection != null)
      {
        TerminateConnection(this, e);
      }
    }

    protected virtual void OnConnectionError(ConnectionErrorEventArgs e)
    {
      if (ConnectionError != null)
      {
        ConnectionError(this, e);
      }
    }

    protected virtual void OnReadingError(Exception ex)
    {
      Debug.Print(ex.Message);
    }

    protected virtual void OnEvaluatingError(Exception ex) {
      Debug.Print(ex.Message);
    }

    protected virtual bool TargetEnabled
    {
      get
      {
        return true;
      }
    }
     
    #endregion

    #region IDataReceived Members

    public ConnectionDataEventHandler DataReceived
    {
      get {
        return dataReceived;
      }

      set {
        dataReceived = value;
      }
    }
    
    #endregion

    #region Thread method

    void HandleConnection()
    {
      try
      {
        if (SyncEvent.WaitOne(new TimeSpan(0, 0, 10), false))
        {
          lock (lockObject)
          {
            if (running)
            {
              return;
            }
            if (!abortConnectionThread)
            {
              if (ConnectionType != ConnectionType.Server)
              {
                try
                {
                  OnBeginConnection(new ConnectionEventArgs(EndPointData));
                  Client = new TcpClient(EndPointData.EndPoint.Address.ToString(), EndPointData.EndPoint.Port);

                  if (Client == null)
                  {
                    OnConnectionError(new ConnectionErrorEventArgs(EndPointData, 
                      new Exception(Properties.Resources.ConnectionError_ClientIsNull)));
                    return;
                  }
                }
                catch (Exception ex)
                {
                  OnConnectionError(new ConnectionErrorEventArgs(EndPointData, ex));
                  return;
                }
              }
              else if (Client == null)
              {
                OnConnectionError(new ConnectionErrorEventArgs(EndPointData,
                  new Exception(Properties.Resources.ConnectionError_ClientIsNull)));
                return;
              }

              int counter = 0;

              while (!abortConnectionThread && !Client.Connected)
              {
                Thread.Sleep(100);
                counter++;
                if (counter > 50)
                {
                  OnConnectionError(new ConnectionErrorEventArgs(EndPointData,
                    new Exception(Properties.Resources.ConnectionError_Timeout)));
                  return;
                }
              }

              if (!abortConnectionThread && Client.Connected)
              {
                if (ConnectionType == ConnectionType.Client)
                {
                  EndPointData = new EndPointData(Client.Client.LocalEndPoint as IPEndPoint);
                }
                OnConnectionEstablished(new ConnectionEventArgs(EndPointData));
                networkStream = Client.GetStream();
              }
              running = true;
            }
            if (!abortConnectionThread && Client.Connected)
            {
              Running();
            }
          }
        }
        else
        {
          OnConnectionError(new ConnectionErrorEventArgs(EndPointData,
            new Exception(Properties.Resources.ConnectionError_NoSynchronisation)));
          return;
        }

        if (Client != null && Client.Connected)
        {
          Client.Close();
        }

        OnConnectionClosed(new ConnectionEventArgs(EndPointData));
      }
      finally
      {
        lock (lockObject)
        {
          abortDequeueThread = false;
          abortConnectionThread = false;
          running = false;
          OnTerminateConnection(new ConnectionEventArgs(EndPointData));
        }
      }
    }

    void Running()
    {
     
      while (!abortConnectionThread && Client.Connected)
      {
        
        #region Reading Data
        try
        {
          buffer += SocketOperations.SocketRead(networkStream);
        }
        catch (Exception ex)
        {
          OnReadingError(ex);
          return;
        }

        #endregion

        #region Evaluating Data

        if (buffer.Length > 0)
        {
          try
          {
            string s = buffer;       
            ConnectionData data = ConnectionData.Create(ref buffer, TargetEnabled);
            if (data != null)
            {
              OnDataReceived(new ConnectionDataEventArgs(data));
            }
          }
          catch (Exception ex)
          {
            OnEvaluatingError(ex);
          }
        }

        #endregion

        #region waiting

        //SendDummyCommand();

        Thread.Sleep(50);

        

        #endregion
      }
      Debug.Print (string.Format("Connection {0} closed", EndPointData.UniqueId)); 
    }

    private void SendDummyCommand()
    {
      lock (OutQueue)
      {
        if (OutQueue.Count == 0)
        {
          Send(new ConnectionData());
        }
      }
    }

    #endregion

    #region dequeue thread methods

    void Dequeue()
    {
      try
      {
        while (!abortDequeueThread)
        {
          ConnectionData data = null;

          lock (OutQueue)
          {
            if (OutQueue.Count > 0)
            {
              data = OutQueue.Dequeue();
            }
          }

          if (data != null)
          {
            // 🔥 CONSTRUIRE LE PACKET COMPLET POUR DEBUG
            List<byte> fullPacket = new List<byte>();

            // HEADER
            fullPacket.AddRange(ConnectionData.BeginBytes);

            // COMMAND
            fullPacket.AddRange(BitConverter.GetBytes(data.Command));

            // SOURCE (IP + PORT)
            if (data.Source != null)
            {
              fullPacket.AddRange(data.Source.Address.GetAddressBytes());
              fullPacket.AddRange(BitConverter.GetBytes((UInt16)data.Source.Port));
            }

            // LENGTH
            fullPacket.AddRange(BitConverter.GetBytes((UInt16)data.Content.Length));

            // CONTENT
            if (data.Content.Length > 0)
            {
              fullPacket.AddRange(data.ContentAsBytes);
            }

            // CRC
            data.CalcCRC();
            fullPacket.AddRange(BitConverter.GetBytes(data.CRC));

            // TARGET
            if (TargetEnabled)
            {
              if (data.Target != null)
              {
                fullPacket.AddRange(data.Target.EndPoint.Address.GetAddressBytes());
                fullPacket.AddRange(BitConverter.GetBytes((UInt16)data.Target.EndPoint.Port));
              }
              else
              {
                fullPacket.AddRange(new byte[] { 255, 255, 255, 255, 0, 0 });
              }
            }

            // END
            fullPacket.AddRange(ConnectionData.StopBytes);

            // 🔥 DEBUG OUTPUT
            Debug.WriteLine("FULL SENT DEC: " + string.Join(" ", fullPacket));
            Debug.WriteLine("FULL SENT HEX: " + BitConverter.ToString(fullPacket.ToArray()));

            // ===== ENVOI RÉEL =====
            SocketOperations.Send(networkStream, ConnectionData.BeginBytes);
            SocketOperations.Send(networkStream, BitConverter.GetBytes(data.Command));

            SocketOperations.Send(networkStream, data.Source);
            SocketOperations.Send(networkStream, BitConverter.GetBytes((UInt16)data.Content.Length));

            if (!TargetEnabled)
            {
              Thread.Sleep(300);
            }

            if (data.Content.Length > 0)
            {
              SocketOperations.Send(networkStream, data.ContentAsBytes);
            }

            SocketOperations.Send(networkStream, BitConverter.GetBytes(data.CRC));

            if (TargetEnabled)
            {
              if (data.Target != null)
              {
                SocketOperations.Send(networkStream, data.Target.EndPoint);
              }
              else
              {
                SocketOperations.Send(networkStream, null as IPEndPoint);
              }
            }

            if (data.Command == (ushort)TerminalCommands.GetDateTime)
            {
              SocketOperations.Send(networkStream, new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 });
            }
            else if (data.Command == (ushort)TerminalCommands.SetDateTime)
            {
              SocketOperations.Send(networkStream, new byte[] { 0 });
            }

            SocketOperations.Send(networkStream, ConnectionData.StopBytes);

            if (!TargetEnabled)
            {
              Thread.Sleep(2000);
            }
          }

          Thread.Sleep(50);
        }
      }
      catch { }

      Debug.Print(string.Format("DeQueue Thread {0} closed", EndPointData.UniqueId));
      abortDequeueThread = false;
      abortConnectionThread = true;
    }
    #endregion
  }
}
