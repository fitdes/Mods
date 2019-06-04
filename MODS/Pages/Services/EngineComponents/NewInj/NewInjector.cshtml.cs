using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Linq;
using MODS.Utils.FormTableUtils;
using MODS.Utils.SessionUtils;
using System;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;

namespace MODS.Pages.Services.EngineComponents.NewInj
{
	public class NewInjectorModel : PageModel
    {
		[BindProperty]
		public Inj uInj { get; set; }
		[BindProperty]
		public InjType uInjType { get; set; }
		[BindProperty]
		public Manufacturer uManufacturer { get; set; }

		public (string, string, bool) LoadInjector()
		{
			ClearSession.Form("newInj");
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			string injTypeString = null;
			bool injMeasCheck = false;
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						var injType = context.InjType.Where(x => x.InjTypeId == formId).Include(x => x.Manufacturer).Single();
						EngineComponentSession.InjType(injType);
						injTypeString = injType.InjType1;
						if (injType.NozzelCnt != null)
							injMeasCheck = true;
					}
					else if (formType == "edt")
					{
						var inj = context.Inj.Where(x => x.InjId == formId).Include(x => x.InjType).Include(x => x.InjType.Manufacturer)
							.Single();
						EngineComponentSession.Inj(inj);
						injTypeString = inj.InjType.InjType1;
						if (inj.InjType.NozzelCnt != null)
							injMeasCheck = true;
					}
				}
			}
			return (formType, injTypeString, injMeasCheck);
		}
		public void SaveInjector()
		{
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			using (var context = new TestEngContext())
			{
				if (formType == "new" || formType == "upd")
				{
					var InjTypeQuery = context.InjType
					.Where(x => x.InjType1 == uInjType.InjType1)
					.Where(x => x.InjPartNo == uInjType.InjPartNo)
					.Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
					.SingleOrDefault();
					if (InjTypeQuery != null)
					{
						uInj.InjTypeId = InjTypeQuery.InjTypeId;
					}
					else
					{
						uInjType.ManufacturerId =
							context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
						uInj.InjType = uInjType;
					}
					context.Inj.Add(uInj);
				}
				else if (formType == "edt")
				{
					var existingInj = context.Inj.Where(x => x.InjId == formId).Single();
					int manufacturerId = context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
					existingInj.InjTypeId = context.InjType
						.Where(x => x.ManufacturerId == manufacturerId)
						.Where(x => x.InjType1 == uInjType.InjType1)
						.Where(x => x.InjPartNo == uInjType.InjPartNo)
						.Single().InjTypeId;
					existingInj.InjSn = uInj.InjSn;
				}
				context.SaveChanges();
			}
		}
		public string InjectorDropDown(string target)
		{
			return FormInputs.DropDowns(target);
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
				SaveInjector();
				//clear session
				ClearSession.Form("newInj");
				//session
				HttpContext.Session.SetString(FormSubmitSessionNames.serviceType, "Eng. Config.");
				HttpContext.Session.SetString(FormSubmitSessionNames.formName, "New Injector Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.valueType, "Injector Serial No:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value, uInj.InjSn);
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