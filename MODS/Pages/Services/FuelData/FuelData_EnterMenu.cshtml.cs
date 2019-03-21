using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using MODS.Tools;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_EnterMenuModel : PageModel
    {
        [BindProperty] //makes accessible on page and model
        public FuelPdfData Pdf_Data { get; set; }

        [BindProperty] //makes accessible on page and model
        public PdfDataTags.DataAndSourceDoc DataAndSourceDoc { get; set; }

        public void SavePdf()
        {
            //convert pdf to byte array
            byte[] fileBytes = null;
            if (Pdf_Data.Document.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    Pdf_Data.Document.CopyTo(ms);
                    fileBytes = ms.ToArray();
                }
            }
            //create sql queries

        }

        //on pressing "New Fuel Record" button
        public IActionResult OnPostSubmit()
        {
            //PdfSharpImport pdfImport = new PdfSharpImport();

            //List<PdfDataTags.FuelData> fuelDatas = new List<PdfDataTags.FuelData>();
            if (ModelState.IsValid && Pdf_Data.Document.ContentType == "application/pdf")
            {

                HttpContext.Session.SetObject(GlobalNames.httpSessObj_FuelCert, FuelCertificateImport.ImportPdf(Pdf_Data.Document));

                return new RedirectResult("/Services/FuelData/FuelData_ViewMenu");
            }
            else
            {
                return Page();
            }
        }

        public IActionResult OnPostShowPdf()
        {
            return new RedirectResult("/Services/FuelData/Testing");
            //return new RedirectResult("/Services/pdfRenderer/web/viewer.html");

            //C: \Users\m0064900\Documents\Test Engineering\MODS\MODS\Services\pdfRenderer\web\viewer.html
        }

        public IActionResult OnTestPdf()
        {
            return new ContentResult() { Content = "/Services/pdfRenderer/web/viewer.html", ContentType = "html" };
        }
    }
    public class FuelPdfData
    {
        [Required(ErrorMessage = "Please pick supplier")]
        public string Supplier { get; set; }

        [Required(ErrorMessage = "Fuel data required")]
        public IFormFile Document { get; set; }
    }
}