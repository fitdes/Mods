using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;

namespace MODS.Pages.Services.EngineComponents.NewPiston
{
    public class NewPiston_EnterMenuModel : PageModel
    {
        public IActionResult OnPostCreate()
        {
            if (ModelState.IsValid)
            {
                return new RedirectResult("/Services/EngineComponents/NewPiston/NewPiston/new/0");
            }
            else
            {
                return Page();
            }
        }
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableName)
        {
            List<TableColumn> columns = new List<TableColumn>();
            if (tableName == "edit")
                columns = TableColumnLists.pistonEditTableColumns;
            else
                columns = TableColumnLists.pistonUpdateTableColumns;

            var (html, display) = BuildTable.Build("Piston", tableName, sortFilter, ConvertColumnNames.Convert(columns, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}