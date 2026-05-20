using System.Collections.Generic;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IBottleService
    {
        PagedResult<BottleDto> GetPaged(int page, int size, string filter, short? type, string manufacturer);
        BottleDto              GetByUid(long uid);
        List<EventDto>         GetHistory(long uid, short? operation);
    }
}
