using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineComponents.NewBoost
{
    public class NewBoost_EnterMenuModel : PageModel
    {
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
        public JsonResult OnPostBuildTable(string sortFilter, string column, string value, string editUpdate)
        {
            List<TableColumn> columns = new List<TableColumn>();
            if (editUpdate == "edit")
                columns = TableColumnLists.turboEditTableColumns;
            else
                columns = TableColumnLists.turboUpdateTableColumns;

            var (html, display) = BuildTable.Build("Turbo", editUpdate, sortFilter, ConvertColumnNames.Convert2(columns, column), value);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}