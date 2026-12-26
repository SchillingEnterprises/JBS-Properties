using System.Web.Optimization;

namespace JBS_Properties
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // Enable optimized bundles for release deployments.
            BundleTable.EnableOptimizations = true;

            // Bootstrap 5.3.9 is loaded from a version-pinned CDN with SRI
            // in Views/Shared/_Layout.cshtml. Bootstrap 5 no longer needs jQuery.
            // Keep the local bundle focused on application-owned styles.
            bundles.Add(new StyleBundle("~/Content/css").Include(
                "~/Content/Site.css"));
        }
    }
}
