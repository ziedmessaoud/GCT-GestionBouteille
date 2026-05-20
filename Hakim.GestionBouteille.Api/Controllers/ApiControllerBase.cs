using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Controllers
{
    public abstract class ApiControllerBase : ApiController
    {
        // ── Current user helpers ───────────────────────────────────────────

        // JWT token stores userId as int in the "uid" claim.
        protected int CurrentUserId
        {
            get
            {
                var claim = CurrentPrincipal?.FindFirst("uid")?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        // JWT "sub" claim is mapped to ClaimTypes.NameIdentifier by JwtSecurityTokenHandler.
        protected string CurrentUsername =>
            CurrentPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        protected string CurrentRole =>
            CurrentPrincipal?.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        protected string[] CurrentPermissions
        {
            get
            {
                var raw = CurrentPrincipal?.FindFirst("permissions")?.Value;
                return string.IsNullOrEmpty(raw)
                    ? Array.Empty<string>()
                    : raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }
        }

        protected bool HasPermission(string permission) =>
            CurrentPermissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

        private ClaimsPrincipal CurrentPrincipal =>
            RequestContext.Principal as ClaimsPrincipal;

        // ── Response factories ─────────────────────────────────────────────

        protected IHttpActionResult Ok<T>(T data, string message = null)
        {
            return ResponseMessage(Request.CreateResponse(
                HttpStatusCode.OK,
                ApiResponse<T>.Ok(data, message)));
        }

        protected IHttpActionResult Created<T>(T data, string message = null)
        {
            return ResponseMessage(Request.CreateResponse(
                HttpStatusCode.Created,
                ApiResponse<T>.Ok(data, message)));
        }

        protected IHttpActionResult Fail(HttpStatusCode code, string message)
        {
            return ResponseMessage(Request.CreateResponse(
                code,
                ApiResponse<object>.Fail(message)));
        }

        protected new IHttpActionResult BadRequest(string message) =>
            Fail(HttpStatusCode.BadRequest, message);

        protected IHttpActionResult NotFound(string message) =>
            Fail(HttpStatusCode.NotFound, message);

        protected IHttpActionResult Forbidden(string message) =>
            Fail(HttpStatusCode.Forbidden, message);

        protected IHttpActionResult InternalError(string message) =>
            Fail(HttpStatusCode.InternalServerError, message);
    }
}
