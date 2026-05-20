using System.Web.Http;
using Swashbuckle.Application;

namespace Hakim.GestionBouteille.Api.App_Start
{
    public static class SwaggerConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.EnableSwagger(c =>
            {
                c.SingleApiVersion("v1", "Hakim GestionBouteille API");
                c.DescribeAllEnumsAsStrings();

                // Allow testing JWT-protected endpoints directly from Swagger UI
                c.ApiKey("Authorization")
                 .Description("JWT Bearer token — format: Bearer {token}")
                 .Name("Authorization")
                 .In("header");

            }).EnableSwaggerUi(ui =>
            {
                ui.EnableApiKeySupport("Authorization", "header");
                ui.DocumentTitle("GestionBouteille API");
            });
        }
    }
}
