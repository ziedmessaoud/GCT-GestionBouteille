using System;
using System.Net;
using System.Web;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Filters;
using Hakim.GestionBouteille.Api.Models.Requests;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _auth = new AuthApiService();

        // POST api/auth/login
        [HttpPost]
        [Route("login")]
        [AllowAnonymousApi]
        public IHttpActionResult Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Username) ||
                string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(ApiMessages.AuthCredentialsRequired);

            try
            {
                string ip = GetClientIp();
                var result = _auth.Login(req.Username.Trim(), req.Password,
                                         req.DeviceInfo, ip);
                return Ok(result, ApiMessages.AuthLoginSuccess);
            }
            catch (InvalidOperationException)
            {
                return Fail(HttpStatusCode.Unauthorized, ApiMessages.AuthAccountLocked);
            }
            catch (UnauthorizedAccessException)
            {
                return Fail(HttpStatusCode.Unauthorized, ApiMessages.AuthInvalidCredentials);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // POST api/auth/refresh
        [HttpPost]
        [Route("refresh")]
        [AllowAnonymousApi]
        public IHttpActionResult Refresh([FromBody] RefreshRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.RefreshToken))
                return BadRequest(ApiMessages.AuthTokenInvalid);

            try
            {
                string ip     = GetClientIp();
                var    result = _auth.Refresh(req.RefreshToken, req.DeviceInfo, ip);
                return Ok(result, ApiMessages.AuthTokenRefreshed);
            }
            catch (InvalidOperationException)
            {
                // Reuse detected — all sessions revoked
                return Fail(HttpStatusCode.Unauthorized, ApiMessages.AuthTokenReuse);
            }
            catch (UnauthorizedAccessException)
            {
                return Fail(HttpStatusCode.Unauthorized, ApiMessages.AuthTokenExpired);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // POST api/auth/logout
        [HttpPost]
        [Route("logout")]
        [AllowAnonymousApi]
        public IHttpActionResult Logout([FromBody] LogoutRequest req)
        {
            // Silently succeed even if token is missing/invalid — logout must be idempotent
            try
            {
                if (req != null && !string.IsNullOrWhiteSpace(req.RefreshToken))
                    _auth.Logout(req.RefreshToken);
            }
            catch { }

            return Ok((object)null, ApiMessages.AuthLogoutSuccess);
        }

        // GET api/auth/me
        [HttpGet]
        [Route("me")]
        public IHttpActionResult Me()
        {
            return Ok(new
            {
                id          = CurrentUserId,
                username    = CurrentUsername,
                role        = CurrentRole,
                permissions = CurrentPermissions,
            });
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        string GetClientIp()
        {
            try
            {
                var ctx = HttpContext.Current;
                if (ctx == null) return null;
                string forwarded = ctx.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (!string.IsNullOrWhiteSpace(forwarded))
                    return forwarded.Split(',')[0].Trim();
                return ctx.Request.ServerVariables["REMOTE_ADDR"];
            }
            catch { return null; }
        }
    }
}
