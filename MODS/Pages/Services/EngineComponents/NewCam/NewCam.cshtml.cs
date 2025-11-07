using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils.Cam;
using MODS.Utils.FormUtils;
using MODS.Utils.PDFUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.Services.EngineComponents.NewCam
{
	public class NewCamModel : PageModel
    {
		[BindProperty]
		public EngineComp_Cam cam { get; set; }

		//hosting environment for pdfs
		private Microsoft.AspNetCore.Hosting.IHostingEnvironment env;
		public NewCamModel (Microsoft.AspNetCore.Hosting.IHostingEnvironment _env)
		{
			env = _env;
		}

		public string LoadCam()
		{
			//clear session
			ClearSession.Form("newCam");

			//use url data to determine which cam/camType to load (if at all)
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//load data
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						//if update --> creating new sn with existing part no, only load camType
						var camType = context.CamType
							.Where(x => x.CamTypeId == formId)
							.Single();
						//store data in session
						EngineComp_CamSession.CamType(camType);
						//datasheet .pdf --> store in server-side so it can be displayed on the form
						if (camType.CamProfile != null)
						{
							SavePDF.SaveFromByteArray(camType.CamProfile, camType.CamProfileName, env);
							HttpContext.Session.SetString(EngineComponentsSessionNames.camProfileName, camType.CamProfileName);
						}
					}
					else if (formType == "edt")
					{
						//edit --> correct errors in cam, load cam
						var cam = context.Cam
							.Where(x => x.CamId == formId)
							.Include(x => x.CamType)
							.Single();
						//store data in session
						EngineComp_CamSession.Cam(cam);
						//datasheet .pdf --> store in server-side so it can be displayed on the form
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
			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//save data
			using (var context = new TestEngContext())
			{
				if (formType == "new" || formType == "upd")
				{
					//init new cam and assign form values to it
					var camEntity = new Cam
					{
						CamSn = cam.SerialNo,
						CamType = new CamType()
					};

					//add pdf to entity (if it exists)
					if (cam.Profile != null && cam.Profile.ContentType.ToLower() == "application/pdf")
					{
						camEntity.CamType.CamProfile = FileToByteArray.Convert(cam.Profile);
						camEntity.CamType.CamProfileName = Path.GetFileName(cam.Profile.FileName);
					}

					//check if camType already exists
					var camType = context.CamType
						.Where(x => x.CamType1 == cam.Type 
							&& x.CamPartNo == cam.PartNo)
						.SingleOrDefault();
					if (camType != null)
					{
						//if it does, just use id
						camEntity.CamTypeId = camType.CamTypeId;
					}
					else
					{
						//otherwise assign form values to new camType
						camEntity.CamType.CamType1 = cam.Type;
						camEntity.CamType.CamPartNo = cam.PartNo;
						camEntity.CamType.CamTypeDesc = cam.Description;
						camEntity.CamType.CamMaxLift = cam.MaxLift;
						camEntity.CamType.CamDuration = cam.Duration;
					}
					//add new cam to db
					context.Cam.Add(camEntity);
				}
				else if (formType == "edt")
				{
					//get existing cam and set new values
					//query from db
					var existingCam = context.Cam
						.Where(x => x.CamId == formId)
						.Single();
					existingCam.CamTypeId = context.CamType
						.Where(x => x.CamType1 == cam.Type 
							&& x.CamPartNo == cam.PartNo)
						.Single()
						.CamTypeId;
					//assign new values from form
					existingCam.CamSn = cam.SerialNo;
					if (cam.Profile != null && cam.Profile.ContentType.ToLower() == "application/pdf")
					{
						existingCam.CamType.CamProfile = FileToByteArray.Convert(cam.Profile);
						existingCam.CamType.CamProfileName = Path.GetFileName(cam.Profile.FileName);
					}
				}
				//save to db
				context.SaveChanges();

				//delete existing pdf from server-side storage (if it exists) --> store in db instead
				if ((formType == "upd" || formType == "edt") && HttpContext.Session.GetString(EngineComponentsSessionNames.camProfileName) != null)
				{
					SavePDF.DeleteByName(HttpContext.Session.GetString(EngineComponentsSessionNames.camProfileName), env);
				}
			}
		}
		//conditional dropdowns and autofills --> AJAX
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
				HttpContext.Session.SetString(FormSubmitSessionNames.value1, cam.Type);
				HttpContext.Session.SetString(FormSubmitSessionNames.value2, cam.PartNo + "/" + cam.SerialNo);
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