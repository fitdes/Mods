using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineConfiguration
{
    public class EngineConfiguration_EnterMenuModel : PageModel
    {
        //on pressing "create new form" button
        public IActionResult OnPostCreate()
        {
            if (ModelState.IsValid)
            {
                //set formtype to new
                return new RedirectResult("/Services/EngineConfiguration/EngineConfigurationForm/new/0");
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
                columns = TableColumnLists.engEditTableColumns;
            else
                columns = TableColumnLists.engUpdateTableColumns;

            var (html, display) = BuildTable.Build("Eng", editUpdate, sortFilter, ConvertColumnNames.Convert2(columns, column), value);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}