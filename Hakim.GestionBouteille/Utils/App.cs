using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.IO;
using Hakim.GestionBouteille.Shared;
using Hakim.GestionBouteille.Data;

namespace Hakim.GestionBouteille.Utils
{
  internal static class App
  {

    #region nested types

    internal enum SqlClientExceptionNumbers : int{
    
     ForeignIndex = 547,
     UniqueIndex = 2601,
    }
  
    #endregion

    #region fields

    internal static OptionData CurrentOptions = new OptionData();

    #endregion

    #region constructor

    static App()
    {
      LoadOptions();
    }

    internal static void LoadOptions()
    {
      try
      {
        Options options = new Options();
        options.LoadOptions(CurrentOptions);
      }
      catch { }
    }

    #endregion

    internal static DataRow GetSelectedRow(DataGridView grid)
    {
      try
      {
        if (grid.DataSource != null)
        {
          BindingManagerBase bm = grid.BindingContext[grid.DataSource, grid.DataMember];
          if (bm.Current != null)
          {
            return ((DataRowView)(bm.Current)).Row;           
          }
        }
        return null;
      }
      catch
      {
        return null;
      }
    }

    internal static void SetSelectedRow(DataGridView grid, 
      Guid selectedId,
      string IdFieldName)
    {
      if (grid != null && !selectedId.Equals(Guid.Empty))
      {
        for (int i = 0; i < grid.RowCount; i++) 
        {
          if (grid.Rows[i].Cells[IdFieldName].Value.ToString() == selectedId.ToString())
          {
            grid.Rows[i].Selected = true;
            for (int j = 0; j < grid.Rows[i].Cells.Count; j++)
            {
              if (grid.Rows[i].Cells[j].Visible)
              {
                grid.Rows[i].Cells[j].Selected = true;
                break;
              }
            }

            return;
          }
        }
      }
    }
 
    static IEnumerable<KeyValuePair<ushort, string>> GetOperations(bool addEmptyPair)
    {
      if (addEmptyPair)
      {
        yield return new KeyValuePair<ushort, string>(0, "");
      }
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeInComming, 
        Properties.Resources.Operation_Incomming);
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeOutComming,
        Properties.Resources.Operation_Outcomming );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeFilling,
        Properties.Resources.Operation_Filling );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeRejectingIn, 
        Properties.Resources.Operation_RejectingIn );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeRejectingOut, 
        Properties.Resources.Operation_RejectingOut );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModePaintingIn, 
        Properties.Resources.Operation_PaintingIn );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModePaintingOut, 
        Properties.Resources.Operation_PaintingOut );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeMaintenanceIn, 
        Properties.Resources.Operation_MaintenanceIn );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeMaintenanceOut, 
        Properties.Resources.Operation_MaintenanceOut );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeReplacementIn, 
        Properties.Resources.Operation_ReplacementIn );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModeReplacementOut, 
        Properties.Resources.Operation_ReplacementOut );
      yield return new KeyValuePair<ushort, string>((ushort)UserTerminalCommands.ScanModePressureTest, 
        Properties.Resources.Operation_PressureTest ); 
    }

    public static List<KeyValuePair<ushort, string>> OperationList(bool addEmptyPair)
    {
      List<KeyValuePair<ushort, string>> list = new List<KeyValuePair<ushort, string>>();
      list.AddRange(GetOperations(addEmptyPair));
      return list;
    }

    public static List<KeyValuePair<byte, string>> TypeList(bool addEmptyPair)
    {
      List<KeyValuePair<byte, string>> list = new List<KeyValuePair<byte, string>>();

      if (addEmptyPair)
      {
        list.Add(new KeyValuePair<byte, string>(0, ""));
      }   
      BottlesTypes types = new BottlesTypes(); 
      if (types.LoadAll())
      {
        types.Sort = BottlesTypes.ColumnNames.Code;
        do
        {
          list.Add(new KeyValuePair<byte, string>((byte)types.Code, types.s_Name ));       
        } while (types.MoveNext());
      }
      return list;
    }

    public static List<KeyValuePair<string, string>> SiteList(bool addEmptyPair)
    {
      List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();

      if (addEmptyPair)
      {
        list.Add(new KeyValuePair<string, string>("", ""));
      }
      Sites sites = new Sites();
      if (sites.LoadAll())
      {
        sites.Sort = Sites.ColumnNames.Code;
        do
        {
          list.Add(new KeyValuePair<string, string>(sites.s_Code,  sites.s_Name ));
        } while (sites.MoveNext());
      }
      return list;
    }

     public static List<KeyValuePair<string, string>> ManufacturerList(bool addEmptyPair)
    {
      List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();

      if (addEmptyPair)
      {
        list.Add(new KeyValuePair<string, string>("", ""));
      }
      Manufacturers manufacturers = new Manufacturers();
      if (manufacturers.LoadAll())
      {
        manufacturers.Sort = Manufacturers.ColumnNames.Code;
        do
        {
          list.Add(new KeyValuePair<string, string>(manufacturers.s_Code, manufacturers.s_Name ));
        } while (manufacturers.MoveNext());
      }
      return list;
    }


    internal static void BindKeyPairCombobox<T>(ComboBox comboBox, List<KeyValuePair<T, string>> list)
    {
      try
      {
        comboBox.ValueMember = "Key";
        comboBox.DisplayMember = "Value";
        comboBox.DataSource = list;
      }
      catch
      {
      }
    }
  }
}
