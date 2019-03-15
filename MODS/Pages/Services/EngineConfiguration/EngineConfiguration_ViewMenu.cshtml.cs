using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_ViewMenuModel : PageModel
    {
        [BindProperty]
        public SortInput Sort_Inputs { get; set; }
        [BindProperty]
        public FilterInput Filter_Inputs { get; set; }

        //generate table displaying all available submitted forms
        public string ViewmenuGenerateTable(List<SqlFilter> filters, List<SqlSort> sorts)
        {
            //list columns
            List<SqlColumn> columns = new List<SqlColumn>
            {
                new SqlColumn { Name = "engNumb", Alias = "Engine Number" },
                new SqlColumn { Name = "engDesc", Alias = "Description" },
                new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project" },
                new SqlColumn { Name = "locationType", Alias = "Location" },
                new SqlColumn { Name = "(lastName + ', ' + firstName)", Alias = "Author" },
                new SqlColumn { Name = "userName", Alias = "Username" },
				new SqlColumn { Name = "CONVERT(varchar(19), engUpdated, 120)", Alias = "Date Updated" },
				new SqlColumn { Name = "engType", Alias = "Engine Type" },
				new SqlColumn { Name = "cylNo", Alias = "Cylinders" },
                new SqlColumn { Name = "capacity", Alias = "Capacity (cm\xB3)" },
                new SqlColumn { Name = "bore", Alias = "Bore (mm)" },
                new SqlColumn { Name = "stroke", Alias = "Stroke (mm)" },
                new SqlColumn { Name = "crankOffset", Alias = "Crank Offset (\xB0)" },
                new SqlColumn { Name = "rodLength", Alias = "Rod Len. (mm)" },
                new SqlColumn { Name = "cr", Alias = "Comp. Ratio" }
            };

            //list table and inner joins to that table
            List<SqlTable> tables = new List<SqlTable>
            {
                new SqlTable { Name = "eng", Alias = "a", Joins = new List<SqlJoin>
                {
                    new SqlJoin { Type = "INNER", Table = "locationType", AliasA = "a", AliasB = "b", ColumnA = "locationTypeId" },
                    new SqlJoin { Type = "INNER", Table = "project", AliasA = "a", AliasB = "c", ColumnA = "projectId" },
                    new SqlJoin { Type = "INNER", Table = "engType", AliasA = "a", AliasB = "d", ColumnA = "engTypeId" },
                    new SqlJoin { Type = "INNER", Table = "employees", AliasA = "a", AliasB = "e", ColumnA = "employeeId" }
                }}
            };

            //get strings from sql query builder
            SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns) +
				sql.From(tables) +
				sql.Where(filters, "engineconfig_viewfilter") +
				sql.Order(sorts, "engineconfig_viewsort") +
				SqlQueries.End;

            using (SqlConnection engineConfigViewMenuCon = new SqlConnection())
            {
				sql.Connect(engineConfigViewMenuCon);
				List<string> data = sql.ExecuteList(engineConfigViewMenuCon, query, columns, filters);
				List<TableRow> rows = sql.ExecuteTable(engineConfigViewMenuCon, query, columns, filters);
				HtmlBuilder html = new HtmlBuilder();
				string engineconfig_tablehtml = html.BuildTable(rows);
                return engineconfig_tablehtml;
            }
        }
        public IActionResult OnPostFilter()
        {
			if (ModelState.IsValid)
			{
				HttpContext.Session.SetBoolean("engineConfig_viewMenuFilter_applied", true);
				return Page();
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostFilterReset()
        {
			if (ModelState.IsValid)
			{
				ClearSession ss = new ClearSession();
				ss.Table("engineconfig_viewfilter");
				return Page();
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostSort()
        {
			if (ModelState.IsValid)
			{
				HttpContext.Session.SetBoolean("engineConfig_viewMenuSort_applied", true);
				return Page();
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostSortReset()
        {
			if (ModelState.IsValid)
			{
				ClearSession ss = new ClearSession();
				ss.Table("engineconfig_viewsort");
				return Page();
			}
			else
			{
				return Page();
			}
        }
    }
    public class ViewmenuSortInputs
    {
        //class to bind filter and sort inputs to server-side
        public string Type { get; set; }

        public string Order { get; set; }
    }
    public class ViewmenuFilterInputs
    {
        public string Type { get; set; }

        public string Value { get; set; }
    }
}