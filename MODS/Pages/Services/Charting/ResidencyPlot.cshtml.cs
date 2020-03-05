using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Utils.FormUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestCellChangelogUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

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
        public IActionResult OnPostBindChartData(int itemId, string componentName)
        {
            List<ResFinToJson> residencyData = new List<ResFinToJson>();

            residencyData = ChartLinqQueries.GetResidencyData(itemId, componentName);


            return new JsonResult(JsonConvert.SerializeObject(residencyData, Formatting.None));
        }

        public JsonResult OnPostGetTable(string tableName)
        {
            TableParams tableParams = new TableParams
            {
                TableName = tableName.ToLower()
            };
            List<dynamic> tableData = TableBuildSimple.StandardTable(tableParams);

            //var tableData = TableBuildSimple.JsonResult(tableName);
            return new JsonResult(tableData);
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