using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.LoginLogout
{
    public class AccessDeniedModel : PageModel
    {
        public (string reason, int reasoncode) GetReason()
		{
			string reason = null;
			int reasoncode = 0;
			//check session storage to see if user is logged in
			bool log = Convert.ToBoolean(HttpContext.Session.GetBoolean(LoginSessionNames.loggedIn));
			if (!log == true) //if they aren't
			{
				reason = "User is Not Logged In!" + "<br>" + "(Connection Timeout - 120 Minutes)";
				reasoncode = 1;
			}
			else //if they are (but access level is incorrect)
			{
				reason = "User Does Not Have Required Clearance to Access this Area of the Site";
				reasoncode = 2;
			}
			return (reason, reasoncode);
		}
		public IActionResult OnPost()
		{
			HttpContext.Session.SetBoolean(LoginSessionNames.loginRedirectToken, true);
			return new RedirectToPageResult("/Index");
		}
		public IActionResult OnPostReturn()
		{
			string url = "/Menus/" + HttpContext.Session.GetString(LoginSessionNames.accessLevelString) + "_MainMenu";
			return new RedirectToPageResult(url);
		}
    }
}