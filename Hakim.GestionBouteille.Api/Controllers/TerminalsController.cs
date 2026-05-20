using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/terminals")]
    public class TerminalsController : ApiControllerBase
    {
        private readonly ITerminalService _svc = new TerminalService();

        // GET api/terminals/status
        [HttpGet]
        [Route("status")]
        public IHttpActionResult GetStatus()
        {
            try
            {
                var terminals = _svc.GetAll();
                return Ok(terminals);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }
    }
}
