using System.Collections.Generic;
using System.Linq;
using FormsTablesLib;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.FormsTablesLib;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.FuelDataUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Pages.Services.FuelData
{

	public class FuelData_ViewMenuModel : PageModel
	{
		[BindProperty]
		public List<decimal> pdfData { get; set; } = new List<decimal>();

		public string BuildHtmlTable()
		{
			string html = string.Empty;
			PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
			fuel_certificate.TableRows = BuildHTMLTableElements.Build(fuel_certificate.TableRows, TableLists.fuelDataHtmlElements);
			fuel_certificate.TableRows.Insert(0, new List<string>	//add header row
			{
				"Test", "Result", "Info"
			});
			return HtmlBuilder.BuildTable(fuel_certificate.TableRows);
		}

		//add form data classes/lists to parameters of function called on submission to access form data
		public IActionResult OnPostSubmit()
		{
			if (ModelState.IsValid)
			{
				//save data to sql db
				//inititalise class
				FuelType fuel = new FuelType();
				//get values from session
				PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
				fuel.FuelType1 = fuel_certificate.MetaData.FuelType;
				fuel.FuelBlendNo = fuel_certificate.MetaData.FuelBlend;
				//fuel.Date = fuel_certificate.MetaData.Date;
				//assign values from form to parameters
				fuel = FuelPDFToParameters.Assign(fuel, pdfData);
				//save in db
				using (TestEngContext context = new TestEngContext())
				{
					//check fuel has not already been entered, if not, save to db
					var fuelCheck = context.FuelType.Where(x => x == fuel).SingleOrDefault();
					if (fuelCheck == null)
					{
						context.FuelType.Add(fuel);
						context.SaveChanges();
					}
				}
				//clear all session variables for this form
				ClearSession.Form("fuelData");	//TO DO
				//add values to session storage for "FormSubmit" success message
				HttpContext.Session.SetString(FormSubmitSessionNames.serviceType, "Fuel Data");
				HttpContext.Session.SetString(FormSubmitSessionNames.formName, "Fuel Data Entry Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.valueType, "Fuel Type/Blend No:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value, fuel.FuelType1 + "/" + fuel.FuelBlendNo);
				HttpContext.Session.SetString(FormSubmitSessionNames.menuButton, "/Services/FuelData/FuelData_MainMenu");
				//redirect
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
		}
		public IActionResult OnPostBack()
		{
			//redirect back to menu
			return new RedirectToPageResult("/Services/FuelData/FuelData_MainMenu");
		}
	}
}