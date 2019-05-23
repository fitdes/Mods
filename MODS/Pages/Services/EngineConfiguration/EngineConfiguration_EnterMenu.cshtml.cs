using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_EnterMenuModel : PageModel
	{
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
		public JsonResult OnPostBuildTable()
		{
			return new JsonResult("");
		}
		public (string, string) BuildTableWrapper()
		{
			return ("", "");
		}
		//create table displaying previously saved forms ready to be updated
		/*List<SqlColumn> columns = new List<SqlColumn> 
        {
            new SqlColumn { Name = "engId", Alias = "Link" },
            new SqlColumn { Name = "engNumb", Alias = "Engine Number" },
            new SqlColumn { Name = "engDesc", Alias = "Description" },
            new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project" },
            new SqlColumn { Name = "locationType", Alias = "Location" },
            new SqlColumn { Name = "(lastName + ', ' + firstName)", Alias = "Author" },
            new SqlColumn { Name = "CONVERT(varchar(19), engUpdated, 120)", Alias = "Date Updated" }
        };
		List<SqlTable> tables = new List<SqlTable>
		{
			new SqlTable{ Name = "eng", Alias = "a", Joins = new List<SqlJoin>
			{
				new SqlJoin { Type = "INNER", Table = "project", AliasA = "a", AliasB = "b", ColumnA = "projectId" },
				new SqlJoin { Type = "INNER", Table = "locationType", AliasA = "a", AliasB = "c", ColumnA = "locationTypeId" },
				new SqlJoin { Type = "INNER", Table = "employees", AliasA = "a", AliasB = "d", ColumnA = "employeeId" }
			}}	
        };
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
			string engineconfig_tablehtml = HtmlBuilder.BuildTable(tableRows);

            return engineconfig_tablehtml;*/
	}
}