using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.IO;
using MODS.Utils.FuelDataUtils;
using UtilitiesExtensionsLib.Extensions;
using Microsoft.AspNetCore.Hosting;
using MODS.Utils.PDFUtils;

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

		//hosting environment for pdfs
		private IHostingEnvironment env;
		public FuelData_EnterMenuModel(IHostingEnvironment _env)
		{
			env = _env;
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
                    ThisFile.CopyTo(memStream);
                    byte[] pdfBytes = memStream.ToArray();
                    dataAndSourceDoc = PdfImport.ImportPdf(memStream, ThisFile.FileName, pdfBytes);
                }
				//save pdf to directory (Ben) --> display on next page
				SavePDF.SaveFromFile(ThisFile, env);
				HttpContext.Session.SetString(FuelGlobalNames.pdfName, Path.GetFileName(ThisFile.FileName));
                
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