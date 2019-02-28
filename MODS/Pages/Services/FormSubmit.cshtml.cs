using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace MODS.Pages
{
    public class FormSubmitModel : PageModel
    {
		public (string service, string name, string heading, string title, string menu) SubmitData()
		{
			string service = HttpContext.Session.GetString("submit_service");
			string name = HttpContext.Session.GetString("submit_name");
			string heading = HttpContext.Session.GetString("submit_heading");
			string title = HttpContext.Session.GetString("submit_title");
			string menu = HttpContext.Session.GetString("submit_menu");

			return (service, name, heading, title, menu);
		}
	}
}