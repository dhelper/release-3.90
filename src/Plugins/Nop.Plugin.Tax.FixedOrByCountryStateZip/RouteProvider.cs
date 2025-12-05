using Nop.Web.Framework.Mvc.Routes;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Routing;


namespace Nop.Plugin.Tax.FixedOrByCountryStateZip
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(RouteCollection routes)
        {
            routes.MapRoute("Plugin.Tax.FixedOrByCountryStateZip.AddRateByCountryStateZip",
                 "Plugins/FixedOrByCountryStateZip/AddRateByCountryStateZip",
                 new { controller = "FixedOrByCountryStateZip", action = "AddRateByCountryStateZip" },
                 new[] { "Nop.Plugin.Tax.FixedOrByCountryStateZip.Controllers" }
            );
        }

        public int Priority
        {
            get
            {
                return 0;
            }
        }
    }
}