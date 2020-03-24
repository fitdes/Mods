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
            TableParams tableParams = new TableParams
            {
                TableName = tableName.ToLower()
            };
            List<dynamic> tableData = TableBuildSimple.StandardTable(tableParams);
            return new JsonResult(tableData);
        }
    }
}
