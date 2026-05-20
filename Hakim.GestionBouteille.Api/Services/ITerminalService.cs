using System.Collections.Generic;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface ITerminalService
    {
        List<TerminalDto> GetAll();
    }
}
