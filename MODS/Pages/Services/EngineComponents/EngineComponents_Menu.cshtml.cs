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

        public IActionResult OnPostCreate(string item)
        {
            string url = $"/Services/EngineComponents/New{item}/New{item}/new/0";
            if (ModelState.IsValid)
            {
                return new RedirectResult(url);
            }
            else
            {
                return Page();
            }
        }

        public JsonResult OnPostGetTable(string tableName)
        {
            TableParams tableParams = new TableParams
            {
                TableName = tableName.ToLower()
            };
            List<dynamic> tableData = TableBuildSimple.StandardTable(tableParams);
            // TODO200520
            // Add in modify column
            foreach (var column in tableData)
            {
                column.insert("Modify", "modify link");
            }
            return new JsonResult(tableData);
        }
    }
}