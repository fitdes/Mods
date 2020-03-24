using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Utils.FormUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestCellChangelogUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using MODS.Pages.Services.Tables;

namespace MODS.Pages.Services.OilSample
{
    public class QuickOilInfoModel : PageModel
    {
        //public void OnGet()
        //{

        //}

        public JsonResult OnPostGetTable(string tableName)
        {
            // Get array of data from database
            var tableData = TableBuildSimple.StandardTable(tableName);
            return new JsonResult(tableData);
        }
    }
}