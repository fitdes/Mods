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
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType, string tableName = "CellChangelog")
        {
            var (html, display) = BuildTable.Build(tableName, tableType, sortFilter, ConvertColumnNames.Convert(TableColumnLists.testCellChangelog, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}