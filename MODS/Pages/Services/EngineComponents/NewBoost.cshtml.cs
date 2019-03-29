using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewBoostModel : PageModel
	{
		[BindProperty]
		public TurboTypeData Turbo_Data { get; set; }

		public string TurboDropDown(string target)
		{
			FormInputs fi = new FormInputs();
			return fi.DropDowns(target);
		}
		public void SaveTurbo()
		{
			List<SqlColumn> checkColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "turbTypeId" }
			};
			List<SqlTable> checkTables = new List<SqlTable>
			{
				new SqlTable { Name = "turbType", Alias = "a", Joins = new List<SqlJoin>
				{
					new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "b", ColumnA = "manufacturerId" },
					new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = "a", AliasB = "c", ColumnA = "boostingTypeId" }
				}}
			};
			List<SqlFilter> checkFilters = new List<SqlFilter>
			{
				new SqlFilter { Type = "manufacturer", Join = "b", Value = Turbo_Data.Manufacturer },
				new SqlFilter { Type = "boostingType", Join = "c", Value = Turbo_Data.BoostingType },
				new SqlFilter { Type = "customerPn", Value = Turbo_Data.CustomerPn },
				new SqlFilter { Type = "manufacturerPn", Value = Turbo_Data.ManufacturerPn }
			};
			SqlQueries sql = new SqlQueries();
			//query to check if turbo spec (turbTypeId) already exists --> manufacturer PN and customer PN can be shared by multiple turbos having unique serial no
			string checkQuery = sql.Select(checkColumns) + sql.From(checkTables) + sql.Where(checkFilters) + SqlQueries.End;

			List<SqlColumn> newColumns_turbType = new List<SqlColumn>
			{
				new SqlColumn { Name = "manufacturerId", Join = "a" },
				new SqlColumn { Name = "manufacturerPn", Parameterized = true, Value = Turbo_Data.ManufacturerPn },
				new SqlColumn { Name = "customerPn", Parameterized = true, Value = Turbo_Data.CustomerPn },
				new SqlColumn { Name = "boostingTypeId", Join = "b" }
			};
			List<SqlTable> newTables_turbType = new List<SqlTable>
			{
				new SqlTable { Name = "manufacturer", Alias = "a" },
				new SqlTable { Name = "boostingType", Alias = "b" }
			};
			List<SqlFilter> newFilters_turbType = new List<SqlFilter>
			{
				new SqlFilter { Type = "manufacturer", Join = "a", Value = Turbo_Data.Manufacturer },
				new SqlFilter { Type = "boostingType", Join = "b", Value = Turbo_Data.BoostingType },
			};
			List<SqlColumn> newColumns_turbo = new List<SqlColumn>
			{
				new SqlColumn { Name = "turbSn", Parameterized = true, Value = Turbo_Data.SerialNo },
				new SqlColumn { Name = "turbTypeId", FromVariable = "turbTypeId_new" }
			};
			//query for completely new turbo entry (new manufacturer and customer PN)
			string newQuery = SqlQueries.Declare_turbTypeId_newBoost_new +	
				sql.Insert(newColumns_turbType, "turbType") +
				SqlQueries.Output_turbTypeId_newBoost_new +
				sql.Select(newColumns_turbType) +
				sql.From(newTables_turbType) +
				sql.Where(newFilters_turbType) +
				SqlQueries.End +
				SqlQueries.Select_turbTypeId_newBoost_new +
				sql.Insert(newColumns_turbo, "turbo") +
				sql.Select(newColumns_turbo) +
				SqlQueries.End;

			checkColumns[0].ToVariable = "turbTypeId_existing";			//add attribute to select turbTypeId into variable
			newColumns_turbo[1].FromVariable = "turbTypeId_existing";	//change to select from turbTypeId_existing variable

			//query for when turbo spec exists (existing manufacturer and customer pn) --> serial no is only new item
			string existingQuery = SqlQueries.Declare_turbTypeId_newBoost_existing +
				sql.Select(checkColumns) + 
				sql.From(checkTables) + 
				sql.Where(checkFilters) +
				SqlQueries.End +
				sql.Insert(newColumns_turbo, "turbo") +
				sql.Select(newColumns_turbo) +
				SqlQueries.End;

			using (SqlConnection newBoostSaveCon = new SqlConnection())
			{
				sql.Connect(newBoostSaveCon);
				//check if turbType entry already exists
				bool check = sql.ExecuteBool(newBoostSaveCon, checkQuery, checkColumns, checkFilters);
				//now execute second command based on result
				string saveQuery =	check ? existingQuery : newQuery;
				//add all of the columns and filters to a single list so that they can be parameterized --> parameterization function deals with duplicates
				//queries already built so can mess up lists as much as required
				checkColumns.AddRange(newColumns_turbType);     //columns
				checkColumns.AddRange(newColumns_turbo);
				checkFilters.AddRange(newFilters_turbType);		//filters
				//execute insert
				sql.ExecuteVoid(newBoostSaveCon, saveQuery, checkColumns, checkFilters);
			}
		}
		public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
		{
			FormInputs fi = new FormInputs();
			return fi.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
		}
		public IActionResult OnPostSubmit()
		{
			if (ModelState.IsValid)
			{
				SaveTurbo();
				//redirect to form submission page
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Boost Unit Form");
				HttpContext.Session.SetString("submit_heading", "Boost Unit Type/Customer Part No:");
				HttpContext.Session.SetString("submit_title", Turbo_Data.BoostingType + "/" + Turbo_Data.CustomerPn);
				HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");
				HttpContext.Session.SetBoolean("submit_newComponent", true);    //tell confirmation page that this is a form within a form
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
		}
	}
	public class TurboTypeData
	{
		[Required(ErrorMessage = "Manufacturer Required!")]
		public string Manufacturer { get; set; }

		public string ManufacturerPn { get; set; }

		[Required(ErrorMessage = "Customer Part Number Required!")]
		public string CustomerPn { get; set; }

		[Required(ErrorMessage = "Boost Unit Type Required!")]
		public string BoostingType { get; set; }

		[Required(ErrorMessage = "Serial Number Required!")]
		public string SerialNo { get; set; }
	}
}