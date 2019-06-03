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
			int[] accessLevels = HttpContext.Session.GetObject<int[]>(LoginSessionNames.accessLevels);
			return View("LogoutRedirectDefault", accessLevels);
		}
	}
}