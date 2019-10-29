using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.Tables
{
    public class TableModel : PageModel
    {
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType)
        {
            //case statement
            string tableName = RouteData.Values["text"].ToString();
            List<TableColumn> columns = new List<TableColumn>();
            //get column list based on data type
            switch (tableName)
            {
                case "Eng":
                    columns = TableColumnLists.engTableColumns;
                    break;
                default:
                    break;
            }
            var (html, display) = TableBuild.Build(tableName, tableType, sortFilter, ConvertColumnNames.Convert(columns, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }
    }
}