using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.FormTableUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Pages.Services.EngineComponents.NewCam
{
	public class NewCamModel : PageModel
    {
		[BindProperty]
		public CamType uCamType { get; set; }
		[BindProperty]
		public Cam uCam { get; set; }
		/*[BindProperty]
		[FileExtensions(Extensions = ".pdf,.PDF", ErrorMessage = "Incorrect File Type! (.pdf/.PDF)")]
		public IFormFile Profile { get; set; }*/

		public string LoadCam()
		{
			ClearSession.Form("newCam");
			//use url data to determine which turbo/turbtype to load
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						var camType = context.CamType.Where(x => x.CamTypeId == formId).Single();
						EngineComponentSession.CamType(camType);
					}
					else if (formType == "edt")
					{
						var cam = context.Cam.Where(x => x.CamId == formId).Include(x => x.CamType).Single();
						EngineComponentSession.Cam(cam);
					}
				}
			}
			return formType;
		}
		public void SaveCam()
		{
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			using (var context = new TestEngContext())
			{
				if (formType == "new" || formType == "upd")
				{
					var camTypeQuery = context.CamType
					.Where(x => x.CamType1 == uCamType.CamType1)
					.Where(x => x.CamTypeDesc == uCamType.CamTypeDesc)
					.Where(x => x.CamPartNo == uCamType.CamPartNo)
					.SingleOrDefault();
					if (camTypeQuery != null)
					{
						uCam.CamTypeId = camTypeQuery.CamTypeId;
					}
					else
					{
						/*if (uCamType.CamProfile != null)
						{
							uCamType.CamProfile = FileToByteArray.Convert(Profile);
						}*/
						uCam.CamType = uCamType;
					}
					context.Cam.Add(uCam);
				}
				else if (formType == "edt")
				{
					var existingCam = context.Cam.Where(x => x.CamId == formId).Single();
					existingCam.CamTypeId = context.CamType.Where(x => x.CamType1 == uCamType.CamType1)
						.Where(x => x.CamTypeDesc == uCamType.CamTypeDesc)
						.Where(x => x.CamPartNo == uCamType.CamPartNo)
						.Single().CamTypeId;
					existingCam.CamSn = uCam.CamSn;
				}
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
				//clear session
				ClearSession.Form("newCam");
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