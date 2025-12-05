using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework.Localization
{
    public static class LocalizedRouteExtensions
    {
        //Override for localized route
        public static IEndpointConventionBuilder MapLocalizedRoute(this IEndpointRouteBuilder routes, string name, string url)
        {
            return MapLocalizedRoute(routes, name, url, null /* defaults */, (object)null /* constraints */);
        }
        public static IEndpointConventionBuilder MapLocalizedRoute(this IEndpointRouteBuilder routes, string name, string url, object defaults)
        {
            return MapLocalizedRoute(routes, name, url, defaults, (object)null /* constraints */);
        }
        public static IEndpointConventionBuilder MapLocalizedRoute(this IEndpointRouteBuilder routes, string name, string url, object defaults, object constraints)
        {
            return MapLocalizedRoute(routes, name, url, defaults, constraints, null /* namespaces */);
        }
        public static IEndpointConventionBuilder MapLocalizedRoute(this IEndpointRouteBuilder routes, string name, string url, string[] namespaces)
        {
            return MapLocalizedRoute(routes, name, url, null /* defaults */, null /* constraints */, namespaces);
        }
        public static IEndpointConventionBuilder MapLocalizedRoute(this IEndpointRouteBuilder routes, string name, string url, object defaults, string[] namespaces)
        {
            return MapLocalizedRoute(routes, name, url, defaults, null /* constraints */, namespaces);
        }
        public static IEndpointConventionBuilder MapLocalizedRoute(this IEndpointRouteBuilder routes, string name, string url, object defaults, object constraints, string[] namespaces)
        {
            if (routes == null)
            {
                throw new ArgumentNullException("routes");
            }
            if (url == null)
            {
                throw new ArgumentNullException("url");
            }

            var routeValueDictionary = new RouteValueDictionary(defaults);
            var constraintDictionary = new RouteValueDictionary(constraints);
            var dataTokens = new RouteValueDictionary();

            if ((namespaces != null) && (namespaces.Length > 0))
            {
                dataTokens["Namespaces"] = namespaces;
            }

            return routes.MapControllerRoute(name, url, routeValueDictionary, constraintDictionary, dataTokens);
        }

        private static List<LocalizedRoute> _localizedRoutes = new List<LocalizedRoute>();

        public static void ClearSeoFriendlyUrlsCachedValueForRoutes(this IEndpointRouteBuilder routes)
        {
            if (routes == null)
            {
                throw new ArgumentNullException("routes");
            }
            foreach (var route in _localizedRoutes)
            {
                route.ClearSeoFriendlyUrlsCachedValue();
            }
        }
    }
}
