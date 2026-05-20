using System;
using System.Net;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Models.Responses;
using Hakim.GestionBouteille.Api.Services;

namespace Hakim.GestionBouteille.Api.Controllers
{
    [RoutePrefix("api/users")]
    public class UsersController : ApiControllerBase
    {
        private readonly IUserService _svc = new UserService();

        // GET api/users?page=0&size=20&filter=&roleId=
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetPaged(int page = 0, int size = 20,
                                          string filter = null, int? roleId = null)
        {
            try
            {
                var result = _svc.GetPaged(page, size, filter, roleId);
                return Ok(result);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/users/{id}
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var user = _svc.GetById(id);
                if (user == null)
                    return NotFound(ApiMessages.UserNotFound);
                return Ok(user);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // GET api/users/me
        [HttpGet]
        [Route("me")]
        public IHttpActionResult GetMe()
        {
            try
            {
                var user = _svc.GetById(CurrentUserId);
                if (user == null)
                    return NotFound(ApiMessages.UserNotFound);
                return Ok(user);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }

        // POST api/users/me/change-password
        [HttpPost]
        [Route("me/change-password")]
        public IHttpActionResult ChangePassword([FromBody] ChangePasswordRequest req)
        {
            if (req == null ||
                string.IsNullOrWhiteSpace(req.CurrentPassword) ||
                string.IsNullOrWhiteSpace(req.NewPassword))
                return BadRequest(ApiMessages.UserPasswordRequired);

            if (req.NewPassword.Length < 6)
                return BadRequest(ApiMessages.UserPasswordTooShort);

            try
            {
                bool ok = _svc.ChangePassword(CurrentUserId, req.CurrentPassword, req.NewPassword);
                if (!ok)
                    return Fail(HttpStatusCode.Unauthorized, ApiMessages.UserPasswordIncorrect);
                return Ok<object>(null, ApiMessages.UserPasswordChanged);
            }
            catch (Exception)
            {
                return InternalError(ApiMessages.ErrorInternal);
            }
        }
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; }
        public string NewPassword     { get; set; }
    }
}
