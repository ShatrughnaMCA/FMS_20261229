using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;

namespace NST.Noida.ERP.FMS.Web
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            //bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            //            "~/Scripts/jquery-3.3.1.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            // only for Kendo - knockout
            bundles.Add(new ScriptBundle("~/bundles/Kendo-Knockout").Include(
                     "~/Scripts/kendo-knockout.js"
                   ));

            // side Scripts
            bundles.Add(new ScriptBundle("~/bundles/Kendo-Grid").Include(
                     "~/Scripts/kendo-grid.js"
                   ));

            // only for validation
            bundles.Add(new ScriptBundle("~/bundles/validation").Include(
                     "~/Scripts/jquery.validationEngine.js",
                     "~/Scripts/languages/jquery.validationEngine-en.js"
                   ));

            // Alertifyjs
            bundles.Add(new ScriptBundle("~/bundles/alertifyjs").Include(
                   "~/Scripts/alertify/alertify.js"
                   ));

            //Alertify Style
            bundles.Add(new StyleBundle("~/Content/alertifyCss").Include(
                   "~/Content/alertify/alertify.css",
                   "~/Content/alertify/default.css",
                   "~/Content/alertify/semantic.css"
                   ));

            bundles.Add(new StyleBundle("~/Content/validation").Include(
                   "~/Content/validationEngine.jquery.css"
                   ));

            // The Kendo js bundle
            bundles.Add(new ScriptBundle("~/bundles/KendoJS").Include(
                    "~/Scripts/KendoJS/2016.2/kendo.web.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.all.min.js",
                    "~/Scripts/KendoJS/2016.2/jszip.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.excel.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.pdf.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.aspnetmvc.min.js",
                    "~/Scripts/KendoJS/2016.2/cultures/kendo.culture.hi-IN.min.js"
                    ));

            bundles.Add(new StyleBundle("~/Content/Customcss").Include(
                      "~/Content/Custom/css/bootstrap-reboot.min.css",
                      "~/Content/Custom/css/bootstrap.min.css",
                      "~/Content/Custom/css/kendo.common.min.css",
                      "~/Content/Custom/css/kendo.custom.css",
                        "~/Content/Custom/css/style.css"
                   ));


            bundles.Add(new ScriptBundle("~/Script/lib/Knockout").Include(
                    
                   "~/Scripts/knockout-{version}.js",
                   "~/Scripts/lib/knockout/knockout.mapping-latest.js",
                   "~/Scripts/lib/knockout/kendo-knockout.js",
                   "~/Scripts/kendo.all.min.js",
                    "~/Scripts/lib/knockout/knockout-validation.js"));

            bundles.Add(new ScriptBundle("~/bundles/common").Include(
                     "~/Scripts/Custom/common.js"
                   ));

            bundles.Add(new StyleBundle("~/Content/Kendostyle").Include(

                   "~/Content/KendoCSS/2016.2/kendo.default.min.css",
                   "~/Content/KendoCSS/2016.2/kendo.common.min.css",
                   "~/Content/kendo.custom.css"
                   // "~/Content/KendoCSS/2016.2/kendo.default.mobile.min.css"

                   ));

            bundles.Add(new ScriptBundle("~/bundles/AddEditDocumentNumberingScheme").Include(
                    "~/Scripts/Custom/Setup/documentNumberingScheme.js"
                  ));
        }
    }
}