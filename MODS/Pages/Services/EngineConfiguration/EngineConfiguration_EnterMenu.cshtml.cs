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
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType)
        {
			//get the right list of table columns depending on which table
            List<TableColumn> columns = new List<TableColumn>();
            if (tableType == "edit")
                columns = TableColumnLists.engEditTableColumns;
            else
                columns = TableColumnLists.engUpdateTableColumns;

            var (html, display) = TableBuild.Build("Eng", tableType, sortFilter, ConvertColumnNames.Convert(columns, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}