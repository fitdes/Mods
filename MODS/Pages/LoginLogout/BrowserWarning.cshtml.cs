using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.SessionUtils;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Pages.LoginLogout
{
	public class BrowserWarningModel : PageModel
    {
        public IActionResult OnPostSafariContinue()
        {
			HttpContext.Session.SetBoolean(LoginSessionNames.safari, true);
			return new RedirectToPageResult("Index");
        }
    }
}