using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineComponents.NewCoolant
{
	public class NewCoolantModel : PageModel
    {
		[BindProperty]
		public CoolantType uCoolantType { get; set; }

		public string LoadCoolant()
		{
			ClearSession.Form("newCoolant");
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					var coolantType = context.CoolantType.Where(x => x.CoolantTypeId == formId).Single();
					EngineComponentSession.CoolantType(coolantType);
				}
			}
			return formType;
		}
		public void SaveCoolant()
		{
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			List<CoolantType> NewCoolantTypes = new List<CoolantType>();
			for (int i = 0; i <= 3; i++)
			{
				NewCoolantTypes.Add(new CoolantType());
				NewCoolantTypes[i].CoolantType1 = uCoolantType.CoolantType1;
				NewCoolantTypes[i].ProductCode = uCoolantType.ProductCode;
				NewCoolantTypes[i].CoolantRatio = (50 - (i * 10)) + ":" + (50 + (i * 10));
			}
			using (TestEngContext context = new TestEngContext())
			{
				if (formType == "new")
				{
					context.CoolantType.AddRange(NewCoolantTypes);
				}
				else if (formType == "edt")
				{
					var existingCoolantType1 = context.CoolantType.Where(x => x.CoolantTypeId == formId).Single().CoolantType1;
					var existingCoolantTypes = context.CoolantType.Where(x => x.CoolantType1 == existingCoolantType1).ToList();
					foreach (CoolantType c in existingCoolantTypes)
					{
						c.CoolantType1 = uCoolantType.CoolantType1;
						c.ProductCode = uCoolantType.ProductCode;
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
				SaveCoolant();
				//clear session
				ClearSession.Form("newCoolant");
				//session
				HttpContext.Session.SetString(FormSubmitSessionNames.serviceType, "Eng. Config.");
				HttpContext.Session.SetString(FormSubmitSessionNames.formName, "New Coolant Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.valueType, "Coolant Type:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value, uCoolantType.CoolantType1);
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