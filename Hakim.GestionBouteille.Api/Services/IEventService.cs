using System;
using System.Collections.Generic;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IEventService
    {
        PagedResult<EventDto>      GetPaged(int page, int size, short? operation,
                                            string site, DateTime? from, DateTime? to);
        List<EventDto>             GetToday(short? operation, string site);
        List<EventDto>             GetRecent(int count);
        List<OperationCountDto>    GetByType(DateTime? from, DateTime? to);
    }
}
