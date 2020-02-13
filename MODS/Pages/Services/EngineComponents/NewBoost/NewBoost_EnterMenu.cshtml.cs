using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineComponents.NewBoost
{
    [System.Runtime.InteropServices.Guid("0655B414-BE72-44C8-8E56-A0A4ACAD9C5F")]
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
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType)
        {
            List<TableColumn> columns = new List<TableColumn>();
            if (tableType == "edit")
                columns = TableColumnLists.turboEditTableColumns;
            else
                columns = TableColumnLists.turboUpdateTableColumns;

            var (html, display) = TableBuild.Build("Turbo", tableType, sortFilter, ConvertColumnNames.Convert(columns, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}