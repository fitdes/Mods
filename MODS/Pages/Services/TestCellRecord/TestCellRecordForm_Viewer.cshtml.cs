using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;

namespace MODS.Pages.Services.TestCellRecord
{
    public class TestCellRecordForm_ViewerModel : PageModel
    {

        public JsonResult OnPostGetTable(string tableName, int engId, int days = 28)
        {
            TableParams tableParams = new TableParams
            {
                TableName = tableName,
                EngineId = engId,
                Days = days
            };

            // Get desired columns and table name from tableName argument then get array of data from database
            var tableData = TableBuildSimple.StandardTable(tableParams);

            return new JsonResult(tableData);
        }

        public IActionResult OnPostCreate()
        {
            if (ModelState.IsValid)
            {
                //set formtype to new
                return new RedirectResult("/Services/TestCellRecord/TestCellRecordForm");
            }
            else
            {
                return Page();
            }
        }

        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType, string tableName = "CellChangelog")
        {
            var (html, display) = TableBuild.Build(tableName, tableType, sortFilter, ConvertColumnNames.Convert(TableColumnLists.testCellChangelog, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}