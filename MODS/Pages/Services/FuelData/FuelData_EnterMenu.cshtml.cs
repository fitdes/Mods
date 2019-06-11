using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.IO;
using MODS.Utils.FuelDataUtils;
using UtilitiesExtensionsLib.Extensions;
using Microsoft.AspNetCore.Hosting;
using MODS.Pages.PDFStorage;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_EnterMenuModel : PageModel
    {
        //[BindProperty] //makes accessible on page and model
        //public FuelPdfData Pdf_Data { get; set; }
        [BindProperty] //makes accessible on page and model
        public IFormFile ThisFile { get; set; }
        [BindProperty] //makes accessible on page and model
        public string FileName { get; set; }

        private readonly IHostingEnvironment _env;
        //[BindProperty] //makes accessible on page and model
        //public PdfDataTags.DataAndSourceDoc Pdf_Data { get; set; }

        public FuelData_EnterMenuModel(IHostingEnvironment env)
        {
            _env = env;
        }

        //on pressing "New Fuel Record" button
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid) //&& Pdf_Data.FileName.ContentType == "application/pdf")
            {
                //HttpContext.Session.SetObject(GlobalNames.httpSessObj_FuelCert, FuelCertificateImport.ImportPdf(Pdf_Data.Document));
                PdfDataTags.DataAndSourceDoc dataAndSourceDoc;
                using (MemoryStream memStream = new MemoryStream())
                {
                    PDF.Save(ThisFile, _env);
                    ThisFile.CopyTo(memStream);
                    byte[] pdfBytes = memStream.ToArray();
                    dataAndSourceDoc = PdfImport.ImportPdf(memStream, ThisFile.FileName, pdfBytes);
                }

                HttpContext.Session.SetObject(FuelGlobalNames.httpSessObj_FuelCert, dataAndSourceDoc);
                return new RedirectResult("/Services/FuelData/FuelData_ViewMenu");
            }
            else
            {
                return Page();
            }
        }
    }

}