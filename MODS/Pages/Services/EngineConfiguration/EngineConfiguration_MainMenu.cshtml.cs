<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools; 
=======
﻿using Microsoft.AspNetCore.Mvc.RazorPages;
>>>>>>> 17c16456f9863b219c78288b25f0335620a3ece4

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_MainMenuModel : PageModel
    {
		public void ClearFormSession()
		{
            //remove session variables associated with form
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