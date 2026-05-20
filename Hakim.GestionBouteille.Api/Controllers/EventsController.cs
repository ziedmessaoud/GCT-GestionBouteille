using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/events")]
    public class EventsController : ApiControllerBase
    {
        private readonly IEventService _svc = new EventService();

        // GET api/events?page=0&size=20&operation=&site=&from=&to=
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetPaged(int page = 0, int size = 20,
                                          short? operation = null, string site = null,
                                          DateTime? from = null, DateTime? to = null)
        {
            try
            {
                var result = _svc.GetPaged(page, size, operation, site, from, to);
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/events/today?operation=&site=
        [HttpGet]
        [Route("today")]
        public IHttpActionResult GetToday(short? operation = null, string site = null)
        {
            try
            {
                var items = _svc.GetToday(operation, site);
                return Ok(items);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/events/recent?count=10
        [HttpGet]
        [Route("recent")]
        public IHttpActionResult GetRecent(int count = 10)
        {
            try
            {
                var items = _svc.GetRecent(count);
                return Ok(items);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/events/by-type?from=&to=
        [HttpGet]
        [Route("by-type")]
        public IHttpActionResult GetByType(DateTime? from = null, DateTime? to = null)
        {
            try
            {
                var items = _svc.GetByType(from, to);
                return Ok(items);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }
    }
}
