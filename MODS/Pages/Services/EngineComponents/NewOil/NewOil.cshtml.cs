using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.EngineComponentsUtils.Oil;
using MODS.Utils.PDFUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.IO;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.Services.EngineComponents.NewOil
{
	public class NewOilModel : PageModel
    {
		[BindProperty]
		public EngineComp_Oil oil { get; set; }

		//hosting environment for pdfs
		private Microsoft.AspNetCore.Hosting.IHostingEnvironment env;
		public NewOilModel (Microsoft.AspNetCore.Hosting.IHostingEnvironment _env)
		{
			env = _env;
		}

		public string LoadOil()
		{
			//clear session
			ClearSession.Form("newOil");

			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//load data
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					var oilType = context.OilType
						.Where(x => x.OilTypeId == formId)
						.Single();
					//store data in session
					EngineComp_OilSession.OilType(oilType);
					//datasheet --> store pdf in server-side storage so it can be displayed on form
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
			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			using (TestEngContext context = new TestEngContext())
			{
				if (formType == "new")
				{
					//init new oilType and assign values from form
					var oilTypeEntity = new OilType
					{
						OilManufacturer = oil.Manufacturer,
						OilRange = oil.Range,
						OilGrade = oil.Grade
					};
					//add .pdf if not null
					if (oil.DataSheet != null && oil.DataSheet.ContentType.ToLower() == "application/pdf")
					{
						oilTypeEntity.DataSheet = FileToByteArray.Convert(oil.DataSheet);
						oilTypeEntity.DataSheetName = Path.GetFileName(oil.DataSheet.FileName);
					}
					//add to db
					context.Add(oilTypeEntity);
				}
				else if (formType == "edt")
				{
					//get existing oilType and assign new values
					//query from db
					var existingOilType = context.OilType
						.Where(x => x.OilTypeId == formId)
						.Single();
					//assign new values
					existingOilType.OilManufacturer = oil.Manufacturer;
					existingOilType.OilRange = oil.Range;
					existingOilType.OilGrade = oil.Grade;
					//datasheet pdf
					if (oil.DataSheet != null && oil.DataSheet.ContentType.ToLower() == "application/pdf")
					{
						existingOilType.DataSheet = FileToByteArray.Convert(oil.DataSheet);
						existingOilType.DataSheetName = Path.GetFileName(oil.DataSheet.FileName);
					}
				}
				//save db
				context.SaveChanges();
			}
			//delete existing pdf if stored in db
			if (formType == "edt" && HttpContext.Session.GetString(EngineComponentsSessionNames.oilDataSheetName) != null)
			{
				SavePDF.DeleteByName(HttpContext.Session.GetString(EngineComponentsSessionNames.oilDataSheetName), env);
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
				HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Oil Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Oil Type:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value1, oil.Manufacturer + "/" + oil.Range + "/" + oil.Grade);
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