using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Hakim.GestionBouteille.Api.Security;

namespace Hakim.GestionBouteille.Api.Filters
{
  public class JwtAuthorizationFilter : AuthorizationFilterAttribute
  {
    public string Permission { get; set; }

    public override void OnAuthorization(HttpActionContext context)
    {
      var request = context.Request;
      var path = request.RequestUri.AbsolutePath.ToLowerInvariant();

      // 🔥 1. IGNORE SWAGGER COMPLET
      if (path.Contains("/swagger") || path.Contains("/api/docs"))
        return;

      // 🔥 2. IGNORE ANONYMOUS
      if (context.ActionDescriptor.GetCustomAttributes<AllowAnonymousApiAttribute>().Any() ||
          context.ActionDescriptor.ControllerDescriptor.GetCustomAttributes<AllowAnonymousApiAttribute>().Any())
        return;

      try
      {
        // 🔥 3. EXTRAIRE TOKEN
        var token = ExtractToken(request);
        if (string.IsNullOrEmpty(token))
        {
          Reject(context, "Missing or malformed Authorization header.");
          return;
        }

        // 🔥 4. VALIDATE TOKEN
        var principal = ApiJwtService.ValidateToken(token);
        if (principal == null)
        {
          Reject(context, "Token is invalid or expired.");
          return;
        }

        // 🔥 5. SET PRINCIPAL (IMPORTANT)
        context.RequestContext.Principal = principal;
        Thread.CurrentPrincipal = principal;

        if (HttpContext.Current != null)
          HttpContext.Current.User = principal;

        // 🔥 6. CHECK PERMISSION (OPTIONNEL)
        if (!string.IsNullOrEmpty(Permission))
        {
          var userPerms = ApiJwtService.GetPermissions(principal) ?? Enumerable.Empty<string>();

          if (!userPerms.Contains(Permission, StringComparer.OrdinalIgnoreCase))
          {
            context.Response = request.CreateErrorResponse(
                HttpStatusCode.Forbidden,
                $"Permission '{Permission}' required.");
            return;
          }
        }
      }
      catch (Exception ex)
      {
        // 🔥 7. IMPORTANT → éviter crash Swagger (500)
        context.Response = request.CreateErrorResponse(
            HttpStatusCode.InternalServerError,
            $"JWT Error: {ex.Message}");
      }
    }

    private static string ExtractToken(HttpRequestMessage request)
    {
      var authHeader = request.Headers.Authorization;
      if (authHeader == null) return null;

      // Standard: "Authorization: Bearer <token>"
      if (string.Equals(authHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase))
        return authHeader.Parameter;

      // Fallback: user sent raw JWT without "Bearer " prefix.
      // .NET parser puts the whole value in Scheme when there is no space.
      // Every JWT starts with "eyJ" (base64url of {"alg":...}).
      if (!string.IsNullOrEmpty(authHeader.Scheme)
          && authHeader.Scheme.StartsWith("eyJ", StringComparison.Ordinal))
        return authHeader.Scheme;

      return null;
    }

    private static void Reject(HttpActionContext context, string message)
    {
      context.Response = context.Request.CreateErrorResponse(
          HttpStatusCode.Unauthorized, message);
    }
  }

  [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
  public sealed class AllowAnonymousApiAttribute : Attribute { }
}
