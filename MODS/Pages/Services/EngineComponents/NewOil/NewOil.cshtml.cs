using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.Services.EngineComponents.NewOil
{
	public class NewOilModel : PageModel
    {
		[BindProperty]
		public OilType uOilType { get; set; }
		[BindProperty]
		[FileExtensions(Extensions = ".pdf,.PDF", ErrorMessage = "Incorrect File Type! (.pdf/.PDF)")]
		public IFormFile Datasheet { get; set; }

		public void SaveOil()
		{
			//convert pdf to byte array
			if(Datasheet != null)
			{
				uOilType.DataSheet = FileToByteArray.Convert(Datasheet);
			}
			using (var context = new TestEngContext())
			{
				context.Add(uOilType);
				context.SaveChanges();
			}
		}

        public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data to sql db
				SaveOil();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Oil Form");
				HttpContext.Session.SetString("submit_heading", "Oil Type:");
				HttpContext.Session.SetString("submit_title", uOilType.OilManufacturer + "/" + uOilType.OilRange + "/" + uOilType.OilGrade);
				HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");
				//redirect
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
		}
    }
}