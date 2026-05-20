using System;
using System.Collections.Generic;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class StatsByPeriodDto
    {
        public DateTime From    { get; set; }
        public DateTime To      { get; set; }
        public string   GroupBy { get; set; }
        public int      Total   { get; set; }
        public List<PeriodBucketDto> Buckets { get; set; }
    }

    public class PeriodBucketDto
    {
        /// <summary>"2026-04-01" (day) | "2026-W14" (week) | "2026-04" (month)</summary>
        public string Label { get; set; }
        public int    Count { get; set; }
    }
}
