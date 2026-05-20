using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.Http.Cors;
using Hakim.GestionBouteille.Api.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Hakim.GestionBouteille.Api.App_Start
{
  public static class WebApiConfig
  {
    public static void Register(HttpConfiguration config)
    {
      // ── CORS ──────────────────────────────────────────────────────
      var cors = new EnableCorsAttribute("*", "*", "*");
      config.EnableCors(cors);

      // ── JWT GLOBAL FILTER ─────────────────────────────────────────
      config.Filters.Add(new JwtAuthorizationFilter());

      // ── ROUTING ───────────────────────────────────────────────────
      config.MapHttpAttributeRoutes();

      config.Routes.MapHttpRoute(
          name: "DefaultApi",
          routeTemplate: "api/{controller}/{id}",
          defaults: new { id = RouteParameter.Optional }
      );

      // ── JSON ONLY ─────────────────────────────────────────────────
      config.Formatters.Clear();

      var jsonFormatter = new JsonMediaTypeFormatter();
      jsonFormatter.SerializerSettings = new JsonSerializerSettings
      {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        NullValueHandling = NullValueHandling.Ignore,
        DateFormatString = "yyyy-MM-ddTHH:mm:ss",
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore // 🔥 IMPORTANT pour Swagger
      };

      config.Formatters.Add(jsonFormatter);
    }
  }
}
