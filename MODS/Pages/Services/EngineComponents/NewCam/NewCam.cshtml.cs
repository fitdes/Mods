using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.FormTableUtils;
using MODS.Utils.PDFUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.Services.EngineComponents.NewCam
{
	public class NewCamModel : PageModel
    {
		[BindProperty]
		public CamType uCamType { get; set; }
		[BindProperty]
		public Cam uCam { get; set; }
		[BindProperty]
		public IFormFile Profile { get; set; }

		//hosting environment for pdfs
		private IHostingEnvironment env;
		public NewCamModel (IHostingEnvironment _env)
		{
			env = _env;
		}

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
						//datasheet
						if (camType.CamProfile != null)
						{
							SavePDF.SaveFromByteArray(camType.CamProfile, camType.CamProfileName, env);
							HttpContext.Session.SetString(EngineComponentsSessionNames.camProfileName, camType.CamProfileName);
						}
					}
					else if (formType == "edt")
					{
						var cam = context.Cam.Where(x => x.CamId == formId).Include(x => x.CamType).Single();
						EngineComponentSession.Cam(cam);
						//datasheet
						if (cam.CamType.CamProfile != null)
						{
							SavePDF.SaveFromByteArray(cam.CamType.CamProfile, cam.CamType.CamProfileName, env);
							HttpContext.Session.SetString(EngineComponentsSessionNames.camProfileName, cam.CamType.CamProfileName);
						}
					}
				}
			}
			return formType;
		}
		public void SaveCam()
		{
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//saving pdf to db
			if (Profile != null && Profile.ContentType.ToLower() == "application/pdf")
			{
				uCamType.CamProfile = FileToByteArray.Convert(Profile);
				uCamType.CamProfileName = Path.GetFileName(Profile.FileName);
			}
			//delete existing pdf from static storage --> stored in db instead
			if ((formType == "upd" || formType == "edt") && HttpContext.Session.GetString(EngineComponentsSessionNames.camProfileName) != null)
			{
				SavePDF.DeleteByName(HttpContext.Session.GetString(EngineComponentsSessionNames.camProfileName), env);
			}

			using (var context = new TestEngContext())
			{
				if (formType == "new" || formType == "upd")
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
						uCam.CamType = uCamType;
					}
					context.Cam.Add(uCam);
				}
				else if (formType == "edt")
				{
					var existingCam = context.Cam.Where(x => x.CamId == formId).Single();
					existingCam.CamTypeId = context.CamType
						.Where(x => x.CamType1 == uCamType.CamType1)
						.Where(x => x.CamPartNo == uCamType.CamPartNo)
						.Single().CamTypeId;
					existingCam.CamSn = uCam.CamSn;
					if (uCamType.CamProfile != null)
					{
						existingCam.CamType.CamProfile = uCamType.CamProfile;
						existingCam.CamType.CamProfileName = uCamType.CamProfileName;
					}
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
				HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Camshaft Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Cam Type:");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Part No/Serial No:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value1, uCamType.CamType1);
				HttpContext.Session.SetString(FormSubmitSessionNames.value2, uCamType.CamPartNo + "/" + uCam.CamSn);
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