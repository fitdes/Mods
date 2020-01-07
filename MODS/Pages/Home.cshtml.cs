using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODS.Utils.SessionUtils;

namespace MODS.Pages
{
    public class HomeModel : PageModel
    {
        public IActionResult OnPostGetAccessLevel()
        {
            string accessLevel = HttpContext.Session.GetString(LoginSessionNames.accessLevelString);
            return Content(accessLevel);
        }
    }
}