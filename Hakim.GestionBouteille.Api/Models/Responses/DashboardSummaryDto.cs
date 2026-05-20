using System;
using System.Collections.Generic;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class DashboardSummaryDto
    {
        public int      TotalBottles    { get; set; }
        public int      EventsToday     { get; set; }
        public int      EventsThisMonth { get; set; }
        public int      TotalTerminals  { get; set; }
        public DateTime? LastEventAt   { get; set; }

        public List<OperationCountDto> TodayByOperation { get; set; }
        public List<EventDto>          RecentEvents     { get; set; }
    }
}
