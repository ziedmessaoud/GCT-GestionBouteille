using System;
using System.Collections.Generic;
using System.Text;
using Hakim.Network;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Shared;
using System.Windows.Forms;

namespace Hakim.GestionBouteille.Server
{
  internal class Servers : BaseServers
  {
    #region fields

    readonly Statistics statistics = new Statistics();
    readonly BottlesEntities bottleEntities = new BottlesEntities();
    
    #endregion

    #region constructor

    internal Servers() : base(Configurations.ClientServerHost, Configurations.ClientServerPort) {
      LoadCurrentStatistics();
    }

    #endregion

    #region overrides

    protected override void OnTerminalServerDataReceived(ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        switch (e.Data.Command)
        {
          case (ushort) UserTerminalCommands.ScanModeInComming:
          case (ushort)UserTerminalCommands.ScanModeOutComming:
          
          case (ushort)UserTerminalCommands.ScanModeFilling:

          case (ushort)UserTerminalCommands.ScanModeRejectingIn:
          case (ushort)UserTerminalCommands.ScanModeRejectingOut:
          
          case (ushort)UserTerminalCommands.ScanModePaintingIn:
          case (ushort)UserTerminalCommands.ScanModePaintingOut:
          
          case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
          case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
          
          case (ushort)UserTerminalCommands.ScanModeReplacementIn:
          case (ushort)UserTerminalCommands.ScanModeReplacementOut:
          
          case (ushort)UserTerminalCommands.ScanModePressureTest:
            HandleScanModeData(e.Data);
            break;

          case (ushort)UserTerminalCommands.ReadChipData:
            CreateBottleEntity(e.Data);
            base.OnTerminalServerDataReceived(e);
            break;

          case (ushort)UserTerminalCommands.SaveChipData:
            {
              byte[] saveResultBytes = System.Text.Encoding.Default.GetBytes(e.Data.Content ?? "");
              Console.WriteLine("=== SaveChipData RESPONSE from terminal ===");
              Console.WriteLine("Content ({0} bytes): {1}",
                saveResultBytes.Length,
                string.Join(" ", Array.ConvertAll(saveResultBytes, b => b.ToString())));
              if (saveResultBytes.Length >= 4)
              {
                Console.WriteLine("  bytes[0] = {0}  (doit être 6 pour être traité)", saveResultBytes[0]);
                Console.WriteLine("  bytes[3] = {0}  (0 = succès, autre = PROGRAMMING FAILED)", saveResultBytes[3]);
              }
              Console.WriteLine("===========================================");
              base.OnTerminalServerDataReceived(e);
              break;
            }

          default:
            base.OnTerminalServerDataReceived(e);
            break;
        }
      }
    } 

    protected override void OnTerminalCommandReceived(ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        switch (e.Data.Command)
        {
          case (ushort)UserTerminalCommands.SaveChipData:
            {
              byte[] saveBytes = Common.ToBottleEnity(e.Data.Content).GetDataToSave();
              // DEBUG: affiche les bytes envoyés au terminal
              Console.WriteLine("=== SaveChipData → terminal ===");
              Console.WriteLine("Content ({0} bytes): {1}", saveBytes.Length,
                BitConverter.ToString(saveBytes).Replace("-", " "));
              if (saveBytes.Length >= 136)
              {
                Console.WriteLine("  [0..4]   Préfixe fixe : {0}", BitConverter.ToString(saveBytes, 0, 5));
                long uid = BitConverter.ToInt64(saveBytes, 5);
                Console.WriteLine("  [5..12]  UID          : {0}", uid);
                Console.WriteLine("  [13..15] Fixe         : {0}", BitConverter.ToString(saveBytes, 13, 3));
                Console.WriteLine("  [16..31] Owner        : [{0}]", System.Text.Encoding.Default.GetString(saveBytes, 16, 16).TrimEnd('\0'));
                Console.WriteLine("  [32..39] OwnerSite    : [{0}]", System.Text.Encoding.Default.GetString(saveBytes, 32, 8).TrimEnd('\0'));
                Console.WriteLine("  [40]     Type         : {0}", saveBytes[40]);
                int tareRaw = saveBytes[41] | (saveBytes[42] << 8) | (saveBytes[43] << 16);
                Console.WriteLine("  [41..43] Tare         : {0} ({1:F3} kg)", BitConverter.ToString(saveBytes, 41, 3), tareRaw / 1000.0);
                Console.WriteLine("  [44..51] Manufacturer : [{0}]", System.Text.Encoding.Default.GetString(saveBytes, 44, 8).TrimEnd('\0'));
                Console.WriteLine("  [52..55] MfgDate      : {0}/{1}/{2}", saveBytes[52], saveBytes[53], saveBytes[54] | (saveBytes[55] << 8));
                short minP = BitConverter.ToInt16(saveBytes, 56);
                short maxP = BitConverter.ToInt16(saveBytes, 58);
                Console.WriteLine("  [56..57] MinPressure  : {0} ({1:F3})", BitConverter.ToString(saveBytes, 56, 2), minP / 1000.0);
                Console.WriteLine("  [58..59] MaxPressure  : {0} ({1:F3})", BitConverter.ToString(saveBytes, 58, 2), maxP / 1000.0);
                Console.WriteLine("  [60..75] LastFiller   : [{0}]", System.Text.Encoding.Default.GetString(saveBytes, 60, 16).TrimEnd('\0'));
                Console.WriteLine("  [76..83] LastFillerSite: [{0}]", System.Text.Encoding.Default.GetString(saveBytes, 76, 8).TrimEnd('\0'));
                Console.WriteLine("  [84..87] PrevFillingDate   : {0}/{1}/{2}", saveBytes[84], saveBytes[85], saveBytes[86] | (saveBytes[87] << 8));
                Console.WriteLine("  [88..91] NextRejectingDate : {0}/{1}/{2}", saveBytes[88], saveBytes[89], saveBytes[90] | (saveBytes[91] << 8));
                Console.WriteLine("  [92..95] PrevRejectingDate : {0}/{1}/{2}", saveBytes[92], saveBytes[93], saveBytes[94] | (saveBytes[95] << 8));
                Console.WriteLine("  [96..99] NextPaintingDate  : {0}/{1}/{2}", saveBytes[96], saveBytes[97], saveBytes[98] | (saveBytes[99] << 8));
                Console.WriteLine("  [100..103] PrevPaintingDate: {0}/{1}/{2}", saveBytes[100], saveBytes[101], saveBytes[102] | (saveBytes[103] << 8));
                Console.WriteLine("  [104..107] NextMaintenanceDate: {0}/{1}/{2}", saveBytes[104], saveBytes[105], saveBytes[106] | (saveBytes[107] << 8));
                Console.WriteLine("  [108..111] PrevMaintenanceDate: {0}/{1}/{2}", saveBytes[108], saveBytes[109], saveBytes[110] | (saveBytes[111] << 8));
                Console.WriteLine("  [112..115] NextReplacementDate: {0}/{1}/{2}", saveBytes[112], saveBytes[113], saveBytes[114] | (saveBytes[115] << 8));
                Console.WriteLine("  [116..119] PrevReplacementDate:{0}/{1}/{2}", saveBytes[116], saveBytes[117], saveBytes[118] | (saveBytes[119] << 8));
                if (saveBytes.Length >= 136)
                  Console.WriteLine("  [120..135] ControlResult: [{0}]", System.Text.Encoding.Default.GetString(saveBytes, 120, 16).TrimEnd('\0'));
              }
              Console.WriteLine("================================");
              e.Data.UpdateContent(saveBytes);
              base.OnTerminalCommandReceived(e);
              break;
            }

          default:
            base.OnTerminalCommandReceived(e);
            break;
        }
      }
    }

    protected override void OnUserServerCommandReceived(ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        switch (e.Data.Command)
        {
          case (ushort)UserServerCommands.GetStatisticData:
            SendStatisticData(e.Data);
            break;

          case (ushort)UserServerCommands.GetStatistics:
            SendStatisticList(e.Data);
            break;

          default:
            base.OnTerminalServerDataReceived(e);
            break;
        }
      }
    }
    #endregion

    #region private methods

    BottleEntity CreateBottleEntity(ConnectionData data){
      BottleEntity bottleEntity = BottleEntity.Create(data.Content, data.Command);
      if (bottleEntity != null)                                                                           
      {
        data.UpdateContent(Common.GetBytes(bottleEntity));
      }
      return bottleEntity;
    }

    void HandleScanModeData(ConnectionData data)
    {
      if (data != null)
      {
        BottleEntity bottleEntity = CreateBottleEntity(data);
        if (bottleEntities != null)
        {
          bottleEntities.SaveBottleEntity(data.Command, bottleEntity);
        }
        UpdateStatistics(data.Command, bottleEntity);
        data.UpdateContent(Common.GetBytes(bottleEntity));
      }
    }

    private void UpdateStatistics(ushort command, BottleEntity bottleEntity)
    {
      if (bottleEntity != null && bottleEntity.Type > 0)
      {
        lock (statistics)
        {
          statistics.Update(command, bottleEntity.Type);
        }
      }
    }
   
    private void SendStatisticList(ConnectionData data)
    {
      if (data != null)
      {
        lock (statistics)
        {
          ClientServer.Send(data.Command, Common.GetBytes(statistics), new EndPointData(data.Source));
        }
      }
    }

    private void SendStatisticData(ConnectionData data)
    {
      if (data != null) {
        byte[] bytes = Entities.GetBytes(data.Content);
        if (bytes.Length > 0){
          lock(statistics){
            byte type = bytes[0];
            StatisticData sData = null;
            if (statistics.ContainsKey(type)){
              sData = statistics[type];
            }
            if (sData == null){
              sData = new StatisticData(type);
            }
              ClientServer.Send(data.Command, Common.GetBytes(sData), new EndPointData(data.Source));
            }
          }
        }
     
      }

    public void LoadCurrentStatistics()
    {
      try
      {
        BottlesEntities bottleEntities = new BottlesEntities();
        if (bottleEntities.LoadCurrentStatistics())
        {
          lock (statistics)
          {
            do
            {
              statistics.Update((ushort) bottleEntities.Command,
                (byte) bottleEntities.Type, 
                bottleEntities.GetValueAsInt("Count"));
            } while (bottleEntities.MoveNext());
          }
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
      }
    }
       
    #endregion
  }
}
