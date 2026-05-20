using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.Network.Controls;
using Hakim.GestionBouteille.Shared;
using Hakim.Network;
using System.Threading;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class Form1 : Form
  {
    #region Fields

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    ushort registredCommand;
    int count = 0;

    AutoResetEvent ev = null;
    RegisteredWaitHandle waitHandle = null;

    #endregion

    #region Constructor

    public Form1(ushort command)
    {
      InitializeComponent();

      registredCommand = command;

      Controls.Add(connectionCtl);

      connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
      connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
      connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

    #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      if (registredCommand > 0)
      {
        connectionCtl.RegisterTerminalCommand(registredCommand);
      }
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {

    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      try
      {
        if (e.Data != null)
        {
          if (e.Data.Command == registredCommand)
          {
            count++;
            lbCount.Invoke(new MethodInvoker(delegate { lbCount.Text = count.ToString(); })); ;
          }
          else if (e.Data.Command == (ushort)UserServerCommands.GetStatistics)
          {
            Statistics statistics = Common.ToStatistics(e.Data.Content);
            if (statistics != null && statistics.Count > 0)
            {
              //UpdateStatisticData(statistics.Values.GetEnumerator[0]);
            }
          }
          else if (e.Data.Command == (ushort)UserServerCommands.GetStatisticData)
          {
            StatisticData sData = Common.ToStatisticData(e.Data.Content);
            if (sData != null)
            {
              UpdateStatisticData(sData);
            }
          }
          else if (e.Data.Command == (ushort)UserTerminalCommands.ReadChipData)
          {
            BottleEntity bData = BottleEntity.CreateFullEntity(e.Data.Content);
          }
        }
      }
      catch
      { }
    }

    private void UpdateStatisticData(StatisticData sData)
    {
      try
      {
        lbStatistic.Invoke(new MethodInvoker(delegate { lbStatistic.Text = sData.PaintingIn.ToString(); }));
      }
      catch
      { }
     
    }

    #endregion

    #region Form

    private void Form1_Load(object sender, EventArgs e)
    {
      connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);

      ev = new AutoResetEvent(false);
      waitHandle = ThreadPool.RegisterWaitForSingleObject(
        ev,
        new WaitOrTimerCallback(WaitForRefreshStatistics),
        "",
        1000,
        false);
    }


    private void WaitForRefreshStatistics(object state, bool timedOut)
    {
      byte b;
      if (Byte.TryParse(textBox1.Text, out b))
      {
        connectionCtl.Send((ushort)UserServerCommands.GetStatisticData, new byte[] { b });
      }
    }

    private void button1_Click(object sender, EventArgs e)
    {
      connectionCtl.Send((ushort)TerminalCommands.GetDateTime);
    }

    private void button2_Click(object sender, EventArgs e)
    {
      connectionCtl.Send((ushort)UserServerCommands.GetStatistics);
    }

    private void button3_Click(object sender, EventArgs e)
    {
      byte b;
      if (Byte.TryParse(textBox1.Text, out b))
      {
        connectionCtl.Send((ushort)UserServerCommands.GetStatisticData, new byte[] { b });
      }
    }

    private void button4_Click(object sender, EventArgs e)
    {
      connectionCtl.Send((ushort)UserTerminalCommands.ReadChipData);
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (waitHandle != null)
      {
        waitHandle.Unregister(ev);
      }
    }


    private void button5_Click(object sender, EventArgs e)
    {
      BottleEntity data = new BottleEntity();
      MemoryStream ms = new MemoryStream();
      BinaryFormatter bf = new BinaryFormatter();
      bf.Serialize(ms, data);
      MessageBox.Show(BitConverter.ToString(ms.ToArray()));
    }

    #endregion
   
  }
}