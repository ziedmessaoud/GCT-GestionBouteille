using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Requests;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/statistics")]
    public class StatisticsController : ApiControllerBase
    {
        private readonly IStatisticsService _svc = new StatisticsService();

        // GET api/statistics/summary
        [HttpGet]
        [Route("summary")]
        public IHttpActionResult GetSummary()
        {
            try
            {
                var summary = _svc.GetSummary();
                return Ok(summary);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/statistics/by-period?from=&to=&groupBy=day
        [HttpGet]
        [Route("by-period")]
        public IHttpActionResult GetByPeriod([FromUri] PeriodRequest request)
        {
            try
            {
                var result = _svc.GetByPeriod(request ?? new PeriodRequest());
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/statistics/by-operation
        [HttpGet]
        [Route("by-operation")]
        public IHttpActionResult GetByOperation()
        {
            try
            {
                var result = _svc.GetByOperation();
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }
    }
}
