using System.Collections.Generic;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class StatsByOperationDto
    {
        public List<OperationTrendDto> Operations { get; set; }
    }

    /// <summary>Operation breakdown with current-month vs previous-month trend.</summary>
    public class OperationTrendDto
    {
        public short  Command       { get; set; }
        public string Operation     { get; set; }
        public int    CurrentCount  { get; set; }
        public int    PreviousCount { get; set; }
        /// <summary>% change vs previous month. Positive = growth, negative = decline.</summary>
        public double TrendPercent  { get; set; }
    }
}
