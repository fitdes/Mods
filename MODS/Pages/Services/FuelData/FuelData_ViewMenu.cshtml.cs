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

            if (Supplier == "Concawe")
            {
                PdfDataTags.DataandSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataandSourceDoc> (httpObjects.fuelCert);

                html = htmlBuilder.BuildTable(fuel_certificate.TableRow);
            }
            return html;
        }

        public string GetPdf()
        {
            return string.Empty;
        }
    }
}