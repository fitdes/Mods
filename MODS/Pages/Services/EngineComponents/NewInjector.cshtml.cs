using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace MODS.Pages.Services.EngineComponents
{
    public class NewInjectorModel : PageModel
    {
		[BindProperty]
		public InjectorData Injector_Data { get; set; }

		public string InjectorDropDown(string type)
		{
			List<SqlColumn> columns = new List<SqlColumn>();
			List<SqlTable> tables = new List<SqlTable>();

			switch (type)
			{
				case "manufacturer":
					columns.Add(new SqlColumn { Name = "manufacturer" });
					tables.Add(new SqlTable { Name = "manufacturer" });
					break;
			}
			SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns) + sql.From(tables) + SqlQueries.End;
			using (SqlConnection newInjectorDropdownCon = new SqlConnection())
			{
				sql.Connect(newInjectorDropdownCon);
				List<string> dropdownOptions = sql.ExecuteList(newInjectorDropdownCon, query, columns);
				HtmlBuilder html = new HtmlBuilder();
				string dropdownHTML = html.BuildDropdown(dropdownOptions);
				return dropdownHTML;
			}
		}
		public void SaveInjector()
		{
			List<SqlColumn> checkColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "injTypeId" }
			};
			List<SqlTable> checkTables = new List<SqlTable>
			{
				new SqlTable { Name = "injType", Alias = "a", Joins = new List<SqlJoin>
				{
					new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "b", ColumnA = "manufacturerId" }
				}}
			};
			List<SqlFilter> checkFilters = new List<SqlFilter>
			{
				new SqlFilter { Type = "injType", Value = Injector_Data.Type },
				new SqlFilter { Type = "manufacturer", Join = "b", Value = Injector_Data.Manufacturer }
			};
			SqlQueries sql = new SqlQueries();
			//query to check if injType already exists
			string checkQuery = sql.Select(checkColumns) + sql.From(checkTables) + sql.Where(checkFilters) + SqlQueries.End;

			List<SqlColumn> newColumns_injType = new List<SqlColumn>
			{
				new SqlColumn { Name = "injType", Parameterized = true, Value = Injector_Data.Type },
				new SqlColumn { Name = "manufacturerId", Join = "a" }
			};
			List<SqlTable> newTables_injType = new List<SqlTable>
			{
				new SqlTable { Name = "manufacturer", Alias = "a" }
			};
			List<SqlFilter> newFilters_injType = new List<SqlFilter>
			{
				new SqlFilter { Type = "manufacturer", Join = "a", Value = Injector_Data.Manufacturer }
			};
			List<SqlColumn> newColumns_inj = new List<SqlColumn>
			{
				new SqlColumn { Name = "injSn", Parameterized = true, Value = Injector_Data.Serial },
				new SqlColumn { Name = "qStatRefPress", Parameterized = true, Value = Injector_Data.QStatRefPress.ToString() },
				new SqlColumn { Name = "maxPress", Parameterized = true, Value = Injector_Data.MaxPress.ToString() },
				new SqlColumn { Name = "nozzelCnt", Parameterized = true, Value = Injector_Data.NozzleCount.ToString() },
				new SqlColumn { Name = "injTypeId", FromVariable = "injTypeId_new" }
			};
			//query for completely new injType and inj entries
			string newQuery = SqlQueries.Declare_injTypeId_newInjector_new +
				sql.Insert(newColumns_injType, "injType") +
				SqlQueries.Output_injTypeId_newInjector_new +
				sql.Select(newColumns_injType) +
				sql.From(newTables_injType) +
				sql.Where(newFilters_injType) +
				SqlQueries.End +
				SqlQueries.Select_injTypeId_newInjector_new +
				sql.Insert(newColumns_inj, "inj") +
				sql.Select(newColumns_inj) +
				SqlQueries.End;

			checkColumns[0].ToVariable = "injTypeId_existing";	//select existing injTypeId into variable, then select from that variable
			newColumns_inj[4].FromVariable = "injTypeId_existing";

			//query for existing injType and new inj
			string existingQuery = SqlQueries.Declare_injTypeId_newInjector_existing +
				sql.Select(checkColumns) +
				sql.From(checkTables) +
				sql.Where(checkFilters) +
				SqlQueries.End +
				sql.Insert(newColumns_inj, "inj") +
				sql.Select(newColumns_inj) +
				SqlQueries.End;

			using (SqlConnection newInjectorSaveCon = new SqlConnection())
			{
				sql.Connect(newInjectorSaveCon);
				//check for injType
				bool check = sql.ExecuteBool(newInjectorSaveCon, checkQuery, checkColumns, checkFilters);
				//now execute second command based on result
				string saveQuery = check ? existingQuery : newQuery;
				checkColumns.AddRange(newColumns_injType);
				checkColumns.AddRange(newColumns_inj);
				checkFilters.AddRange(newFilters_injType);
				sql.ExecuteVoid(newInjectorSaveCon, saveQuery, checkColumns, checkFilters);
			}
		}
		public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data
				SaveInjector();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Injector Form");
				HttpContext.Session.SetString("submit_heading", "Injector Serial No:");
				HttpContext.Session.SetString("submit_title", Injector_Data.Serial);
				HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");
				HttpContext.Session.SetBoolean("submit_newComponent", true);
				//redirect
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
        }
    }
	public class InjectorData
	{
		[Required(ErrorMessage = "Injector Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Serial Number Required!")]
		public string Serial { get; set; }
		[Required(ErrorMessage = "Static Ref Pressure Required!")]
		//[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
		public int QStatRefPress { get; set; }
		[Required(ErrorMessage = "Max Pressure Required!")]
		//[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
		public int MaxPress { get; set; }
		[Required(ErrorMessage = "Nozzle Count Required!")]
		public int NozzleCount { get; set; }
	}
}