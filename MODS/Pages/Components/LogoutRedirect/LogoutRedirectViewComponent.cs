using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MODS.Tools;

namespace MODS.Pages.Components.LogoutRedirect
{
	public class LogoutRedirectViewComponent : ViewComponent
	{
		public LogoutRedirectViewComponent() { }
		public IViewComponentResult Invoke()
		{
			int[] accessLevels = HttpContext.Session.GetObject<int[]>("loginData_accessLevels");
			return View("LogoutRedirectDefault", accessLevels);
		}
	}
}