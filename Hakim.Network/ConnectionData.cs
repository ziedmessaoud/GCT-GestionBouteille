using System;
using System.Collections.Generic;
using System.Text;
using System.Net;

namespace Hakim.Network
{
  public class ConnectionData
  {
    
    #region constants

    internal static byte[] BeginBytes = new byte[] { 250, 39, 234, 78 };
    internal static byte[] StopBytes = new byte[] { 3 };

    internal static string DataBegin = "\xfa\x27\xea\x4e";
    internal static string DataEnd = "\x03";

    #endregion

    #region Fields
    UInt16 command;
    IPEndPoint source;
    EndPointData target;
    string content;
    UInt16 crc;
    #endregion

    #region constructor

    public ConnectionData() : this(0, new IPEndPoint(IPAddress.None, 0)) { }

    public ConnectionData(UInt16 command, IPEndPoint ipEndPoint) : this(command, ipEndPoint, "") { }
    
    public ConnectionData(UInt16 command, IPEndPoint ipEndPoint, string content){
      Command = command;
      Source = ipEndPoint;
      this.content = content;
    }

    public ConnectionData(UInt16 command, Terminal terminal) : this(command, terminal.EndPointData.EndPoint) {}

  #endregion

    #region public properties


    public UInt16 Command
    {
      get
      {
        return command;
      }
      internal set
      {
        command = value;
      }
    }
    public IPEndPoint Source
    {
      get
      {
        return source;
      }

      internal set
      {
        source = value;
      }
    }

    public EndPointData Target
    {
      get
      {
        return target;
      }

      internal set
      {
        target = value;
      }
    }

    public string Content{
      get {
        return content;}

      private set {
        content = value;
      }
    }

    public UInt16 CRC
    {
      get
      {
        return crc;
      }

      private set
      {
        crc = value;
      }
    }

    internal byte[] ContentAsBytes
    {
      get
      {
        return Encoding.Default.GetBytes(content);
      }
    }

    public void CalcCRC(){

      UInt16 somme = 0;
      foreach (byte b in ContentAsBytes)
      {
        somme += b;
      }
      CRC = somme;
    }

    public bool CRCIsValid
    {
      get { 
        //To Do: Calculate CRC based of Field Content and compare with field CRC
        return true;
      }
    }
     #endregion

    #region private static properties / functions

    static int CommandAt {
      get {
        return DataBegin.Length;
      }
    }

    static int SourceIPAt
    {
      get
      {
        return CommandAt + 2;
      }
    }

    static int SourcePortAt
    {
      get
      {
        return SourceIPAt + 4;
      }
    }

    static int ContentLengthAt
    {
      get
      {
        return SourcePortAt + 2;
      }
    }

    static int ContentAt
    {
      get
      {
        return ContentLengthAt + 2;
      }
    }

    static int CRCAt(int contentLength)
    {
      return ContentAt + contentLength;
    }

    static int TargetIPAt(int contentLength)
    {
      return CRCAt(contentLength) + 2;
    }

    static int TargetPortAt(int contentLength)
    {
      return TargetIPAt(contentLength) + 4;
    }

    static int DataEndAt(int contentLength, bool targetEnabled){
      return targetEnabled ? TargetPortAt(contentLength) + 2 : TargetIPAt(contentLength);
    }

    static int NextDataAt(int contenLength, bool targetEnabled){
      return DataEndAt(contenLength, targetEnabled) + DataEnd.Length;
    }

    #endregion

    #region static methods

    internal static ConnectionData Create(ref string data, bool targetEnabled)
    {
      ConnectionData connectionData = null;
      int beginIndex = data.IndexOf(DataBegin);
      if (beginIndex < 0) { data = ""; return null; }   // no marker at all — discard garbage
      if (beginIndex > 0) { data = data.Substring(beginIndex); } // skip junk before marker
      if (data.IndexOf(DataBegin) == 0)
      {
        if (data.Length >= ContentAt)
        {
          byte[] bytes = Encoding.Default.GetBytes(data);
          int contentLength = BitConverter.ToUInt16(bytes, ContentLengthAt);
          int packetLength = NextDataAt(contentLength, targetEnabled);
          if (data.Length >= packetLength)
          {
            UInt16 command = BitConverter.ToUInt16(bytes, CommandAt);
            byte[] ipBytes = new byte[4];
            Array.Copy(bytes, SourceIPAt, ipBytes, 0, 4);
            connectionData = new ConnectionData(command, new IPEndPoint(new IPAddress(ipBytes),
              BitConverter.ToUInt16(bytes, SourcePortAt)));
            connectionData.Content = data.Substring(ContentAt, contentLength);
            connectionData.CRC = BitConverter.ToUInt16(bytes, CRCAt(contentLength));

            if (targetEnabled)
            {
              Array.Copy(bytes, TargetIPAt(contentLength), ipBytes, 0, 4);
              connectionData.Target = new EndPointData(new IPEndPoint(new IPAddress(ipBytes),
                BitConverter.ToUInt16(bytes, TargetPortAt(contentLength))));
              if (EndPointData.IsEmpty(connectionData.Target))
              {
               connectionData.Target = null;
              }
            }
            data = data.Substring(packetLength);
          }
        }
      }
      return connectionData;
    }
    #endregion

    public void UpdateContent(byte[] bytes)
    {
      Content = Entities.ToString(bytes);
    }
  }
}
