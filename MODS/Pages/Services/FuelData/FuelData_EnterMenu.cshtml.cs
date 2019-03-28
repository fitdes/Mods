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
using Microsoft.AspNetCore.Http.Internal;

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

        //[BindProperty] //makes accessible on page and model
        //public PdfDataTags.DataAndSourceDoc Pdf_Data { get; set; }

        //on pressing "New Fuel Record" button
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid) //&& Pdf_Data.FileName.ContentType == "application/pdf")
            {
                //HttpContext.Session.SetObject(GlobalNames.httpSessObj_FuelCert, FuelCertificateImport.ImportPdf(Pdf_Data.Document));
                PdfDataTags.DataAndSourceDoc dataAndSourceDoc;
                using (MemoryStream memStream = new MemoryStream())
                {
                    ThisFile.CopyTo(memStream);
                    byte[] pdfBytes = memStream.ToArray();
                    dataAndSourceDoc = FuelCertificateImport.ImportPdf(memStream, ThisFile.FileName, pdfBytes);
                }
                
                //PdfDataTags.DataAndSourceDoc dataAndSourceDoc = FuelCertificateImport.ImportPdf(ThisFile);
                
                //dataAndSourceDoc.SourceFileBytes = System.IO.Stream (ThisFile);

                HttpContext.Session.SetObject(GlobalNames.httpSessObj_FuelCert, dataAndSourceDoc);
                return new RedirectResult("/Services/FuelData/FuelData_ViewMenu");
            }
            else
            {
                return Page();
            }
        }
    }

}