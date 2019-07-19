using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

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
    }
}