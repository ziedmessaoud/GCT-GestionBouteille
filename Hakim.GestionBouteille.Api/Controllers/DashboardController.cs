using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/dashboard")]
    public class DashboardController : ApiControllerBase
    {
        private readonly IDashboardService _svc = new DashboardService();

        // GET api/dashboard/summary
        [HttpGet]
        [Route("summary")]
        public IHttpActionResult GetSummary()
        {
            try
            {
                var summary = _svc.GetSummary();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[DASHBOARD] " + ex);
                return InternalError(ex.Message);   // temporary: expose real error for diagnosis
            }
        }
    }
}
