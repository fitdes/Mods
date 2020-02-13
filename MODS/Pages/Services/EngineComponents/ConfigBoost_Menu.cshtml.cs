using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;

namespace MODS.Pages.Services.EngineComponents.NewBoost
{
    public class ConfigBoost_MenuModel : PageModel
    {
        public void OnGet()
        {

        }

        public IActionResult OnPostCreate()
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

        public JsonResult OnPostGetTable(string tableName, int? engId = null)
        {
            // Get desired columns and table name from tableName argument then get array of data from database
            var tableData = TableBuildSimple.JsonResult(tableName, engId);

            return new JsonResult(tableData);
        }
    }
}