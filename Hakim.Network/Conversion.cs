using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace Hakim.Network
{
  public static class Conversion
  {

    #region TerminalList

    public static List<Terminal> ToTerminalList(string data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        byte[] bytes = Entities.GetBytes(data);
        ms.Write(bytes, 0, bytes.Length);
        ms.Seek(0, SeekOrigin.Begin);
        List<Terminal> list = (List<Terminal>)bf.Deserialize(ms);
        return list;
      }
      catch
      {
        return null;
      }
    }

    public static byte[] GetBytes(List<Terminal> list)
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

    #endregion

    #region DateTime

    public static DateTime ToDateTime(string data)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        byte[] bytes = Entities.GetBytes(data);
        ms.Write(bytes, 0, bytes.Length);
        ms.Seek(0, SeekOrigin.Begin);
        DateTime date = (DateTime)bf.Deserialize(ms);
        return date;
      }
      catch
      {
        return DateTime.MinValue;
      }
    }

    public static byte[] GetBytes(DateTime date)
    {
      try
      {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, date);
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
