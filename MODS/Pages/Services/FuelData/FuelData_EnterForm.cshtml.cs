using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.IO;
using MODS.Utils.FuelDataUtils;
using UtilitiesExtensionsLib.Extensions;
using Microsoft.AspNetCore.Hosting;
using MODS.Utils.PDFUtils;
using System.ComponentModel.DataAnnotations;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_EnterFormModel : PageModel
    {
        [BindProperty] //makes accessible on page and model
        [Required]
        public IFormFile ThisFile { get; set; }

        //hosting environment for pdfs
        private Microsoft.AspNetCore.Hosting.IHostingEnvironment env;
        public FuelData_EnterFormModel(Microsoft.AspNetCore.Hosting.IHostingEnvironment _env)
        {
            env = _env;
        }

        //on pressing "New Fuel Record" button
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                PdfDataTags.DataAndSourceDoc dataAndSourceDoc;
                using (MemoryStream memStream = new MemoryStream())
                {
                    ThisFile.CopyTo(memStream);
                    byte[] pdfBytes = memStream.ToArray();
                    string filename = Path.GetFileName(ThisFile.FileName);
                    HttpContext.Session.SetString("pdfname", filename);
                    //get pdf data
                    dataAndSourceDoc = PdfImport.ImportPdf(memStream, filename, pdfBytes);
                }
                //save pdf to directory (Ben) --> display on next page
                _ = SavePDF.SaveFromFile(ThisFile, env); //ignore returned byte array --> same as above
                SavePDF.SaveFromFile(ThisFile, env);

                //store pdf (name/byte array) and data in session
                HttpContext.Session.SetObject(FuelGlobalNames.httpSessObj_FuelCert, dataAndSourceDoc);
                //redirect to viewer page
                return new RedirectResult("/Services/FuelData/FuelData_SubmitForm");

            }
            else
            {
                return Page();
            }
        }
    }

}