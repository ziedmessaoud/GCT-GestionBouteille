using System;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class ReportEntryDto
    {
        public long    Id            { get; set; }
        public long    Uid           { get; set; }
        public short   Command       { get; set; }
        public string  Operation     { get; set; }
        public string  Site          { get; set; }
        public string  Manufacturer  { get; set; }
        public double  Weight        { get; set; }
        public short   ControlResult { get; set; }
        public DateTime? EventDate   { get; set; }
        public string  TypeName      { get; set; }
    }
}
