using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Pages
{
    public class FormSubmitModel : PageModel
    {
		public (string, string, string, string, string) SubmitData()
		{
			string service = HttpContext.Session.GetString(FormSubmitSessionNames.serviceType);
			string name = HttpContext.Session.GetString(FormSubmitSessionNames.formName);
			string valueType = HttpContext.Session.GetString(FormSubmitSessionNames.valueType);
			string value = HttpContext.Session.GetString(FormSubmitSessionNames.value);
			string menu = HttpContext.Session.GetString(FormSubmitSessionNames.menuButton);

			return (service, name, valueType, value, menu);
		}
	}
}