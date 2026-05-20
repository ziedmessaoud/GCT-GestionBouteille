using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IDashboardService
    {
        DashboardSummaryDto GetSummary();
    }
}
