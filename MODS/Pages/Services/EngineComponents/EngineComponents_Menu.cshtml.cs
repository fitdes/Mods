using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineComponents
{
    public class EngineComponents_MenuModel : PageModel
    {
        public void OnGet()
        {

        }

        public IActionResult OnPostBoost()
        {
            if (ModelState.IsValid)
            {
                return new RedirectResult("/Services/EngineComponents/NewBoost/NewBoost/new/0");
            }
            else
            {
                return Page();
            }
        }

        public IActionResult OnPostCam()
        {
            if (ModelState.IsValid)
            {
                return new RedirectResult("/Services/EngineComponents/NewCam/NewCam/new/0");
            }
            else
            {
                return Page();
            }
        }

        public JsonResult OnPostGetTable(string tableName, int? engId = null)
        {
            // Get desired columns and table name from tableName argument then get array of data from database
            var tableData = TableBuildSimple.JsonResult(tableName, engId);

            return new JsonResult(tableData);
        }
    }
}