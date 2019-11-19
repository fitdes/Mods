using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;

namespace MODS.Pages.Services.EngineComponents.NewCam
{
    public class NewCam_EnterMenuModel : PageModel
    {
        public IActionResult OnPostCreate()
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
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType)
        {
            List<TableColumn> columns = new List<TableColumn>();
            if (tableType == "edit")
                columns = TableColumnLists.camEditTableColumns;
            else
                columns = TableColumnLists.camUpdateTableColumns;

            var (html, display) = TableBuild.Build("Cam", tableType, sortFilter, ConvertColumnNames.Convert(columns, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}