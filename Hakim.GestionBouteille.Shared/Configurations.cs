using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace Hakim.GestionBouteille.Shared
{
  public static class Configurations
  {
    #region public Properties
    public static string ConnectionString
    {
      get
      {
        return @"Data Source=DESKTOP-DCAUGUE;Initial Catalog=GestionBouteille;Integrated Security=True";
      }
    }

    public static string ClientServerHost
    {
      get
      {
        return GetConfigurationString("ClientServerHost", Properties.Resources.ClientServerHost_Undefined);
      }
    }

    public static int ClientServerPort
    {
      get
      {
        string s = GetConfigurationString("ClientServerPort", Properties.Resources.CilentServerPort_Undefined);
        try
        {
          return int.Parse(s);
        }
        catch (FormatException)
        {
          throw new ArgumentException(Properties.Resources.CilentServerPort_Invalid);
        }
        catch (OverflowException)
        {
          throw new ArgumentException(Properties.Resources.CilentServerPort_Invalid);
        }
      }
    }
    #endregion

    #region private function
    static string GetConfigurationString(string key, string message)
    {
      try
      {
        string s = ConfigurationManager.AppSettings[key];
        if (String.IsNullOrEmpty(s))
        {
          throw new ArgumentException(message);
        }
        return s;
      }
      catch (ConfigurationErrorsException)
      {
        throw new ArgumentException(message);
      }
    }
  
    #endregion
 
  }
}
