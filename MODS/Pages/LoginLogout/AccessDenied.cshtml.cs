using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.LoginLogout
{
	public class AccessDeniedModel : PageModel
    {
		public IActionResult OnPost()
		{
			return new RedirectToPageResult("/Menus/" + HttpContext.Session.GetString(LoginSessionNames.accessLevelString) + "_MainMenu");
		}
    }
}