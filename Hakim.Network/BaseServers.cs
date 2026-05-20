using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net;
using System.Windows.Forms;
using System.Diagnostics;

namespace Hakim.Network
{
  public abstract class BaseServers
  {

    #region const

    const ushort TerminalResponseoffset = 0x8000;

    #endregion

    #region Fields

    TerminalServer terminalServer;
    protected ClientServer ClientServer;
    public TerminalEventHandler TerminalStateChanged;
  
   
    #endregion

    #region constructor

    public BaseServers(string clientServerHost, int clientServerPort)
    {
      terminalServer = new TerminalServer();
      terminalServer.TerminalStateChanged += new TerminalEventHandler(TerminalServer_TerminalStateChanged);
      terminalServer.DataReceived += new ConnectionDataEventHandler(TerminalServer_DataReceived);

      ClientServer = new ClientServer(clientServerHost, clientServerPort);
      ClientServer.DataReceived += new ConnectionDataEventHandler(ClientServer_DataReceived);
    }

    #endregion  

    #region public Methods

    public void AddTerminals(IList<Terminal> terminals)
    {
      if (terminalServer != null)
      {
        terminalServer.AddTerminals(terminals);
      }
    }

    public void AddTerminal(Terminal terminal)
    {
      if (terminalServer != null)
      {
        terminalServer.AddTerminal(terminal);
      }
    }


    public void RemoveTerminals(IList<Terminal> terminals)
    {
      if (terminalServer != null)
      {
        terminalServer.RemoveTerminals(terminals);
      }
    }

    public void removeTerminal(Terminal terminal)
    {
      if (terminalServer != null)
      {
        terminalServer.RemoveTerminal(terminal);
      }
    }

    public void Close(int timeOut)
    {
     if (terminalServer != null)
     {
       terminalServer.Close();
     }

     if (ClientServer != null)
     {
       ClientServer.Close();
     }

     if (timeOut > 0)
     {
       Thread.Sleep(timeOut);
     }
    
}
    #endregion

    #region protected methods

    protected void OnTerminalStateChanged(TerminalEventArgs e)
    {
      if (TerminalStateChanged != null)
      {
        TerminalStateChanged(this, e);
      }
    }

    #endregion
    
    #region TerminalServer

    void TerminalServer_TerminalStateChanged(object sender, TerminalEventArgs e)
    {
      OnTerminalStateChanged(e);
    }

    void TerminalServer_DataReceived(object sender, ConnectionDataEventArgs e)
    {
       if (e.Data != null)
      {
        Debug.WriteLine("[SRV] TerminalServer_DataReceived RawCmd=0x" + e.Data.Command.ToString("X4") +
          " Source=" + e.Data.Source +
          " ContentLen=" + (e.Data.Content != null ? e.Data.Content.Length.ToString() : "null"));
        e.Data.Command -= TerminalResponseoffset;
        Debug.WriteLine("[SRV] After offset subtract Cmd=0x" + e.Data.Command.ToString("X4"));
        OnTerminalServerDataReceived(e);
        if (ClientServer != null)
        {
          ClientServer.CheckRegistredCommands(e.Data);
        }
      }
    }

    #endregion

    #region ClientServer

    void ClientServer_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      OnClientServerDataReceived(e);
    }

    #endregion

    #region virtual methods

    protected virtual void OnTerminalServerDataReceived(ConnectionDataEventArgs e)
    {
      if (e.Data != null && ClientServer != null)
      {
        switch (e.Data.Command)
        {
          case (ushort)TerminalCommands.GetDateTime:
            e.Data.Target = null;
            ClientServer.Send(e.Data);
            break;

          default:
            ClientServer.Send(e.Data);
            break;
        }
      }
    }

     protected virtual void OnClientServerDataReceived(ConnectionDataEventArgs e)
     {
      if (e.Data != null)
      {
        if (e.Data.Command >= (ushort)TerminalCommands.MinCommand &&
          e.Data.Command <= (ushort)TerminalCommands.MaxCommand)
        {
          OnTerminalCommandReceived(e);
        } else if (e.Data.Command >= (ushort)ServerCommands.MinCommand &&
          e.Data.Command <= (ushort)ServerCommands.UserCommand)
        {
          OnBaseServerCommandReceived(e);
        } else
        {
          OnUserServerCommandReceived(e);
        }
      }
     }
    
    protected virtual void OnTerminalCommandReceived(ConnectionDataEventArgs e)
    {
      if (e.Data != null && terminalServer != null)
      {
        switch (e.Data.Command)
        {
          case (ushort)TerminalCommands.SetDateTime:
            DateTime setDate = Conversion.ToDateTime(e.Data.Content);
            byte[] setBytes = Entities.GetBytes(setDate);
            e.Data.UpdateContent(setBytes);
            terminalServer.Send(e.Data);
            break;

          default:
            terminalServer.Send(e.Data);
            break;
        }
      }
    }
 
    protected virtual void OnBaseServerCommandReceived(ConnectionDataEventArgs e)
    {
      switch (e.Data.Command)
      {
        case (ushort) ServerCommands.GetAllTerminals:
        case (ushort)ServerCommands.GetConnectedTerminals:
          if (terminalServer != null)
          {
            List<Terminal> list = terminalServer.GetAllTerminals(e.Data.Command == (ushort)ServerCommands.GetConnectedTerminals);
            if (list != null)
            {
              ClientServer.Send(e.Data.Command, Conversion.GetBytes(list), new EndPointData(e.Data.Source));
            }
          }
          break;

        case (ushort) ServerCommands.RegisterTerminalCommand:
          if (ClientServer != null)
          {
            ClientServer.RegisterCommand(e.Data);
          }
          break;

        case (ushort)ServerCommands.UnRegisterTerminalCommand:
          if (ClientServer != null){
           ClientServer.RegisterCommand(e.Data);
          }
          break;
      }
    }

    protected virtual void OnUserServerCommandReceived(ConnectionDataEventArgs e)
    {
    }

    #endregion


  }
}
