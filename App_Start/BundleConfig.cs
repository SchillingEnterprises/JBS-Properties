using System.Web.Optimization;

namespace JBS_Properties
{
    public class BundleConfig
    {
        // Enable release-mode bundling and minification
        // (in release mode; debug="false" in Web.config also ensures minification)
        BundleTable.EnableOptimizations = true;

        // Bootstrap 5.3.9 is loaded from a version-pinned CDN with SRI
        // in Views/Shared/_Layout.cshtml. Bootstrap 5 no longer needs jQuery.
        // The StyleBundle below combines Site.css with CDN-hosted Bootstrap CSS
        // for optimal caching and reduced request count.
        bundles.Add(new StyleBundle("~/Content/css").Include(
                  "~/Content/Site.css"));
    }
}
