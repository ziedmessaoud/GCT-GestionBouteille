using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;

namespace Hakim.Network.Controls
{
  public partial class TerminalMonitor : UserControl
  {
    #region Fields

    const int RefreshTimeOut = 30 * 1000; // in ms

    public EventHandler RefreshTerminals;
    AutoResetEvent ev = null;
    RegisteredWaitHandle waitHandle = null;

    #endregion

    #region constructor

    public TerminalMonitor()
    {
      InitializeComponent();

      // Visual polish — override Designer defaults after init
      Font = new Font("Segoe UI", 9F);
      toolStripTerminalsBoard.BackColor  = Color.FromArgb(248, 248, 248);
      toolStripTerminalsBoard.RenderMode = ToolStripRenderMode.System;
      toolStripTerminalsBoard.GripStyle  = ToolStripGripStyle.Hidden;

      TerminalsListView.Font         = new Font("Segoe UI", 9F);
      TerminalsListView.BackColor    = Color.White;
      TerminalsListView.BorderStyle  = BorderStyle.None;
      TerminalsListView.HideSelection = false;
      TerminalsListView.GridLines    = false;
      TerminalsListView.Scrollable   = true;
    }

    #endregion

    #region TerminalMonitor

    private void TerminalMonitor_Load(object sender, EventArgs e)
    {
      try
      {
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_Name,  160);
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_IP,   130);
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_Port,  70);
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_State, 110);

        ev = new AutoResetEvent(false);
        waitHandle = ThreadPool.RegisterWaitForSingleObject(
          ev,
          new WaitOrTimerCallback(WaitForRefreshTerminals),
          "",
          RefreshTimeOut,
          false);
      }
      catch { }
    }

    #endregion

    #region internal methods

    public void UpdateMonitor(TerminalEventArgs e)
    {
      if (e.Terminal == null)
      {
        return;
      }
      try
      {
        Invoke(new MethodInvoker(delegate
        {
          try
          {
            foreach (ListViewItem itm in TerminalsListView.Items)
            {
              if ((string)itm.Tag == e.Terminal.UniqueId)
              {
                if (e.RemoveTerminal)
                {
                  itm.Remove();
                }
                else
                {
                  itm.ImageIndex = (int)e.Terminal.State;
                  itm.StateImageIndex = itm.ImageIndex;
                  itm.SubItems[3].Text = e.Terminal.State.ToString();
                }
                return;
              }
            }
            ListViewItem item = new ListViewItem(e.Terminal.Name.ToString());
            item.ImageIndex = (int)e.Terminal.State;
            item.StateImageIndex = item.ImageIndex;
            item.SubItems.Add(e.Terminal.EndPointData.EndPoint.Address.ToString());
            item.SubItems.Add(e.Terminal.EndPointData.EndPoint.Port.ToString());
            item.SubItems.Add(e.Terminal.State.ToString());
            item.Tag = e.Terminal.UniqueId;
            TerminalsListView.Items.Add(item);
          }
          catch (Exception ex)
          {
            // TO DO Handle Exception
          }
        }));
      }
      catch (Exception ex) {
        // To DO Handle Exception
      }
    }

    public void Close()
    {
      if (waitHandle != null)
      {
        waitHandle.Unregister(ev);
      }
    }

    private void WaitForRefreshTerminals(object state, bool timedOut)
    {
      OnRefreshTerminals(new EventArgs());
    }

    #endregion

    #region private methods

    void OnRefreshTerminals(EventArgs e)
    {
      if (RefreshTerminals != null)
      {
        RefreshTerminals(this, e);
      }
    }
    #endregion

    #region ToolStrip

    private void RefreshButton_Click(object sender, EventArgs e)
    {
      OnRefreshTerminals(new EventArgs());
    }

    private void ViewAsDetails_Click(object sender, EventArgs e)
    {
      TerminalsListView.View = View.Details;
    }

    private void ViewAsList_Click(object sender, EventArgs e)
    {
      TerminalsListView.View = View.List;
    }

    private void ViewAsIcon_Click(object sender, EventArgs e)
    {
      TerminalsListView.View = View.LargeIcon;
    }

     #endregion

  }
}
