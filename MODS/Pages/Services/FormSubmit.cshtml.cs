using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using Microsoft.AspNetCore.Mvc;

namespace MODS.Pages
{
    public class FormSubmitModel : PageModel
    {
		public (string, string, string, string, string) SubmitData()
		{
			string formType = HttpContext.Session.GetString(FormSubmitSessionNames.formType);
			string heading1 = HttpContext.Session.GetString(FormSubmitSessionNames.heading1);
			string heading2 = HttpContext.Session.GetString(FormSubmitSessionNames.heading2);
			string value1 = HttpContext.Session.GetString(FormSubmitSessionNames.value1);
			string value2 = HttpContext.Session.GetString(FormSubmitSessionNames.value2);

			return (formType, heading1, heading2, value1, value2);
		}
		public IActionResult OnPostHomePage()
		{
			return new RedirectToPageResult("/Menus/" + HttpContext.Session.GetString(LoginSessionNames.accessLevelString) + "_MainMenu");
		}
		public IActionResult OnPostPreviousPage()
		{
			return new RedirectToPageResult(HttpContext.Session.GetString(GlobalSessionNames.page));
		}
	}
}