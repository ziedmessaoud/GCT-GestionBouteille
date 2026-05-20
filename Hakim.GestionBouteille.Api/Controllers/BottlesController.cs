using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/bottles")]
    public class BottlesController : ApiControllerBase
    {
        private readonly IBottleService _svc = new BottleService();

        // GET api/bottles?page=0&size=20&filter=&type=&manufacturer=
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetPaged(int page = 0, int size = 20,
                                          string filter = null, short? type = null,
                                          string manufacturer = null)
        {
            try
            {
                var result = _svc.GetPaged(page, size, filter, type, manufacturer);
                return Ok(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[BOTTLES] " + ex);
                return InternalError(ex.Message);
            }
        }

        // GET api/bottles/{uid}
        [HttpGet]
        [Route("{uid:long}")]
        public IHttpActionResult GetByUid(long uid)
        {
            try
            {
                var bottle = _svc.GetByUid(uid);
                if (bottle == null)
                    return NotFound(ApiMessages.BottleNotFound);
                return Ok(bottle);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[BOTTLES] " + ex);
                return InternalError(ex.Message);
            }
        }

        // GET api/bottles/{uid}/history?operation=
        [HttpGet]
        [Route("{uid:long}/history")]
        public IHttpActionResult GetHistory(long uid, short? operation = null)
        {
            try
            {
                var history = _svc.GetHistory(uid, operation);
                return Ok(history);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[BOTTLES] " + ex);
                return InternalError(ex.Message);
            }
        }
    }
}
