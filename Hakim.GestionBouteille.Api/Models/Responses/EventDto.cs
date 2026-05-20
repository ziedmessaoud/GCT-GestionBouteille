using System;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class EventDto
    {
        public Guid      Id            { get; set; }
        public long      Uid           { get; set; }
        public string    Operation     { get; set; }   // human-readable name
        public int       Command       { get; set; }   // raw UserTerminalCommands value
        public string    Site          { get; set; }
        public string    Manufacturer  { get; set; }
        public double    Weight        { get; set; }
        public string    ControlResult { get; set; }
        public DateTime? CurrentDate   { get; set; }
        public DateTime? PreviousDate  { get; set; }
        public DateTime? NextDate      { get; set; }
    }
}
