using Nop.Web.Framework.Mvc.Routes;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Routing;


namespace Nop.Plugin.Payments.PayPalDirect
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(RouteCollection routes)
        {
            routes.MapRoute("Plugin.Payments.PayPalDirect.Webhook",
                 "Plugins/PaymentPayPalDirect/Webhook",
                 new { controller = "PaymentPayPalDirect", action = "WebhookEventsHandler" },
                 new[] { "Nop.Plugin.Payments.PayPalDirect.Controllers" }
            );
        }

        public int Priority
        {
            get { return 0; }
        }
    }
}
