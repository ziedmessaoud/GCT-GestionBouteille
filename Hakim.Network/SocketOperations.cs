using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using System.Diagnostics;
using System.Net;

namespace Hakim.Network
{
  public static class SocketOperations
  {
    #region Const

    const int MaxPaketSize = 1024;
    const int MaxBytesToRead = 5 * 1024;

    #endregion

    #region internal methods
    public static string SocketRead(NetworkStream networkStream)

    {
      int bytesRead = 0;
      int totalBytesRead = 0;
      StringBuilder buffer = new StringBuilder();
      try
      {
        if (!networkStream.DataAvailable)
        {
          System.Threading.Thread.Sleep(200);
        }
        if (!networkStream.DataAvailable)
        {
          return buffer.ToString();
        }
        int retries = 3;
        while (retries > 0 && totalBytesRead < MaxBytesToRead)
        {
          if (networkStream.DataAvailable)
          {
            byte[] bytes = new byte[MaxPaketSize];
            bytesRead = networkStream.Read(bytes, 0, MaxPaketSize);
            buffer.Append(Encoding.Default.GetString(bytes, 0, bytesRead));
            totalBytesRead += bytesRead;
            retries = 3;
            System.Threading.Thread.Sleep(50);
          }
          else
          {
            retries--;
            System.Threading.Thread.Sleep(30);
          }
        }
      }
      catch (Exception ex)
      {
        //To DO sen an exception to caller
        Debug.Print("Read error ({0})", ex.Message);
        // throw (new ServerException(Properties.Resources.NetworkStreamReadError, ex));
        
      }

      return buffer.ToString();
    }


    /// Send data to the client/server connection
    /// <param name="ns">NetWork Stream
    /// <param name="values">byte[] of the message to send
    /// <returns>true if success
    internal static void Send(NetworkStream networkStream, byte[] values)
    {

      if (networkStream.CanWrite)
      {
        try
        {
          Console.WriteLine("[SEND → terminal] {0} bytes: {1}",
            values.Length,
            string.Join(" ", Array.ConvertAll(values, b => b.ToString())));
          networkStream.Write(values, 0, values.Length);
        }
        catch (Exception ex)
        {
          //To DO sen an exception to caller
          Debug.Print("Write error ({0})", ex.Message);
          // throw (new ServerException(Properties.Resources.NetworkStreamWriteError, ex));
        }
      }
      else
      {
        //To DO sen an exception to caller
        Debug.Print("Write error");
        // throw (new ServerException(Properties.Resources.NetworkStreamWriteError));
      }
    }

    internal static void Send(NetworkStream networkStream, IPEndPoint endPoint)
    {
      if (endPoint != null)
      {
        SocketOperations.Send(networkStream, endPoint.Address.GetAddressBytes());
        SocketOperations.Send(networkStream, BitConverter.GetBytes((UInt16)endPoint.Port));
      }
      else
      {
        SocketOperations.Send(networkStream, BitConverter.GetBytes((Int32)0));
        SocketOperations.Send(networkStream, BitConverter.GetBytes((UInt16)0));
      }
    }


    //public static void Send(NetworkStream networkStream, string text)
    //{
    //  Send(networkStream, Encoding.Default.GetBytes(text));
    //}

    #endregion
  }
}
