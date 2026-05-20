using System;
using System.Collections.Generic;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IReportService
    {
        PagedResult<ReportEntryDto> GetHistory(int page, int size,
                                               DateTime? from, DateTime? to,
                                               short? operation, string site);
        List<PeriodBucketDto> GetDailySummary(int days);
    }
}
