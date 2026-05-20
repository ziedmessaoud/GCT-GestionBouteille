using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;


namespace Hakim.Network
{
  public static class Entities
  {
    #region string

    public static byte[] GetBytes(string data)
    {
      return Encoding.Default.GetBytes(data);
    }

     internal static string ToString(byte[] bytes)
    {
      return Encoding.Default.GetString(bytes);
    }

    #endregion

    #region DateTime

    public static bool ToDateTime(string data, out DateTime date)
    {
      return ToDateTime(GetBytes(data), out date);
    }

    public static bool ToDateTime(byte[] bytes, out DateTime date)
    {
      try
      {
        if (bytes.Length >= 7)
        {
          // Terminal format: [Counter, Hour, Minute, HwID1, HwID2, YearLo, YearHi]
          // bytes[0] is an internal counter (not a time field) — skip it
          // bytes[3] and bytes[4] are hardware identifiers, not Day/Month
          int year  = BitConverter.ToUInt16(bytes, 5);
          int hour  = bytes[1];
          int min   = bytes[2];

          // Validate the fields we can trust
          if (year < 1 || year > 9999 || hour > 23 || min > 59)
          {
            date = DateTime.MinValue;
            return false;
          }

          // Day and Month are not sent by this terminal — use current date as fallback
          date = new DateTime(year, DateTime.Today.Month, DateTime.Today.Day, hour, min, 0);
          return true;
        }
        else
        {
          date = DateTime.MinValue;
          return false;
        }
      }
      catch
      {
        date = DateTime.MinValue;
        return false;
      }
    }

    public static bool ToDate(string data, out DateTime date)
    {
      return ToDate(GetBytes(data), 0, out date);
      
    }
    
    public static bool ToDate(byte[] bytes, int startIndex, out DateTime date)
    {
      try
      {
        if (bytes.Length >= startIndex + 4)
        {
          date = new DateTime(BitConverter.ToUInt16(bytes, startIndex+2), bytes[startIndex+1], bytes[startIndex+0]);
          return true;
        }
        else
        {
          date = DateTime.MinValue;
          return false;
        }
      }
      catch
      {
        date = DateTime.MinValue;
        return false;
      }
    }

     public static bool ToTime(string data, out DateTime date)
    {
      return ToTime(GetBytes(data), 0, out date);
    }
    
    public static bool ToTime(byte[] bytes, int startIndex, out DateTime date)
    {
      try
      {
        if (bytes.Length >= startIndex + 3)
        {
          date = new DateTime(bytes[startIndex], bytes[startIndex+1], bytes[startIndex+2]);
          return true;
        }
        else
        {
          date = DateTime.MinValue;
          return false;
        }
      }
      catch
      {
        date = DateTime.MinValue;
        return false;
      }
    }

    public static byte[] GetBytes(DateTime date, DateTime time)
    {
      byte[] yBytes = BitConverter.GetBytes((short)date.Year);
      return new byte[] {(byte) time.Hour, (byte) time.Minute, (byte) time.Second, 
              (byte) date.Day, (byte) date.Month, yBytes[0], yBytes[1]};
    }

    public static byte[] GetBytes(DateTime dateTime)
    {
      return GetBytes(dateTime, dateTime);
    }

     public static byte[] GetDateBytes(DateTime date)
    {
      byte[] yBytes = BitConverter.GetBytes((short)date.Year);
      return new byte[] {(byte) date.Day, (byte) date.Month, yBytes[0], yBytes[1]};
    }

     public static byte[] GetTimeBytes(DateTime time)
    {
      return new byte[] {(byte) time.Hour, (byte) time.Minute, (byte) time.Second};
    }

     public static byte[] GetDateTimeBytes(DateTime dateTime)
    {
      return GetBytes(dateTime);
    }

    #endregion

  }
}
