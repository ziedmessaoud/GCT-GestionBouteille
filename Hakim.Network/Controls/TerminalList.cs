using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Net;

namespace Hakim.Network.Controls
{
  public partial class TerminalList : UserControl{

   #region nested types

    public enum TerminalListType{
      None = 0,
      DateTime = 1,
    }

   #endregion

   #region fields

  TerminalListType terminalListType = TerminalListType.None;

   #endregion

   #region constructor

   public TerminalList()
   {
    InitializeComponent();
   }

   #endregion

   #region TerminalList

  private void TerminalList_Load(object sender, EventArgs e)
  {
   TerminalsListView.View = View.Details;
  }
    
   #endregion

   #region public methods

   public void UpdateList(List<Terminal> list, TerminalListType terminalListType)
  {
  try
   {
    this.terminalListType = terminalListType;
    Invoke(new MethodInvoker(delegate
    {
      try
      {
        TerminalsListView.Items.Clear();
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_Name, 130);
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_IP, 80);
        TerminalsListView.Columns.Add(Properties.Resources.Terminal_Port, 50);
      
        switch (terminalListType)
        {
          case TerminalListType.DateTime:
            TerminalsListView.CheckBoxes = true;
            TerminalsListView.Columns.Add(Properties.Resources.Terminal_DateTime, 130);
            break; 
        }

        foreach (Terminal terminal in list)
        {
          ListViewItem item = new ListViewItem(terminal.Name.ToString());
          item.ImageIndex = 0;
          item.SubItems.Add(terminal.EndPointData.EndPoint.Address.ToString());
          item.SubItems.Add(terminal.EndPointData.EndPoint.Port.ToString());   
          item.Tag = terminal;

          switch (terminalListType)
          {
            case TerminalListType.DateTime:
              item.SubItems.Add("");
              break;
          }
       
          TerminalsListView.Items.Add(item);
        }
      }
      catch
      {
        //To Do: Handle Exception
      }
    }));
      }
      catch
      {
        //To Do: Handle Exception
      }
    }

    internal void UpdateItem(IPEndPoint source, string text)
    {
      try
      {
        if (source != null && terminalListType == TerminalListType.DateTime)
        {
          EndPointData endPointData = new EndPointData(source);
          Invoke(new MethodInvoker(delegate
          {
            try
            {
              foreach (ListViewItem item in TerminalsListView.Items)
              {
                Terminal terminal = item.Tag as Terminal;
                if (terminal != null && terminal.UniqueId == endPointData.UniqueId)
                {
                  item.SubItems[3].Text = text;
                  return;
                }
              }
            }
            catch { }
          }));
        }
      }
      catch { }
    }

    internal void UpdateItem(IPEndPoint source, DateTime date)
    {
      try
      {
        if (source != null)
        {
          EndPointData endPointData = new EndPointData(source);
          switch (terminalListType)
          {
            case TerminalListType.DateTime:
              Invoke(new MethodInvoker(delegate
              {
                try
                {
                  foreach (ListViewItem item in TerminalsListView.Items)
                  {
                    Terminal terminal = item.Tag as Terminal;
                    if (terminal != null && terminal.UniqueId == endPointData.UniqueId)
                    {
                      item.SubItems[3].Text = date.ToString();
                      return;
                    }
                  }
                }
                catch { }
              }));
              break;
          }
        }
      }
      catch { }
    }

    
   
    #endregion

   #region ToolStrip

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

   #region Internal properties

    internal List<Terminal> CheckedTerminals
    {
      get
      {
        List<Terminal> list = new List<Terminal>();
        foreach (ListViewItem item in TerminalsListView.Items)
        {
          if (item.Checked)
          {
            Terminal terminal = item.Tag as Terminal;
            if (terminal != null)
            {
              list.Add(terminal.Clone());
            }
          }
        }
        return list;
      }
    }

    internal List<EndPointData> CheckedEndPoints
    {
      get
      {
        List<EndPointData> list = new List<EndPointData>();
        foreach (ListViewItem item in TerminalsListView.Items)
        {
          if (item.Checked)
          {
            Terminal terminal = item.Tag as Terminal;
            if (terminal != null)
            {
              list.Add(terminal.Clone().EndPointData);
            }
          }
        }
        return list;
      }
    }

   #endregion

   #region internal methods

    internal void CheckAll()
    {
      SetChecked(true);
    }

    internal void UnCheckAll()
    {
      SetChecked(false);
    }

    void SetChecked(bool isChecked)
    {
      if (TerminalsListView.CheckBoxes)
      {
        try
        {
          
                Invoke(new MethodInvoker(delegate
                {
                  try
                  {
                    foreach (ListViewItem item in TerminalsListView.Items)
                    {
                        item.Checked = isChecked;

                      }
                    }
                  catch
                  {
                    // TO DO Handle Exception
                  }
                }));
            }
        catch
        {
          // To DO Handle Exception
        }
      }
    }

   #endregion
    
 }
}

