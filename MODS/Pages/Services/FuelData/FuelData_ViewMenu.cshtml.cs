using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using Microsoft.AspNetCore.Http;
using MODS.Services;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_ViewMenuModel : PageModel
    {
        HttpSessionObjects httpObjects = new HttpSessionObjects();

        public string ScanPdf(string Supplier)
        {
            string html = string.Empty;

            //instantiate class to build html queries
            HtmlBuilder htmlBuilder = new HtmlBuilder();

            //instantiate structure to receive fuel data
            List<PdfDataTags.FuelandSource> fuel_certificate = new List<PdfDataTags.FuelandSource>();

            if (Supplier == "Concawe")
            {
                fuel_certificate = HttpContext.Session.GetObject<List<PdfDataTags.FuelandSource>>(httpObjects.fuelCert);

                List<string> columns = new List<string> { "Field", "Value", "Comments"};

                html = htmlBuilder.Table(columns, fuel_certificate);
            }
            return html;
        }

        public string GetPdf()
        {
            return string.Empty;
        }
    }
}