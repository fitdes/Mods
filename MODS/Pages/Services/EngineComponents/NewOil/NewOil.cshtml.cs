using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.PDFUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.Services.EngineComponents.NewOil
{
	public class NewOilModel : PageModel
    {
		[BindProperty]
		public OilType uOilType { get; set; }
		[BindProperty]
		//[FileExtensions(Extensions = ".pdf", ErrorMessage = "Incorrect File Type! (.pdf)")]
		public IFormFile Datasheet { get; set; }

		//hosting environment for pdfs
		private IHostingEnvironment env;
		public NewOilModel (IHostingEnvironment _env)
		{
			env = _env;
		}

		public string LoadOil()
		{
			ClearSession.Form("newOil");
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					var oilType = context.OilType.Where(x => x.OilTypeId == formId).Single();
					EngineComponentSession.OilType(oilType);
					//datasheet
					if (oilType.DataSheet != null)
					{
						SavePDF.SaveFromByteArray(oilType.DataSheet, oilType.DataSheetName, env);
						HttpContext.Session.SetString(EngineComponentsSessionNames.oilDataSheetName, oilType.DataSheetName);
					}
				}
			}
			return formType;
		}
		public void SaveOil()
		{
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			//saving pdf
			if (Datasheet != null && Datasheet.ContentType.ToLower() == "application/pdf")
			{
				SavePDF.SaveFromFile(Datasheet, env);
				uOilType.DataSheet = FileToByteArray.Convert(Datasheet);
				uOilType.DataSheetName = Path.GetFileName(Datasheet.FileName);
			}
			using (TestEngContext context = new TestEngContext())
			{
				if (formType == "new")
				{
					context.Add(uOilType);
				}
				else if (formType == "edt")
				{
					var existingOilType = context.OilType.Where(x => x.OilTypeId == formId).Single();
					existingOilType.OilManufacturer = uOilType.OilManufacturer;
					existingOilType.OilRange = uOilType.OilRange;
					existingOilType.OilGrade = uOilType.OilGrade;
					if (uOilType.DataSheet != null)
					{
						existingOilType.DataSheet = uOilType.DataSheet;
						existingOilType.DataSheetName = uOilType.DataSheetName;
					}
				}
				context.SaveChanges();
			}
		}

        public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data to sql db
				SaveOil();
				//clear session
				ClearSession.Form("newOil");
				//session
				HttpContext.Session.SetString(FormSubmitSessionNames.serviceType, "Eng. Config.");
				HttpContext.Session.SetString(FormSubmitSessionNames.formName, "New Oil Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.valueType, "Oil Type:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value, uOilType.OilManufacturer + "/" + uOilType.OilRange + "/" + uOilType.OilGrade);
				HttpContext.Session.SetString(FormSubmitSessionNames.menuButton, "/Services/EngineComponents/EngineComponents_MainMenu");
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