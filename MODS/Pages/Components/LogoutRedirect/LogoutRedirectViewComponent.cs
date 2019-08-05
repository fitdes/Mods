using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.Components.LogoutRedirect
{
	public class LogoutRedirectViewComponent : ViewComponent
	{
		public LogoutRedirectViewComponent() { }
		public IViewComponentResult Invoke()
		{
			//access level array (contains permitted access levels for that page) set and stored in session at top of each page
			int[] accessLevels = HttpContext.Session.GetObject<int[]>(LoginSessionNames.accessLevels);
			return View("LogoutRedirectDefault", accessLevels);
		}
	}
}