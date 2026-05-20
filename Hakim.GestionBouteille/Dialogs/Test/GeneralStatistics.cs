using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hakim.Network.Controls;
using Hakim.Network;
using Hakim.GestionBouteille.Shared;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class GeneralStatistics : Form
  {
    #region Fields

    const int lines = 15;
    const int columns = 2;

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    ushort registredCommand;
    byte registredType;
    bool parType;
    long[,] PreviousGraphicData = new long[lines, columns];

    AutoResetEvent ev = null;
    RegisteredWaitHandle waitHandle = null;

    #endregion

    #region Constructor

    public GeneralStatistics() : this(0, 0, true) { }

    public GeneralStatistics(ushort command) : this(0, command, true) { }

    public GeneralStatistics(byte type, ushort command, bool parType)
    {
      InitializeComponent();
      ApplyLanguage();
      registredCommand = command;
      registredType = type;
      this.parType = parType;

      Controls.Add(connectionCtl);

      connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
      connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
      connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

    private void ApplyLanguage()
    {
      this.Text       = Properties.Resources.Label_Statistics;
      lbType.Text     = Properties.Resources.Search_ColType;
      lbCommand.Text  = Properties.Resources.Label_Operation;
      rbType.Text     = Properties.Resources.Label_ByType;
      rbOperation.Text = Properties.Resources.Label_ByOperation;
    }

    #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      ev = new AutoResetEvent(false);
      waitHandle = ThreadPool.RegisterWaitForSingleObject(
        ev,
        new WaitOrTimerCallback(WaitForRefreshStatistics),
        "",
        1000,
        false);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {

    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      if (e.Data != null && e.Data.Command == (ushort)UserServerCommands.GetStatistics)
      {
        Statistics statistics = Common.ToStatistics(e.Data.Content);
        if (statistics != null)
        {
          UpdateStatistics(statistics);
        }
      }
    }
  
    #endregion

    #region Form

    private void GeneralStatistics_Load(object sender, EventArgs e)
    {
      connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);

      UpdateGraph();
      graphCtl.PenCourbe[1] = new Pen(Color.Red, 3);
      graphCtl.barVisible[1] = true;

      // In-memory list — instant
      BindOperation();

      // DB-backed list — load in background
      Task.Run(() =>
      {
        var types = App.TypeList(true);
        BeginInvoke(new MethodInvoker(() =>
        {
          try
          {
            cbType.ValueMember   = "Key";
            cbType.DisplayMember = "Value";
            cbType.DataSource    = types;
            if (registredType > 0)
              cbType.SelectedText = registredType.ToString();
          }
          catch { }
        }));
      });
    }

    private void GeneralStatistics_FormClosing(object sender, FormClosingEventArgs e)
    {
      try
      {
        if (waitHandle != null)
        {
          waitHandle.Unregister(ev);
        }
        connectionCtl.CloseConnection();
      }
      catch { }
    }


    private void cbOperation_SelectedIndexChanged(object sender, EventArgs e)
    {
      ushort command = 0;
      if (ushort.TryParse(cbOperation.SelectedValue.ToString(), out command))
       {
         registredCommand = command;
         UpdateGraph();
       }
    }

    private void cbType_SelectedIndexChanged(object sender, EventArgs e)
    {
      byte type = 0;
      if (byte.TryParse(cbType.SelectedValue.ToString(), out type))
      {
        registredType = type;
        UpdateGraph();
      }
    }

    private void rbType_CheckedChanged(object sender, EventArgs e)
    {
      cbOperation.Enabled = true;
       parType = true;
    }

    private void rbOperation_CheckedChanged(object sender, EventArgs e)
    {
      cbOperation.Enabled = false;
       parType = false;
    }

    #endregion

    #region private methods

    private void WaitForRefreshStatistics(object state, bool timedOut)
    {
      connectionCtl.Send((ushort)UserServerCommands.GetStatistics);
    }

    private void UpdateStatistics(Statistics statistics)
    {
     
      int index = 0;
      long[,] GraphicData = new long[lines, columns];
      if (parType)
      {
        foreach (StatisticData sData in statistics.GetData(registredType, registredCommand))
        {
          GraphicData[index, 0] = sData.Type;
          GraphicData[index, 1] = sData.GetValue(registredCommand);

          index++;
        }
      }
      else
      {
        List<ushort> list = new List<ushort>();
        list.Add((ushort)UserTerminalCommands.ScanModeInComming);
        list.Add((ushort)UserTerminalCommands.ScanModeOutComming);
        list.Add((ushort)UserTerminalCommands.ScanModeFilling);
        list.Add((ushort)UserTerminalCommands.ScanModeRejectingIn);
        list.Add((ushort)UserTerminalCommands.ScanModeRejectingOut);
        list.Add((ushort)UserTerminalCommands.ScanModePaintingIn);
        list.Add((ushort)UserTerminalCommands.ScanModePaintingOut);
        list.Add((ushort)UserTerminalCommands.ScanModeMaintenanceIn);
        list.Add((ushort)UserTerminalCommands.ScanModeMaintenanceOut);
        list.Add((ushort)UserTerminalCommands.ScanModeReplacementIn);
        list.Add((ushort)UserTerminalCommands.ScanModeReplacementOut);
        list.Add((ushort)UserTerminalCommands.ScanModePressureTest);
        foreach (ushort cmd in list)
        {
          GraphicData[index, 0] = cmd;
          long n = 0;
          foreach (StatisticData sData in statistics.GetData(registredType, cmd))
          {
            n += sData.GetValue(cmd);
          }
          GraphicData[index, 1] = n;
          index++;
        }
      }

      for (int i = 0; i < lines; i++)
      {
        for (int j = 0; j < columns; j++)
        {
          if (GraphicData[i, j] !=  PreviousGraphicData[i, j])
          {
            UpdateStatistics(GraphicData);
            return;
        }
        }
      }
    }


    void UpdateStatistics(long[,] data)
    {
      try
      {
        graphCtl.Invoke(new MethodInvoker(delegate
          {
            this.
            graphCtl.chartdata = data;
            graphCtl.Refresh();
          }));

        for (int i = 0; i < lines; i++)
        {
          for (int j = 0; j < columns; j++)
          {
            PreviousGraphicData[i, j] = data[i, j];
          }
        }
      }
      catch
      { }
    }
    
    private void BindOperation()
    {
      try
      {
        cbOperation.ValueMember = "Key";
        cbOperation.DisplayMember = "Value";
        cbOperation.DataSource = App.OperationList(true);      
       
        if (registredCommand > 0)
        {
          cbOperation.SelectedValue = registredCommand;
        }
      }
      catch 
      {
      }
    }

    private void BindType()
    {
      try
      {
        cbType.ValueMember = "Key";
        cbType.DisplayMember = "Value";
        cbType.DataSource = App.TypeList(true);

        if (registredType > 0)
        {
          cbType.SelectedText = registredType.ToString();
        }
      }
      catch 
      {
      }
    }

    void UpdateGraph()
    {
      graphCtl.NomTitre = string.Format("Type: {0}, {1}", registredType, registredCommand);
    }

    #endregion
  
  }
}