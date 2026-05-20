using System;
using System.Collections.Generic;
using System.Text;
using Hakim.Network;
namespace Hakim.GestionBouteille.Shared
{
  [Serializable]
  public class BottleEntity
  {
    #region constants
 
    const int EntityTypeLen = 1;  
    const int OwnerLen = 16;
    const int OwnerSiteLen = 8;
    const int FillerLen = 16;
    const int FillerSiteLen = 8;
    const int ManufacturerLen = 8;
    const int ControlresultLen = 16;

    const int EntityTypeAt = 0;
        
    static class FullDataAtValues
    {
      internal const int UIdAt = EntityTypeAt + EntityTypeLen;
      internal const int OwnerAt = UIdAt + 8;
      internal const int OwnerSiteAt = OwnerAt + OwnerLen;
      internal const int TypeAt = OwnerSiteAt + OwnerSiteLen;
      internal const int TareAt = TypeAt + 1;
      internal const int ManufacturerAt = TareAt + 3;
      internal const int ManufacturingDateAt = ManufacturerAt + ManufacturerLen;
      internal const int MinPressureAt = ManufacturingDateAt + 4;
      internal const int MaxPressureAt = MinPressureAt + 2;
      internal const int LastFillerAt = MaxPressureAt + 2;
      internal const int LastFillerSiteAt = LastFillerAt + FillerLen;
      internal const int PreviousFillingDateAt = LastFillerSiteAt + FillerSiteLen;
      internal const int NextRejectingDateAt = PreviousFillingDateAt + 4;
      internal const int PreviousRejectingDateAt = NextRejectingDateAt + 4;
      internal const int NextPaintingDateAt = PreviousRejectingDateAt + 4;
      internal const int PreviousPaintingDateAt = NextPaintingDateAt + 4;
      internal const int NextMaintenanceDateAt = PreviousPaintingDateAt + 4;
      internal const int PreviousMaintenanceDateAt = NextMaintenanceDateAt + 4;
      internal const int NextReplacementDateAt = PreviousMaintenanceDateAt + 4;
      internal const int PreviousReplacementDateAt = NextReplacementDateAt + 4;
      internal const int ControlResultAt = PreviousReplacementDateAt + 4;
      internal const int CurrentWeightAt = ControlResultAt + ControlresultLen;

    }

    static class LightDataAtValues
    {
      internal const int UIdAt = EntityTypeAt + EntityTypeLen;
      internal const int OwnerAt = UIdAt + 8;
      internal const int OwnerSiteAt = OwnerAt + OwnerLen;
      internal const int TypeAt = OwnerSiteAt + OwnerSiteLen;
      internal const int TareAt = TypeAt + 1;   
      internal const int NextOperationDateAt = TareAt + 3;
      internal const int ControlResultAt = NextOperationDateAt + 4; 
    }

    #endregion

    #region Fields
    byte entityType; 
    long uId; //1
    string owner; //1
    string ownerSite; //1
    byte type; //1
    double tare;
    string manufacturer;
    DateTime manufacturingDate;
    double minPressure;
    double maxPressure;
    string lastFiller;
    string lastFillerSite;
    DateTime previousFillingDate;
    DateTime nextRejectingDate; //1
    DateTime previousRejectingDate;
    DateTime nextPaintingDate; //1
    DateTime previousPaintingDate;
    DateTime nextMaintenanceDate; //1
    DateTime previousMaintenanceDate;
    DateTime nextReplacementDate; //1
    DateTime previousReplacementDate;
    string controlResult;
    double currentWeight;


    //#region new fields

    //class newEntity{
    //long uId; 
    //string owner; 
    //string ownerSite; 
    //byte type;
    //double tare;
    //DateTime nextOperationDate;
    //string controlResult;
    //}
    //#endregion


    #endregion

    #region Constructor

    public BottleEntity() : this(0){}

    public BottleEntity(long uid)
    {
      entityType = (byte) BottleEntityType.Full;
      uId = uid;
      owner = "";
      ownerSite = "";
      type = 0;
      tare = 0D;
      manufacturer = "";
      manufacturingDate = DateTime.MinValue;
      minPressure = 0D;
      maxPressure = 0D;
      lastFiller = "";
      lastFillerSite = "";
      previousFillingDate = DateTime.MinValue;
      nextRejectingDate = DateTime.MinValue;
      previousRejectingDate = DateTime.MinValue;
      nextPaintingDate = DateTime.MinValue;
      previousPaintingDate = DateTime.MinValue;
      previousPaintingDate = DateTime.MinValue;
      nextMaintenanceDate = DateTime.MinValue;
      previousMaintenanceDate = DateTime.MinValue;
      nextReplacementDate = DateTime.MinValue;
      previousReplacementDate = DateTime.MinValue;
      controlResult = "";
      currentWeight = 0D;
    }

    #endregion

    #region properties

    public BottleEntityType EntityType
    {
      get
      {
        return (BottleEntityType) entityType;
      }

      private set
      {
        entityType = (byte)value;
      }
    }

    public long UId
    {
      get
      {
        return uId;
      }

      private set
      {
        uId = value;
      }
    }

    public string Owner
    {
      get
      {
        return owner;
      }

      set
      {
        owner = value;
      }
    }

    public string OwnerSite
    {
      get
      {
        return ownerSite;
      }

      set
      {
        ownerSite = value;
      }
    }

    public byte Type
    {
      get
      {
        return type;
      }

      set
      {
        type = value;
      }
    }
     
    public double Tare
    {
      get
      {
        return tare;
      }

      set
      {
        tare = value;
      }
    }

    public string Manufacturer
    {
      get
      {
        return manufacturer;
      }

      set
      {
        manufacturer = value;
      }
    }

    public DateTime ManufacturingDate
    {
      get
      {
        return manufacturingDate;
      }

      set
      {
        manufacturingDate = value;
      }
    }

    public double MinPressure
    {
      get
      {
        return minPressure; 
      }

      set
      {
        minPressure  = value;
      }
    }

    public double MaxPressure
    {
      get
      {
        return maxPressure;
      }

      set
      {
        maxPressure = value;
      }
    }

    public string LastFiller
    {
      get
      {
        return lastFiller;
      }

      set
      {
        lastFiller = value;
      }
    }

    public string LastFillerSite
    {
      get
      {
        return lastFillerSite;
      }

      set
      {
       lastFillerSite = value;
      }
    }

    public DateTime PreviousFillingDate
    {
      get
      {
        return previousFillingDate;
      }

      set
      {
        previousFillingDate = value;
      }
    }

     public DateTime NextRejectingDate
    {
      get
      {
        return nextRejectingDate;
      }

      set
      {
        nextRejectingDate = value;
      }
    }

     public DateTime PreviousRejectingDate
    {
      get
      {
        return previousRejectingDate;
      }

      set
      {
        previousRejectingDate = value;
      }
    }
    public DateTime NextPaintingDate
    {
      get
      {
        return nextPaintingDate;
      }

      set
      {
        nextPaintingDate = value;
      }
    }

     public DateTime PreviousPaintingDate
    {
      get
      {
        return previousPaintingDate;
      }

      set
      {
        previousPaintingDate = value;
      }
    }

    public DateTime NextMaintenanceDate
    {
      get
      {
        return nextMaintenanceDate;
      }

      set
      {
        nextMaintenanceDate = value;
      }
    }

     public DateTime PreviousMaintenanceDate
    {
      get
      {
        return previousMaintenanceDate;
      }

      set
      {
        previousMaintenanceDate = value;
      }
    }
    
    public DateTime NextReplacementDate
    {
      get
      {
        return nextReplacementDate;
      }

      set
      {
        nextReplacementDate = value;
      }
    }

     public DateTime PreviousReplacementDate
    {
      get
      {
        return previousReplacementDate;
      }

      set
      {
        previousReplacementDate = value;
      }
    }

    public string ControlResult
    {
      get
      {
        return controlResult;
      }

      set
      {
        controlResult = value;
      }
    }

     public double CurrentWeight
    {
      get
      {
        return currentWeight;
      }

      set
      {
        currentWeight = value;
      }
    }

    public string UIdAsString
    {
      get
      {
        StringBuilder sb = new StringBuilder();
        foreach (byte b in BitConverter.GetBytes(UId))
        {
          sb.Append(string.Format("{0:X2} ", b));
        }
        return sb.ToString();
      }
    }

    public string ControlResultConverted
    {
      get
      {
        if (controlResult.Trim() != "")
        {
          StringBuilder sb = new StringBuilder();
          foreach (byte b in Entities.GetBytes(ControlResult))
          {
            sb.Append(string.Format("{0:X2} ", b));
          }
          return sb.ToString();
        }
        else
        {
          return "";
        }
      }
    }
    #endregion

    #region static methods

    public static BottleEntity Create(string data, ushort command)
    {
      if (data != null)
      {
        try
        {
          byte[] bytes = Encoding.Default.GetBytes(data);

          BottleEntityType entityType = EntityTypeLen > 0
            ? (BottleEntityType)bytes[EntityTypeAt]
            : BottleEntityType.Full;


          switch (entityType)
          {
            case BottleEntityType.Light:
              return CreateLightEntity(data, command);

            default:
              return CreateFullEntity(data);
          }
        }
        catch
        {
          return null;
        }
      }

      return null;
    }

    public static BottleEntity CreateFullEntity(string data)
    {
      BottleEntity bottleEntity = null;
      if (data != null)
      {
        try
        {
          string convertedData = ConvertFullData(data);
          byte[] bytes = Encoding.Default.GetBytes(convertedData);
          bottleEntity = new BottleEntity();

          bottleEntity.entityType = (byte) BottleEntityType.Full;

          bottleEntity.uId = BitConverter.ToInt64(bytes, FullDataAtValues.UIdAt);
          bottleEntity.owner = convertedData.Substring(FullDataAtValues.OwnerAt, OwnerLen).Trim();
          bottleEntity.ownerSite = convertedData.Substring(FullDataAtValues.OwnerSiteAt, OwnerSiteLen).Trim();
          bottleEntity.type = bytes[FullDataAtValues.TypeAt];

          int t = bytes[FullDataAtValues.TareAt + 2];
          t = t * (256 * 256) + BitConverter.ToUInt16(bytes, FullDataAtValues.TareAt);
          bottleEntity.tare = t / 1000.0;

          bottleEntity.manufacturer = convertedData.Substring(FullDataAtValues.ManufacturerAt, ManufacturerLen).Trim();
          Entities.ToDate(bytes, FullDataAtValues.ManufacturingDateAt, out bottleEntity.manufacturingDate);

          bottleEntity.minPressure = BitConverter.ToInt16(bytes, FullDataAtValues.MinPressureAt) / 1000D;
          bottleEntity.maxPressure = BitConverter.ToInt16(bytes, FullDataAtValues.MaxPressureAt) / 1000D;

          bottleEntity.lastFiller = convertedData.Substring(FullDataAtValues.LastFillerAt, FillerLen).Trim();
          bottleEntity.lastFillerSite = convertedData.Substring(FullDataAtValues.LastFillerSiteAt, FillerSiteLen).Trim();

          Entities.ToDate(bytes, FullDataAtValues.PreviousFillingDateAt, out bottleEntity.previousFillingDate);

          Entities.ToDate(bytes, FullDataAtValues.NextRejectingDateAt, out bottleEntity.nextRejectingDate);
          Entities.ToDate(bytes, FullDataAtValues.PreviousRejectingDateAt, out bottleEntity.previousRejectingDate);

          Entities.ToDate(bytes, FullDataAtValues.NextPaintingDateAt, out bottleEntity.nextPaintingDate);
          Entities.ToDate(bytes, FullDataAtValues.PreviousPaintingDateAt, out bottleEntity.previousPaintingDate);

          Entities.ToDate(bytes, FullDataAtValues.NextMaintenanceDateAt, out bottleEntity.nextMaintenanceDate);
          Entities.ToDate(bytes, FullDataAtValues.PreviousMaintenanceDateAt, out bottleEntity.previousMaintenanceDate);

          Entities.ToDate(bytes, FullDataAtValues.NextReplacementDateAt, out bottleEntity.nextReplacementDate);
          Entities.ToDate(bytes, FullDataAtValues.PreviousReplacementDateAt, out bottleEntity.previousReplacementDate);

          bottleEntity.controlResult = convertedData.Substring(FullDataAtValues.ControlResultAt, ControlresultLen).Trim();
        
          bottleEntity.CurrentWeight = BitConverter.ToInt32(bytes, FullDataAtValues.CurrentWeightAt) / 1000.0;       
         
          NormStrings(bottleEntity);
        }
        catch (Exception ex)
        {
          System.Diagnostics.Debug.WriteLine("[CreateFullEntity] ERREUR: " + ex.GetType().Name + " — " + ex.Message);
          System.Diagnostics.Debug.WriteLine("[CreateFullEntity] StackTrace: " + ex.StackTrace);
          return null;
        }
      }
      return bottleEntity;
    }

    private static BottleEntity CreateLightEntity(string data, ushort command)
    {
      BottleEntity bottleEntity = null;
      if (data != null)
      {
        try
        {
          string convertedData = ConvertLightData(data);
          byte[] bytes = Encoding.Default.GetBytes(convertedData);
          bottleEntity = new BottleEntity();

          bottleEntity.entityType = (byte)BottleEntityType.Light;

          bottleEntity.uId = BitConverter.ToInt64(bytes, LightDataAtValues.UIdAt);
          bottleEntity.owner = convertedData.Substring(LightDataAtValues.OwnerAt, OwnerLen).Trim();
          bottleEntity.ownerSite = convertedData.Substring(LightDataAtValues.OwnerSiteAt, OwnerSiteLen).Trim();
          bottleEntity.type = bytes[LightDataAtValues.TypeAt];

          int t = bytes[LightDataAtValues.TareAt + 2];
          t = t * (256 * 256) + BitConverter.ToUInt16(bytes, LightDataAtValues.TareAt);
          bottleEntity.tare = t / 1000.0;

          DateTime nextOperationDate;
          Entities.ToDate(bytes, LightDataAtValues.NextOperationDateAt, out nextOperationDate);
          
          bottleEntity.controlResult = convertedData.Substring(LightDataAtValues.ControlResultAt, ControlresultLen).Trim();

          switch (command)
          {
            case (ushort)UserTerminalCommands.ScanModeInComming:
            case (ushort)UserTerminalCommands.ScanModeOutComming:
            case (ushort)UserTerminalCommands.ScanModeFilling:
            case (ushort)UserTerminalCommands.ScanModePressureTest:
              break;

            case (ushort)UserTerminalCommands.ScanModeRejectingIn:
            case (ushort)UserTerminalCommands.ScanModeRejectingOut:
              bottleEntity.NextRejectingDate = nextOperationDate;
              break;


            case (ushort)UserTerminalCommands.ScanModePaintingIn:
            case (ushort)UserTerminalCommands.ScanModePaintingOut:
              bottleEntity.NextPaintingDate = nextOperationDate;
              break;

            case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
            case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
              bottleEntity.NextMaintenanceDate = nextOperationDate;
              break;

            case (ushort)UserTerminalCommands.ScanModeReplacementIn:
            case (ushort)UserTerminalCommands.ScanModeReplacementOut:
              bottleEntity.NextReplacementDate = nextOperationDate;
              break;
          }

          NormStrings(bottleEntity);
        }
        catch
        {
          return null;
        }
      }
      return bottleEntity;
    }

    static void NormStrings(BottleEntity bottleEntity){
      if (bottleEntity != null)
      {
        bottleEntity.Owner = NormString(bottleEntity.Owner);
        bottleEntity.OwnerSite = NormString(bottleEntity.OwnerSite);
        bottleEntity.Manufacturer = NormString(bottleEntity.Manufacturer);
      }
    }

    static string NormString (string s)
    {
      if (!string.IsNullOrEmpty(s))
      {
        return s.Replace('\0', ' ').Trim();
      }
      else
      {
        return s;
      }
    }

    static string ConvertFullData(string data)
    {
      StringBuilder sb = new StringBuilder();
      int n;

      sb.Append(data.Substring(0, 9));
      n = 15;
      for (int i = 0; i < 28; i++)
      {
        sb.Append(data.Substring(n, 4));
        n += 5;
      }
      sb.Append(data.Substring(n));
      return sb.ToString();
    }

    static string ConvertLightData(string data)
    {
      return data;
    }

    void AppendData(byte[] source, byte[] destination, ref int destinationIndex){
      Array.Copy(source, 0, destination, destinationIndex, source.Length);
      destinationIndex += source.Length;
    }

    void AppendData(string data, int length, byte[] destination, ref int destinationIndex)
    {
      AppendData(Encoding.Default.GetBytes(data.PadRight(length).Substring(0, length)), 
        destination, ref destinationIndex);
    }
    void AppendData(DateTime date, byte[] destination, ref int destinationIndex)
    { 
      AppendData(Entities.GetDateBytes(date), destination, ref destinationIndex);
    }


    void CheckDefault(ref string s, string defaultValue)
    {
      if (string.IsNullOrEmpty(s) || s.Trim() == "")
      {
        s = defaultValue;
      }
    }

    private void CheckDefault(ref DateTime previousDate, ref DateTime nextDate, int years)
    {

      if (previousDate == DateTime.MinValue)
      {
        previousDate = DateTime.Today;
      }

      if (nextDate == DateTime.MinValue)
      {
        nextDate = previousDate.AddYears(years);
      }
    }

    #endregion

    #region public methods

    public byte[] GetDataToSave()
    {
      byte[] bytes = new byte[2048];
      int n = 0;
      AppendData(new byte[] {0x8A, 0xFF, 0xB0, 0x24, 0x01 }, bytes, ref n);
      AppendData(BitConverter.GetBytes(uId), bytes, ref n);
      AppendData(new byte[] { 0x00, 0x1E, 0x04 }, bytes, ref n);
      AppendData(Owner, 16, bytes, ref n);
      AppendData(OwnerSite, 8, bytes, ref n);

      byte[] wBytes = BitConverter.GetBytes((Int32)(Tare * 1000));
      AppendData(new byte[] { Type, wBytes[0], wBytes[1], wBytes[2] }, bytes, ref n);

      AppendData(Manufacturer, 8, bytes, ref n);
      AppendData(ManufacturingDate, bytes, ref n);

      Int16 pressure = (short) (MinPressure * 1000);
      AppendData(BitConverter.GetBytes(pressure), bytes, ref n);
      pressure = (short) (MaxPressure * 1000);
      AppendData(BitConverter.GetBytes(pressure), bytes, ref n);

      AppendData(LastFiller, 16, bytes, ref n);
      AppendData(LastFillerSite, 8, bytes, ref n);

      AppendData(PreviousFillingDate, bytes, ref n);

      AppendData(NextRejectingDate, bytes, ref n);
      AppendData(PreviousRejectingDate, bytes, ref n);

      AppendData(NextPaintingDate, bytes, ref n);
      AppendData(PreviousPaintingDate, bytes, ref n);

      AppendData(NextMaintenanceDate, bytes, ref n);
      AppendData(PreviousMaintenanceDate, bytes, ref n);

      AppendData(NextReplacementDate, bytes, ref n);
      AppendData(PreviousReplacementDate, bytes, ref n);

      AppendData(ControlResult, 16, bytes, ref n);
      Array.Resize<byte>(ref bytes, n);

      return bytes;
    }

     public void CheckDefaultValues(OptionData optionData)
    {
      CheckDefault(ref manufacturer, optionData.DefaultManufacturer);
      CheckDefault(ref owner, optionData.FillerName);
      CheckDefault(ref ownerSite, optionData.DefaultSite);

      //ManufacturingDate � ne pas verifier (voir ProgramChip.cs)

        CheckDefault(ref previousRejectingDate, ref nextRejectingDate,
          optionData.RejectingPeriod);
        CheckDefault(ref previousPaintingDate, ref nextPaintingDate,
          optionData.PaintingPeriod);
        CheckDefault(ref previousMaintenanceDate, ref nextMaintenanceDate,
          optionData.MaintenancePeriod);
        CheckDefault(ref previousReplacementDate, ref nextReplacementDate,
          optionData.ReplacementPeriod);
    }
   
    #endregion

  }
}
