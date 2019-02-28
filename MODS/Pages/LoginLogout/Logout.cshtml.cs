using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace MODS.Pages.LoginLogout
{
	public class LogoutModel : PageModel
    {

		public IActionResult OnPost()
		{
			//clear session storage as user is logged out
			HttpContext.Session.Clear();
			return new RedirectToPageResult("/Index");
		}
		//use session storage to allow user to redirect back where they came from if they don't want to logout
		public IActionResult OnPostCancelLogout()
		{
			string previouspage = HttpContext.Session.GetString("page");
			if (string.IsNullOrEmpty(previouspage))
			{
				return Page();
			}
			else
			{
				return new RedirectToPageResult(previouspage);
			}	
		}
    }
}