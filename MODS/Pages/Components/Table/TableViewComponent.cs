using Microsoft.AspNetCore.Mvc;

namespace MODS.Pages.Components.Table
{
	public class TableViewComponent : ViewComponent
	{
		public TableViewComponent() { }
		public IViewComponentResult Invoke()
		{
			return View("TableDefault");
		}
	}
}
