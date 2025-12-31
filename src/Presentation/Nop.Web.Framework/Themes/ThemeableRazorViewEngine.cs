using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;


namespace Nop.Web.Framework.Themes
{
    public class ThemeableRazorViewEngine : IViewLocationExpander
    {
        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            string theme = context.Values.ContainsKey("theme") ? context.Values["theme"] : string.Empty;

            var areaName = context.AreaName;
            var isArea = !string.IsNullOrEmpty(areaName);

            if (isArea)
            {
                var areaLocations = new[]
                {
                    //themes
                    $"~/Areas/{areaName}/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                    $"~/Areas/{areaName}/Themes/{theme}/Views/Shared/{{0}}.cshtml",

                    //default
                    $"~/Areas/{areaName}/Views/{{1}}/{{0}}.cshtml",
                    $"~/Areas/{areaName}/Views/Shared/{{0}}.cshtml",
                };
                return areaLocations.Concat(viewLocations);
            }
            else
            {
                var locations = new[]
                {
                    //themes
                    $"~/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                    $"~/Themes/{theme}/Views/Shared/{{0}}.cshtml",

                    //default
                    "~/Views/{1}/{0}.cshtml",
                    "~/Views/Shared/{0}.cshtml",

                    //Admin
                    "~/Administration/Views/{1}/{0}.cshtml",
                    "~/Administration/Views/Shared/{0}.cshtml",
                };
                return locations.Concat(viewLocations);
            }
        }

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            // Populate theme value from context if available
            // This can be customized based on how themes are determined in the application
            context.Values["theme"] = context.ActionContext.HttpContext.Items["theme"]?.ToString() ?? string.Empty;
        }
    }
}
