using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Services;
using MODS.Tools;

namespace MODS.Pages.Services.FuelData
{
    [BindProperties]
    public class FuelData_EnterMenuModel : PageModel
    {
        HttpSessionObjects httpObjects = new HttpSessionObjects();
        

        //on pressing "New Fuel Record" button
        public IActionResult OnPostScan()
        {
            //   PdfSharpImport pdfImport = new PdfSharpImport();

            List<PdfDataTags.FuelData> fuelDatas = new List<PdfDataTags.FuelData>();

            HttpContext.Session.SetObject(httpObjects.fuelCert, FuelCertificateImport.ImportPdf(""));

            return new RedirectResult("/Services/FuelData/FuelData_ViewMenu");
        }
        public IActionResult OnPostTest()
        {
            return new RedirectResult("/Services/FuelData/FuelData_ViewMenu");
        }


    }
}