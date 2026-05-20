using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Hosting;
using System.Web.Http;
using Hakim.GestionBouteille.Api.Filters;

namespace Hakim.GestionBouteille.Api.Controllers
{
  [AllowAnonymousApi]
  [RoutePrefix("api/docs")]
  public class DocsController : ApiController
  {
    // GET api/docs/ui  →  serves swagger.html through Web API (avoids IIS static file handler)
    [HttpGet]
    [Route("ui")]
    public HttpResponseMessage Ui()
    {
      var htmlPath = HostingEnvironment.MapPath("~/swagger.html");
      if (!File.Exists(htmlPath))
        return Request.CreateErrorResponse(HttpStatusCode.NotFound, "swagger.html not found.");

      var html = File.ReadAllText(htmlPath, Encoding.UTF8);
      return new HttpResponseMessage(HttpStatusCode.OK)
      {
        Content = new StringContent(html, Encoding.UTF8, "text/html")
      };
    }

    // GET api/docs/spec.json
    [HttpGet]
    [Route("spec.json")]
    public HttpResponseMessage Spec()
    {
      try
      {
        // 🔥 1. Essaye chemin IIS
        var specPath = HostingEnvironment.MapPath("~/api-spec.json");

        // 🔥 2. Fallback (IMPORTANT pour IIS Express)
        if (string.IsNullOrEmpty(specPath) || !File.Exists(specPath))
        {
          specPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "api-spec.json");
        }

        // ❌ Toujours introuvable
        if (!File.Exists(specPath))
        {
          return Request.CreateErrorResponse(
              HttpStatusCode.NotFound,
              "api-spec.json NOT FOUND. Checked paths:\n" +
              HostingEnvironment.MapPath("~/api-spec.json") + "\n" +
              Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "api-spec.json")
          );
        }

        var template = File.ReadAllText(specPath, Encoding.UTF8);

        if (Request == null || Request.RequestUri == null)
        {
          return new HttpResponseMessage(HttpStatusCode.InternalServerError)
          {
            Content = new StringContent("Request is null", Encoding.UTF8)
          };
        }

        var uri = Request.RequestUri;
        var hostValue = uri.Host + (uri.IsDefaultPort ? "" : ":" + uri.Port);

        // 🔥 IMPORTANT: ton JSON doit contenir "__HOST__"
        var json = template.Replace("__HOST__", hostValue);

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
          Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
      }
      catch (Exception ex)
      {
        return new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
          Content = new StringContent(
                "ERROR:\n" + ex.Message + "\n\nSTACK:\n" + ex.StackTrace,
                Encoding.UTF8,
                "text/plain")
        };
      }
    }
  }
}
