using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewCoolantModel : PageModel
    {
		[BindProperty]
		public CoolantType UserCoolantType { get; set; }

		public void SaveCoolant()
		{
			List<CoolantType> NewCoolantTypes = new List<CoolantType>();
			for (int i = 0; i <= 3; i++)
			{
				NewCoolantTypes.Add(new CoolantType());
				NewCoolantTypes[i].CoolantType1 = UserCoolantType.CoolantType1;
				NewCoolantTypes[i].ProductCode = UserCoolantType.ProductCode;
				NewCoolantTypes[i].CoolantRatio = (50 - (i * 10)) + ":" + (50 + (i * 10));
			}
			using (var context = new TestEngContext())
			{
				context.CoolantType.AddRange(NewCoolantTypes);
				context.SaveChanges();
			}
		}
        public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data to sql db
				SaveCoolant();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Coolant Form");
				HttpContext.Session.SetString("submit_heading", "Coolant Type:");
				HttpContext.Session.SetString("submit_title", UserCoolantType.CoolantType1);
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