using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Web.Http;

namespace WebAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Configuración y servicios de Web API
            //config.Filters.Add(new System.Web.Http.Validation.Providers
            //    .DataAnnotationsModelValidatorProvider() is var _ ? null : null);

            // ----------------------------------------------------------------
            // 2. Configurar JSON como formato predeterminado
            // ----------------------------------------------------------------
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.ContractResolver =
                new CamelCasePropertyNamesContractResolver();   // camelCase en respuestas
            json.SerializerSettings.NullValueHandling =
                NullValueHandling.Ignore;                        // omite nulls
            json.SerializerSettings.Formatting = Formatting.Indented; // JSON legible

            // Quitar el formateador XML (API pura JSON)
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            // Rutas de Web API
            config.MapHttpAttributeRoutes();
            ///api/  {id}
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
