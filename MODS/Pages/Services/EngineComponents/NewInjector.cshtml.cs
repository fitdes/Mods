using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using System.Linq;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewInjectorModel : PageModel
    {
		[BindProperty]
		public Inj uInj { get; set; }
		[BindProperty]
		public InjType uInjType { get; set; }
		[BindProperty]
		public Manufacturer uManufacturer { get; set; }

		public void SaveInjector()
		{
			using (var context = new TestEngContext())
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
				context.SaveChanges();
			}
		}
		public string InjectorDropDown(string target)
		{
			FormInputs fi = new FormInputs();
			return fi.DropDowns(target);
		}
		public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
		{
			FormInputs fi = new FormInputs();
			return fi.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
		}
		public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data
				SaveInjector();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Injector Form");
				HttpContext.Session.SetString("submit_heading", "Injector Serial No:");
				HttpContext.Session.SetString("submit_title", uInj.InjSn);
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