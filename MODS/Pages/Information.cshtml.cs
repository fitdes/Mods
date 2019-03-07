using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;

namespace MODS.Pages
{
	public class InformationModel : PageModel
    {
		public JsonResult OnGetRedirect()
		{
			Redirect rdr = new Redirect();
			int[] permittedlevels = { 1, 2, 3, 4, 5 };
			int redirecttoken = rdr.LoginAccessRedirect(permittedlevels);
			return new JsonResult(redirecttoken); //noooo
		}
	}
}