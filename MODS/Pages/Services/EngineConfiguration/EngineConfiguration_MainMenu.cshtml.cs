using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Services;

namespace MODS.Pages.Services.EngineConfiguration
{
    public class EngineConfiguration_MainMenuModel : PageModel
    {
		public void ClearFormSession()
		{
            //remove session variables associated with form
            //viewmenu
			HttpContext.Session.Remove("engineconfig_viewmenu_filter");
			HttpContext.Session.Remove("engineconfig_viewmenu_filtertypes");
			HttpContext.Session.Remove("engineconfig_viewmenu_filtervalues");
			HttpContext.Session.Remove("engineconfig_viewmenu_filterdisplay");
			HttpContext.Session.Remove("engineconfig_viewmenu_sort");
			HttpContext.Session.Remove("engineconfig_viewmenu_sorttype");
			HttpContext.Session.Remove("engineconfig_viewmenu_sortorder");
			HttpContext.Session.Remove("engineconfig_viewmenu_sortdisplay");
			//entermenu
			HttpContext.Session.Remove("engineconfig_entermenu_updatefilter_reset");
			HttpContext.Session.Remove("engineconfig_entermenu_updatefilter");
			HttpContext.Session.Remove("engineconfig_entermenu_updatefilter_string");
			HttpContext.Session.Remove("engineconfig_entermenu_updatefilter_current");
			HttpContext.Session.Remove("engineconfig_entermenu_editfilter_reset");
			HttpContext.Session.Remove("engineconfig_entermenu_editfilter");
			HttpContext.Session.Remove("engineconfig_entermenu_editfilter_string");
			HttpContext.Session.Remove("engineconfig_entermenu_editfilter_current");
			//form
		}
	}
}