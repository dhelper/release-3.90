using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Routing;
using Nop.Core.Infrastructure;


namespace Nop.Web.Framework.Themes
{
    /// <summary>
    /// Themable view engine
    /// </summary>
    public abstract class ThemeableVirtualPathProviderViewEngine : IViewEngine
    {
        #region Fields

        private const string CacheKeyFormat = ":ViewCacheEntry:{0}:{1}:{2}:{3}:{4}:{5}";
        private const string CacheKeyPrefixMaster = "Master";
        private const string CacheKeyPrefixPartial = "Partial";
        private const string CacheKeyPrefixView = "View";
        private static readonly string[] _emptyLocations = new string[0];

        protected string[] ViewLocationFormats { get; set; }
        protected string[] AreaViewLocationFormats { get; set; }
        protected string[] PartialViewLocationFormats { get; set; }
        protected string[] AreaPartialViewLocationFormats { get; set; }
        protected string[] MasterLocationFormats { get; set; }
        protected string[] AreaMasterLocationFormats { get; set; }
        protected IEnumerable<string> FileExtensions { get; set; }

        internal Func<string, string> GetExtensionThunk = System.IO.Path.GetExtension;

        #endregion

        #region Utilities & Methods

        protected virtual string GetAreaName(RouteData routeData)
        {
            object result;
            if (routeData.Values.TryGetValue("area", out result))
            {
                return (result as string);
            }
            return null;
        }

        protected virtual string GetCurrentTheme()
        {
            var themeContext = EngineContext.Current.Resolve<IThemeContext>();
            return themeContext.WorkingThemeName;
        }

        protected virtual string CreateCacheKey(string prefix, string name, string controllerName, string areaName, string theme)
        {
            return String.Format(CultureInfo.InvariantCulture, CacheKeyFormat,
                                 GetType().AssemblyQualifiedName, prefix, name, controllerName, areaName, theme);
        }

        protected virtual string AppendDisplayModeToCacheKey(string cacheKey, string displayMode)
        {
            return cacheKey + displayMode + ":";
        }

        public ViewEngineResult FindView(ActionContext context, string viewName, bool isMainPage)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            if (String.IsNullOrEmpty(viewName))
            {
                throw new ArgumentException("View name cannot be null or empty.", nameof(viewName));
            }

            return ViewEngineResult.NotFound(viewName, new[] { viewName });
        }

        public ViewEngineResult GetView(string executingFilePath, string viewPath, bool isMainPage)
        {
            if (String.IsNullOrEmpty(viewPath))
            {
                throw new ArgumentException("View path cannot be null or empty.", nameof(viewPath));
            }

            return ViewEngineResult.NotFound(viewPath, new[] { viewPath });
        }

        protected virtual string GetPath(ActionContext context, string[] locations, string[] areaLocations, string locationsPropertyName, string name, string controllerName, string theme, string cacheKeyPrefix, bool useCache, out string[] searchedLocations)
        {
            searchedLocations = _emptyLocations;

            if (String.IsNullOrEmpty(name))
            {
                return String.Empty;
            }

            string areaName = GetAreaName(context.RouteData);

            //little hack to get nop's admin area to be in /Administration/ instead of /Nop/Admin/ or Areas/Admin/
            if (!string.IsNullOrEmpty(areaName) && areaName.Equals("admin", StringComparison.InvariantCultureIgnoreCase))
            {
                var newLocations = areaLocations.ToList();
                newLocations.Insert(0, "~/Administration/Views/{1}/{0}.cshtml");
                newLocations.Insert(0, "~/Administration/Views/Shared/{0}.cshtml");
                areaLocations = newLocations.ToArray();
            }

            bool usingAreas = !String.IsNullOrEmpty(areaName);
            List<ViewLocation> viewLocations = GetViewLocations(locations, (usingAreas) ? areaLocations : null);

            if (!viewLocations.Any())
            {
                throw new InvalidOperationException(String.Format(CultureInfo.CurrentCulture, "Properties cannot be null or empty - {0}", locationsPropertyName));
            }

            bool nameRepresentsPath = IsSpecificPath(name);
            string cacheKey = CreateCacheKey(cacheKeyPrefix, name, (nameRepresentsPath) ? String.Empty : controllerName, areaName, theme);

            if (useCache)
            {
                return null;
            }
            else
            {
                return nameRepresentsPath
                    ? GetPathFromSpecificName(context, name, cacheKey, ref searchedLocations)
                    : GetPathFromGeneralName(context, viewLocations, name, controllerName, areaName, theme, cacheKey, ref searchedLocations);
            }
        }

        protected virtual string GetPathFromGeneralName(ActionContext context, List<ViewLocation> locations, string name, string controllerName, string areaName, string theme, string cacheKey, ref string[] searchedLocations)
        {
            string result = String.Empty;
            searchedLocations = new string[locations.Count];

            for (int i = 0; i < locations.Count; i++)
            {
                ViewLocation location = locations[i];
                string virtualPath = location.Format(name, controllerName, areaName, theme);

                if (FileExists(context, virtualPath))
                {
                    searchedLocations = _emptyLocations;
                    result = virtualPath;
                    break;
                }

                searchedLocations[i] = virtualPath;
            }

            return result;
        }

        protected virtual string GetPathFromSpecificName(ActionContext context, string name, string cacheKey, ref string[] searchedLocations)
        {
            string result = name;

            if (!(FilePathIsSupported(name) && FileExists(context, name)))
            {
                result = String.Empty;
                searchedLocations = new[] { name };
            }

            return result;
        }

        protected abstract bool FileExists(ActionContext context, string virtualPath);

        protected virtual bool FilePathIsSupported(string virtualPath)
        {
            if (FileExtensions == null)
            {
                return true;
            }
            else
            {
                string extension = GetExtensionThunk(virtualPath)?.TrimStart('.');
                return !string.IsNullOrEmpty(extension) && FileExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
            }
        }

        protected virtual List<ViewLocation> GetViewLocations(string[] viewLocationFormats, string[] areaViewLocationFormats)
        {
            List<ViewLocation> allLocations = new List<ViewLocation>();

            if (areaViewLocationFormats != null)
            {
                foreach (string areaViewLocationFormat in areaViewLocationFormats)
                {
                    allLocations.Add(new AreaAwareViewLocation(areaViewLocationFormat));
                }
            }

            if (viewLocationFormats != null)
            {
                foreach (string viewLocationFormat in viewLocationFormats)
                {
                    allLocations.Add(new ViewLocation(viewLocationFormat));
                }
            }

            return allLocations;
        }

        protected virtual bool IsSpecificPath(string name)
        {
            char c = name[0];
            return (c == '~' || c == '/');
        }

        #endregion

        #region Nested classes

        public class AreaAwareViewLocation : ViewLocation
        {
            public AreaAwareViewLocation(string virtualPathFormatString)
                : base(virtualPathFormatString)
            {
            }

            public override string Format(string viewName, string controllerName, string areaName, string theme)
            {
                return string.Format(CultureInfo.InvariantCulture, _virtualPathFormatString, viewName, controllerName, areaName, theme);
            }
        }

        public class ViewLocation
        {
            protected readonly string _virtualPathFormatString;

            public ViewLocation(string virtualPathFormatString)
            {
                _virtualPathFormatString = virtualPathFormatString;
            }

            public virtual string Format(string viewName, string controllerName, string areaName, string theme)
            {
                return string.Format(CultureInfo.InvariantCulture, _virtualPathFormatString, viewName, controllerName, theme);
            }
        }
        #endregion
    }

}
