using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.FormsTablesLib;
using MODS.Tools;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestCellChangelogUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using static MODS.Pages.Services.Charting.DashModel;

namespace MODS.Pages.Services.Charting
{
    [BindProperties]
    public class ResidencyPlotModel : PageModel
    {
        //  private readonly TestEngContext _context = new TestEngContext();
        //  public InternalResidencyPlotClass _internalResidency = new InternalResidencyPlotClass();

        //residency plot
        public InternalTestCellChangelog _cellChangelog { get; set; }

        // Called from ajaxPlotHeatMap, collects data from row click handler
        public IActionResult OnPostBindChartData(int cellId, int itemId, string componentName)
        {
            List<ResFinToJson> residencyData = new List<ResFinToJson>();
            using (TestEngContext context = new TestEngContext())
            {
                residencyData = ChartLinqQueries.GetResidencyData(context, cellId, itemId, componentName);
            }

            //   var resdata = JsonConvert.SerializeObject(residencyData, Formatting.None);

            return new JsonResult(JsonConvert.SerializeObject(residencyData, Formatting.None));
        }

        //table
        public JsonResult BuildMyTable(string tableType = "eng")
        {
            var (html, display) = TableBuild.Build(tableType, "single");
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }

        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType, string tableName)
        {
            List<TableColumn> columns = new List<TableColumn>();
            //tableName = "eng";
            // dynamically retrieve column names depending on table used
            columns = TableColumnLists.VariableColumns(tableName);

            var (html, display) = TableBuild.Build(tableName, tableType, sortFilter, ConvertColumnNames.Convert(columns, column), values);
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
            //            return new JsonResult(html);
        }

        public JsonResult OnPostGetTable(string tableName)
        {
            // Get desired columns and table name from tableName argument

            // Get array of data from database
            if (tableName != "Oil")
            {
                var tableData = TableBuildSimple.JsonResult(tableName);
                return new JsonResult(tableData);
            }
            else
            {
                using (TestEngContext c = new TestEngContext())
                {
                    var tableData = TableBuildSimple.OilSelect(c, 1, null);
                    return new JsonResult(tableData);
                }

            }
            //var tableData = tableData
            //return new JsonResult(JsonConvert.SerializeObject(tableData, Formatting.None));


        }

        //conditional dropdowns and autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            if (condition2 != null)
            {
                string[] _tempSplit = condition2.Split(" ");
                condition2 = _tempSplit[_tempSplit.Length - 1];
            }
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
    }
}