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
        [BindProperty] //makes accessible on page and model
        public FuelPdfData Pdf_Data { get; set; }
        [BindProperty] //makes accessible on page and model
        public IFormFile ThisFile { get; set; }

        //[BindProperty] //makes accessible on page and model
        //public PdfDataTags.DataAndSourceDoc Pdf_Data { get; set; }

        public void SavePdf()
        {
            //convert pdf to byte array
            //byte[] pdfBytes = System.IO.File.ReadAllBytes(ThisFile.FileName);
            Pdf_Data.FileName = ThisFile.FileName;
            //put supplier into class
            //Pdf_Data.Supplier = Pdf_Data.Supplier;
        }

        //on pressing "New Fuel Record" button
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid) //&& Pdf_Data.FileName.ContentType == "application/pdf")
            {
                //HttpContext.Session.SetObject(GlobalNames.httpSessObj_FuelCert, FuelCertificateImport.ImportPdf(Pdf_Data.Document));
                SavePdf();
                HttpContext.Session.SetObject(GlobalNames.httpSessObj_FuelCert, FuelCertificateImport.ImportPdf(Pdf_Data));
                return new RedirectResult("/Services/FuelData/FuelData_ViewMenu");
            }
            else
            {
                return Page();
            }
        }
    }
    public class FuelPdfData
    {
        [Required(ErrorMessage = "Please select supplier")]
        public string Supplier { get; set; }
        [Required(ErrorMessage = "Please select fuel type")]
        public string FuelType { get; set; }
        [Required(ErrorMessage = "Please select RON")]
        public int RON { get; set; }

        public string FileName { get; set; }
        //public FormFile Document { get; set; }
    }
}