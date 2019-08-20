using Microsoft.AspNetCore.Mvc;

namespace MODS.Pages.Components.LogoutRedirect
{
	public class LogoutRedirectViewComponent : ViewComponent
	{
		public LogoutRedirectViewComponent() { }
		public IViewComponentResult Invoke(int[] accessLevels)
		{
			if (accessLevels == null)
				accessLevels = new int[] { 0 };
			return View("LogoutRedirectDefault", accessLevels);
		}
	}
}