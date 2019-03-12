using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_EnterMenuModel : PageModel
    {
        //bind client-side user inputs to server-side variables using model binding
        [BindProperty]
        public FilterInput Update_Filter { get; set; }
        [BindProperty]
        public FilterInput Edit_Filter { get; set; }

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
        //create table displaying previously saved forms ready to be updated
        public string EntermenuGenerateTable(string tableType, List<SqlFilter> filters)
        {
            List<SqlColumn> columns = new List<SqlColumn>();  //list of columns --> custom data type defined in SqlQueries.cs
            List<SqlTable> tables = new List<SqlTable>();

            //create lists of columns, tables and joins for queries
            switch (tableType)
            {
                case "Update":
                    columns.AddRange(new List<SqlColumn>
                    {
                        new SqlColumn { Name = "engId", Alias = "Link"},
                        new SqlColumn { Name = "engNumb", Alias = "Engine Number"},
                        new SqlColumn { Name = "engDesc", Alias = "Description"},
                        new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project"}
                    });
                    tables.Add(new SqlTable
                    {
                        Name = "eng",
                        Alias = "a",
                        InnerJoins = new List<SqlInnerJoin>
                    {
                        new SqlInnerJoin { Table = "project", AliasA = "a", AliasB = "b", ColumnA = "projectId" }
                    }
                    });
                    break;
                case "Edit":
                    columns.AddRange(new List<SqlColumn>
                    {
                        new SqlColumn { Name = "engId", Alias = "Link" },
                        new SqlColumn { Name = "engNumb", Alias = "Engine Number" },
                        new SqlColumn { Name = "engDesc", Alias = "Description" },
                        new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project" },
                        new SqlColumn { Name = "locationType", Alias = "Location" },
                        new SqlColumn { Name = "(lastName + ', ' + firstName)", Alias = "Author" },
                        new SqlColumn { Name = "userName", Alias = "Username" },
                        new SqlColumn { Name = "CONVERT(varchar(19), engUpdated, 120)", Alias = "Date Updated" }
                    });
                    tables.Add(new SqlTable
                    {
                        Name = "eng",
                        Alias = "a",
                        InnerJoins = new List<SqlInnerJoin>
                    {
                        new SqlInnerJoin { Table = "project", AliasA = "a", AliasB = "b", ColumnA = "projectId" },
                        new SqlInnerJoin { Table = "locationType", AliasA = "a", AliasB = "c", ColumnA = "locationTypeId" },
                        new SqlInnerJoin { Table = "employees", AliasA = "a", AliasB = "d", ColumnA = "employeeId" }
                    }
                    });
                    break;
                default:
                    return "";
            }
			List<SqlSort> sorts = new List<SqlSort>
			{
				new SqlSort { Type = "engNumb", Order = "ASC" }
			};

            //create sql string
            //instantiate sql queries class (from MODS.Tools)
            SqlQueries sql = new SqlQueries();
            string query = sql.Select(columns) +
                sql.From(tables) +
                sql.Where(filters, "engineconfig_" + tableType.ToLower() + "filter") +
                sql.Order(sorts, "engineconfig_" + tableType.ToLower() + "sort");

            using (SqlConnection engineConfigEnterMenuCon = new SqlConnection())
            {
				sql.Connect(engineConfigEnterMenuCon);
				List<TableRow> tableRows = sql.ExecuteTable(engineConfigEnterMenuCon, query, columns, filters);
				//now edit rows/columns as necessary before passing to function
				string tableTypeShort = (tableType == "Update") ? "upd" : "edt";
				for (int i = 1; i < tableRows.Count; i++)
				{
					//change first column to links (not first row)
					tableRows[i].Columns[0].Link_Href = "/Services/EngineConfiguration/EngineConfigurationForm/" +
						tableTypeShort + "/" + tableRows[i].Columns[0].Value;
					tableRows[i].Columns[0].Value = tableType;
					tableRows[i].Columns[0].Class = "tablelink";
				}
				HtmlBuilder html = new HtmlBuilder();
				string engineconfig_tablehtml = html.BuildTable(tableRows);

                return engineconfig_tablehtml;
            }
        }
        public IActionResult OnPostUpdateFilter()
        {
			if (ModelState.IsValid)
			{
				HttpContext.Session.SetBoolean("engineConfig_enterMenuUpdateFilter_applied", true);
				return Page();
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostUpdateFilterReset()
        {
			if (ModelState.IsValid)
			{
				HttpContext.Session.SetBoolean("engineConfig_enterMenuUpdateFilter_reset", true);
				ClearSession ss = new ClearSession();
				ss.Table("engineconfig_updatefilter");
				return Page();
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostEditFilter()
        {
			if (ModelState.IsValid)
			{
				HttpContext.Session.SetBoolean("engineConfig_enterMenuEditFilter_applied", true);
				return Page();
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostEditFilterReset()
        {
			if (ModelState.IsValid)
			{
				HttpContext.Session.SetBoolean("engineConfig_enterMenuEditFilter_reset", true);
				ClearSession ss = new ClearSession();
				ss.Table("engineconfig_editfilter");
				return Page();
			}
			else
			{
				return Page();
			}
        }
    }
    public class EntermenuFilterInputs
    {
        public string Type { get; set; }

        public string Value { get; set; }
    }
}