using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MODS.Tools;

namespace MODS.Pages.Components.LayoutRedirect
{
	public class LayoutRedirectViewComponent : ViewComponent
	{
		public LayoutRedirectViewComponent() { }
		public IViewComponentResult Invoke()
		{
			int[] accesslevels = HttpContext.Session.GetObject<int[]>("accesslevels");
			return View("LayoutRedirectDefault", accesslevels);
		}
	}
}