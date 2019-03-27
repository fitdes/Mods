using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_MainMenuModel : PageModel
    {
		public void ClearFormSession()
		{
            //remove session variables associated with form	--> move to class
            //viewmenu
			HttpContext.Session.Remove("engineConfig_viewMenuFilter_applied");
			HttpContext.Session.Remove("engineConfig_viewMenuFilters");
			HttpContext.Session.Remove("engineConfig_viewMenuFilterString");
			HttpContext.Session.Remove("engineConfig_viewMenuSort_applied");
			HttpContext.Session.Remove("engineConfig_viewMenuSorts");
			HttpContext.Session.Remove("engineConfig_viewMenuSortString");
			//entermenu
			HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilter_reset");
			HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilter_applied");
			HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilterString");
			HttpContext.Session.Remove("engineConfig_enterMenuUpdateFilters");
			HttpContext.Session.Remove("engineConfig_enterMenuEditFilter_reset");
			HttpContext.Session.Remove("engineConfig_enterMenuEditFilter_applied");
			HttpContext.Session.Remove("engineConfig_enterMenuEditFilterString");
			HttpContext.Session.Remove("engineConfig_enterMenuEditFilters");
			//form
		}
	}
}