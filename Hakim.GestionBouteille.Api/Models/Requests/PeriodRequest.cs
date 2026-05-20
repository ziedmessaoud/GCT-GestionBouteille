using System;

namespace Hakim.GestionBouteille.Api.Models.Requests
{
    public class PeriodRequest
    {
        public DateTime? From   { get; set; }
        public DateTime? To     { get; set; }
        /// <summary>Grouping granularity: "day" | "week" | "month". Defaults to "day".</summary>
        public string    GroupBy { get; set; } = "day";
    }
}
