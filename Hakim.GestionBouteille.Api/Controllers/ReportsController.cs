using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/reports")]
    public class ReportsController : ApiControllerBase
    {
        private readonly IReportService _svc = new ReportService();

        // GET api/reports/history?page=0&size=20&from=&to=&operation=&site=
        [HttpGet]
        [Route("history")]
        public IHttpActionResult GetHistory(int page = 0, int size = 20,
                                            DateTime? from = null, DateTime? to = null,
                                            short? operation = null, string site = null)
        {
            try
            {
                var result = _svc.GetHistory(page, size, from, to, operation, site);
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/reports/daily?days=30
        [HttpGet]
        [Route("daily")]
        public IHttpActionResult GetDaily(int days = 30)
        {
            try
            {
                var buckets = _svc.GetDailySummary(days);
                return Ok(buckets);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }
    }
}
