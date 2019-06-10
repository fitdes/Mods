using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Pages
{
    public class FormSubmitModel : PageModel
    {
		public (string, string, string, string, string, string) SubmitData()
		{
			string formType = HttpContext.Session.GetString(FormSubmitSessionNames.formType);
			string heading1 = HttpContext.Session.GetString(FormSubmitSessionNames.heading1);
			string heading2 = HttpContext.Session.GetString(FormSubmitSessionNames.heading2);
			string value1 = HttpContext.Session.GetString(FormSubmitSessionNames.value1);
			string value2 = HttpContext.Session.GetString(FormSubmitSessionNames.value2);
			string redirectUrl = HttpContext.Session.GetString(GlobalSessionNames.page);

			return (formType, heading1, heading2, value1, value2, redirectUrl);
		}
	}
}