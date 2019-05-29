using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.FormTableUtils;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.Services.EngineComponents.Cam
{
	public class NewCamModel : PageModel
    {
		[BindProperty]
		public CamType uCamType { get; set; }
		[BindProperty]
		public Utils.TestEngDb.Cam uCam { get; set; }
		[BindProperty]
		[FileExtensions(Extensions = ".pdf,.PDF", ErrorMessage = "Incorrect File Type! (.pdf/.PDF)")]
		public IFormFile Profile { get; set; }

		public void SaveCam()
		{
			using (var context = new TestEngContext())
			{
				var camTypeQuery = context.CamType
					.Where(x => x.CamType1 == uCamType.CamType1)
					.Where(x => x.CamPartNo == uCamType.CamPartNo)
					.SingleOrDefault();
				if (camTypeQuery != null)
				{
					uCam.CamTypeId = camTypeQuery.CamTypeId;
				}
				else
				{
					if (uCamType.CamProfile != null)
					{
						uCamType.CamProfile = FileToByteArray.Convert(Profile);
					}
					uCam.CamType = uCamType;
				}
				context.Cam.Add(uCam);
				context.SaveChanges();
			}
		}
		public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
		{
			return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
		}
		public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data
				SaveCam();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Camshaft Form");
				HttpContext.Session.SetString("submit_heading", "Cam Type/Serial No:");
				HttpContext.Session.SetString("submit_title", uCamType.CamType1 + "/" + uCam.CamSn);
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