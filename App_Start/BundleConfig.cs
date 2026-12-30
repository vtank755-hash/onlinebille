using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;

namespace vivektank1
{
    public class BundleConfig
    {
        // For more information on Bundling, visit https://go.microsoft.com/fwlink/?LinkID=303951
        public static void RegisterBundles(BundleCollection bundles)
        {
            // The bundled scripts (Bootstrap 5) use modern JS syntax that the old
            // AjaxMin minifier inside System.Web.Optimization cannot parse and
            // crashes on (NullReferenceException in JSParser). Keep bundling but
            // never minify, so pages render plain <script>/<link> tags.
            BundleTable.EnableOptimizations = false;

            RegisterJQueryScriptManager();

            // Site.Master uses <webopt:bundlereference path="~/Content/css" />.
            // Without this bundle the control throws at runtime on every page.
            // StyleBundle is required here: webopt:BundleReference in Site.Master
            // detects CSS vs JS by the bundle type.
            bundles.Add(new StyleBundle("~/Content/css").Include(
                            "~/Content/bootstrap.css",
                            "~/Content/Site.css"));

            bundles.Add(new ScriptBundle("~/bundles/WebFormsJs").Include(
                            "~/Scripts/WebForms/WebForms.js",
                            "~/Scripts/WebForms/WebUIValidation.js",
                            "~/Scripts/WebForms/MenuStandards.js",
                            "~/Scripts/WebForms/Focus.js",
                            "~/Scripts/WebForms/GridView.js",
                            "~/Scripts/WebForms/DetailsView.js",
                            "~/Scripts/WebForms/TreeView.js",
                            "~/Scripts/WebForms/WebParts.js"));

            // Order is very important for these files to work, they have explicit dependencies
            bundles.Add(new ScriptBundle("~/bundles/MsAjaxJs").Include(
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjax.js",
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjaxApplicationServices.js",
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjaxTimer.js",
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjaxWebForms.js"));

            // Use the Development version of Modernizr to develop with and learn from. Then, when you’re
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                            "~/Scripts/modernizr-*"));

            // Rendered by Site.Master as Scripts.Render("~/Scripts/bootstrap.js"):
            // without this bundle the page would throw "bundle could not be found".
            // Plain Bundle (not ScriptBundle): the files are already minified and
            // AjaxMin cannot parse Bootstrap 5's ES2015+ syntax.
            bundles.Add(new Bundle("~/Scripts/bootstrap.js").Include(
                            "~/Scripts/jquery-3.7.0.min.js",
                            "~/Scripts/bootstrap.bundle.min.js"));
        }

        public static void RegisterJQueryScriptManager()
        {
            ScriptManager.ScriptResourceMapping.AddDefinition("jquery",
                new ScriptResourceDefinition
                {
                    Path = "~/scripts/jquery-3.7.0.min.js",
                    DebugPath = "~/scripts/jquery-3.7.0.js",
                    CdnPath = "http://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.7.0.min.js",
                    CdnDebugPath = "http://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.7.0.js"
                });
        }
    }
}