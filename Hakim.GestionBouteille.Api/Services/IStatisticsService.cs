using Hakim.GestionBouteille.Api.Models.Requests;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IStatisticsService
    {
        StatsSummaryDto     GetSummary();
        StatsByPeriodDto    GetByPeriod(PeriodRequest request);
        StatsByOperationDto GetByOperation();
    }
}
