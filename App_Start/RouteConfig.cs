using System.Web.Mvc;
using System.Web.Routing;

namespace JBS_Properties
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Default route - maps to PublicProperties/Index by default
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "PublicProperties", action = "Index", id = UrlParameter.Optional }
            );

            // Area registrations will be handled separately
        }
    }
}