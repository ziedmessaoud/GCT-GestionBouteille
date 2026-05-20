using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace Hakim.GestionBouteille.Shared
{[Serializable]
  public class Statistics : Dictionary<Byte, StatisticData>
  {

    #region constructors

    public Statistics() : base() { }


    public Statistics(SerializationInfo info, StreamingContext context) : base(info, context){}


    #endregion

    #region IEnumerables

    public IEnumerable<StatisticData> GetData(byte type)
    {
      foreach (StatisticData sData in Values)
      {
        {
          if (type == 0 || type == sData.Type)
          {
            yield return sData;
          }
        }
      }
    }
  
    public IEnumerable<StatisticData> GetData(byte type, ushort command)
    {
      foreach (StatisticData sData in GetData(type))
      {
        if (sData.GetValue(command) > 0)
        {
          yield return sData;
        }
      }
    }

    #endregion

    #region public methods

    public void Update(ushort command, byte bottleType)
    {
      Update(command, bottleType, 1);
    }
  
    public void Update(ushort command, byte bottleType, long value)
    {
      if (bottleType > 0)
      {
        StatisticData statisticData;
        if (ContainsKey(bottleType))
        {
          statisticData = this[bottleType];
        }
        else
        {
          statisticData = new StatisticData(bottleType);
          Add(bottleType, statisticData);
        }

        switch (command)
        {
          case (ushort)UserTerminalCommands.ScanModeInComming:
            statisticData.InComming += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeOutComming:
            statisticData.OutComming += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeFilling:
            statisticData.Filling++;
            break;

          case (ushort)UserTerminalCommands.ScanModeRejectingIn:
            statisticData.RejectingIn += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeRejectingOut:
            statisticData.RejectingOut += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeReplacementIn:
            statisticData.ReplacementIn += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeReplacementOut:
            statisticData.ReplacementOut += value;
            break;

          case (ushort)UserTerminalCommands.ScanModePaintingIn:
            statisticData.PaintingIn += value;
            break;

          case (ushort)UserTerminalCommands.ScanModePaintingOut:
            statisticData.PaintingOut += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
            statisticData.MaintenanceIn += value;
            break;

          case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
            statisticData.MaintenanceOut += value;
            break;

          case (ushort)UserTerminalCommands.ScanModePressureTest:
            //To DO check Controlresult 
            //if (ControlResult is ok) statisticData.PressureOK++ else statisticData.PressureFailure++;
            break;
        }
      }
    }
   
    #endregion
  }
}
