using System;
using System.Collections.Generic;
using System.Text;
using MyGeneration.dOOdads;
using Hakim.GestionBouteille.Shared;

namespace Hakim.GestionBouteille.Data
{
  internal static class App
  {
    internal static void InitBusinessEntity(BusinessEntity be){
      be.ConnectionString = Configurations.ConnectionString;
      be.StringFormat = "dd/MM/yyyy";
    }

    internal static object GetSqlDate(DateTime date)
    {
      DateTime sqldate = new DateTime(1753, 1, 1);
      return date <= sqldate ? sqldate : date;
    }
  }
}
