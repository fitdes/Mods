using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Utils.FormUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestCellChangelogUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

namespace MODS.Utils.TableUtils
{
    public class GetTable
    {
        public JsonResult OnPostGetTable(string tableName)
        {
            // Get array of data from database
            var tableData = TableBuildSimple.JsonResult(tableName);
            return new JsonResult(tableData);
        }
    }
}
