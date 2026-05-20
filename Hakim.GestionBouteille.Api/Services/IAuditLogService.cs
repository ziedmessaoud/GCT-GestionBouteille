using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IAuditLogService
    {
        PagedResult<AuditLogDto> GetPaged(int page, int size, string module, string actionType);
        PagedResult<AuditLogDto> GetByUser(int userId, int page, int size);
    }
}
