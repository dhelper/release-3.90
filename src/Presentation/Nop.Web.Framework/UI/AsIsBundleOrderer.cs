using System.Collections.Generic;

namespace Nop.Web.Framework.UI
{
    // Stub types to replace System.Web.Optimization types not available in .NET 8.0
    public interface IBundleOrderer
    {
        IEnumerable<BundleFile> OrderFiles(BundleContext context, IEnumerable<BundleFile> files);
    }

    public class BundleContext
    {
    }

    public class BundleFile
    {
        public string IncludedVirtualPath { get; set; }
    }

    public partial class AsIsBundleOrderer : IBundleOrderer
    {
        public virtual IEnumerable<BundleFile> OrderFiles(BundleContext context, IEnumerable<BundleFile> files)
        {
            return files;
        }
    }
}
