using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.PDFUtils;

namespace MODS.Pages.PDFStorage
{
	public class TestUploadModel : PageModel
	{
		[BindProperty]
		public IFormFile PDFFile { get; set; }

		private IHostingEnvironment _env;

		public TestUploadModel (IHostingEnvironment env)
		{
			_env = env;
		}

		public IActionResult OnPostSubmit()
        {
			SavePDF.SaveFromFile(PDFFile, _env);
			return new RedirectResult("/PDFStorage/TestDisplay/");
        }
    }
}