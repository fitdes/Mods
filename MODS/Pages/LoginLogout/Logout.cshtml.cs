using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.LoginLogout
{
	public class LogoutModel : PageModel
    {

		public IActionResult OnPost()
		{
			if (ModelState.IsValid)
			{
				//clear session storage as user is logged out
				HttpContext.Session.Clear();
				return new RedirectToPageResult("/Index");
			}
			else
			{
				return Page();
			}
			
		}
		//use session storage to allow user to redirect back where they came from if they don't want to logout
		public IActionResult OnPostCancelLogout()
		{
			if (ModelState.IsValid)
			{
				string previouspage = HttpContext.Session.GetString(GlobalSessionNames.page);
				if (string.IsNullOrEmpty(previouspage))
				{
					return Page();
				}
				else
				{
					return new RedirectToPageResult(previouspage);
				}
			}
			else
			{
				return Page();
			}				
		}
    }
}