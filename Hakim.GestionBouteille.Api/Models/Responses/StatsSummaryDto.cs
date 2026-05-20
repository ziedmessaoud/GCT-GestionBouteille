using System.Collections.Generic;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class StatsSummaryDto
    {
        public int  TotalEvents       { get; set; }
        public int  TotalBottles      { get; set; }
        public int  EventsToday       { get; set; }
        public int  EventsThisMonth   { get; set; }
        public List<OperationCountDto> ByOperation { get; set; }
    }

    public class OperationCountDto
    {
        public string Operation { get; set; }
        public short  Command   { get; set; }
        public int    Count     { get; set; }
    }
}
