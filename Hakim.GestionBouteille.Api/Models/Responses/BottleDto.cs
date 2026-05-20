using System;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class BottleDto
    {
        public Guid     Id                   { get; set; }
        public long     Uid                  { get; set; }
        public int      Type                 { get; set; }
        public string   TypeName             { get; set; }
        public double   Weight               { get; set; }
        public double   MinPressure          { get; set; }
        public double   MaxPressure          { get; set; }
        public string   Manufacturer         { get; set; }
        public DateTime? ManufacturingDate   { get; set; }
        public string   LastFiller           { get; set; }
        public string   LastFillerSite       { get; set; }
        public DateTime? LastFillingDate     { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public DateTime? NextRejectingDate   { get; set; }
    }
}
