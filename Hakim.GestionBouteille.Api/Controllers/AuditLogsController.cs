using System;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/auditlogs")]
    public class AuditLogsController : ApiControllerBase
    {
        private readonly IAuditLogService _svc = new AuditLogService();

        // GET api/auditlogs?page=0&size=20&module=&actionType=
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetPaged(int page = 0, int size = 20,
                                          string module = null, string actionType = null)
        {
            try
            {
                var result = _svc.GetPaged(page, size, module, actionType);
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/auditlogs/user/{id}?page=0&size=20
        [HttpGet]
        [Route("user/{id:int}")]
        public IHttpActionResult GetByUser(int id, int page = 0, int size = 20)
        {
            try
            {
                var result = _svc.GetByUser(id, page, size);
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }
    }
}
