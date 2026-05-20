using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Hakim.Network;

namespace Hakim.GestionBouteille.Shared
{
  public static class Common
  {
    #region Statistics

    public static Statistics ToStatistics(string data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        byte[] bytes = Entities.GetBytes(data);
        ms.Write(bytes, 0, bytes.Length);
        ms.Seek(0, SeekOrigin.Begin);
        Statistics statistics = (Statistics)bf.Deserialize(ms);
        return statistics;
      }
      catch
      {
        return null;
      }
    }

    public static StatisticData ToStatisticData(string data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        byte[] bytes = Entities.GetBytes(data);
        ms.Write(bytes, 0, bytes.Length);
        ms.Seek(0, SeekOrigin.Begin);
        StatisticData sData = (StatisticData)bf.Deserialize(ms);
        return sData;
      }
      catch
      {
        return null;
      }
    }
 
    public static byte[] GetBytes(Statistics list)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, list);
        return ms.ToArray();
      }
      catch
      {
        return null;
      }
    }

    public static byte[] GetBytes(StatisticData data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, data);
        return ms.ToArray();
      }
      catch
      {
        return null;
      }
    }
    #endregion

    #region BottleEntity

    public static BottleEntity ToBottleEnity(string data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        byte[] bytes = Entities.GetBytes(data);
        ms.Write(bytes, 0, bytes.Length);
        ms.Seek(0, SeekOrigin.Begin);
        BottleEntity bottleEntity = (BottleEntity)bf.Deserialize(ms);
        return bottleEntity;
      }
      catch
      {
        return null;
      }
    }

    public static byte[] GetBytes(BottleEntity data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, data);
        return ms.ToArray();
      }
      catch
      {
        return null;
      }
    }
    #endregion
  }
}
