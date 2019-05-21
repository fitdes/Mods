using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Pages.LoginLogout
{
	public class BrowserWarningModel : PageModel
    {
        public IActionResult OnPostSafariContinue()
        {
			HttpContext.Session.SetBoolean("loginData_safariSkip", true);
			return new RedirectToPageResult("Index");
        }
    }
}