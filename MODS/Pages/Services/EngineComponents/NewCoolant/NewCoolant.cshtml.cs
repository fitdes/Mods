using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.EngineComponentsUtils.Coolant;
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
		public EngineComp_Coolant coolant { get; set; }

		public string LoadCoolant()
		{
			//clear session
			ClearSession.Form("newCoolant");

			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//load data
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					var coolantType = context.CoolantType
						.Where(x => x.CoolantTypeId == formId)
						.Single();
					//store data in session
					EngineComp_CoolantSession.CoolantType(coolantType);
				}
			}
			return formType;
		}
		public void SaveCoolant()
		{
			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			using (TestEngContext context = new TestEngContext())
			{
				if (formType == "new")
				{
					//init new coolant type entities
					List<CoolantType> NewCoolantTypeEntities = new List<CoolantType>();
					for (int i = 0; i <= 3; i++)
					{
						NewCoolantTypeEntities.Add(new CoolantType
						{
							CoolantType1 = coolant.Type,
							ProductCode = coolant.ProductCode,
							CoolantRatio = (50 - (i * 10)) + ":" + (50 + (i * 10))	//50:50, 40:60, 30:70 and 20:80
						});
					}
					//add to db
					context.CoolantType.AddRange(NewCoolantTypeEntities);
				}
				else if (formType == "edt")
				{
					//otherwise get existing coolant types and assign new values to them
					//query from db
					var existingCoolantType1 = context.CoolantType
						.Where(x => x.CoolantTypeId == formId)
						.Single()
						.CoolantType1;
					var existingCoolantTypes = context.CoolantType
						.Where(x => x.CoolantType1 == existingCoolantType1)
						.ToList();
					//assign new values
					foreach (CoolantType c in existingCoolantTypes)
					{
						c.CoolantType1 = coolant.Type;
						c.ProductCode = coolant.ProductCode;
					}
				}
				//save db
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
				HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Coolant Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Coolant Type:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value1, coolant.Type);			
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