using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Services;
using MODS.Tools;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewBoostModel : PageModel
	{
		[BindProperty]
		public TurboTypeData Turbo_Data { get; set; }

		public string TurboDropDown(string type)
		{
			List<SqlColumn> columns = new List<SqlColumn>();
			List<SqlTable> tables = new List<SqlTable>();

			switch (type)
			{
				case "boosttype":
					columns.Add(new SqlColumn { Name = "boostingType" });
					tables.Add(new SqlTable { Name = "boostingType" });
					break;
				case "manufacturer":
					columns.Add(new SqlColumn { Name = "manufacturer" });
					tables.Add(new SqlTable { Name = "manufacturer" });
					break;
			}
			SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns) + sql.From(tables) + SqlQueries.End;
			using (SqlConnection newBoostLoadCon = new SqlConnection())
			{
				sql.Connect(newBoostLoadCon);
				List<string> dropdownOptions = sql.ExecuteList(newBoostLoadCon, query, columns);
				HtmlBuilder html = new HtmlBuilder();
				string dropdownHTML = html.BuildDropdown(dropdownOptions);
				return dropdownHTML;
			}
		}
		public void SaveTurbo()
		{
			List<SqlColumn> checkColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "turbTypeId" }
			};
			List<SqlTable> checkTables = new List<SqlTable>
			{
				new SqlTable { Name = "turbType", Alias = "a", InnerJoins = new List<SqlInnerJoin>
				{
					new SqlInnerJoin { Table = "manufacturer", AliasA = "a", AliasB = "b", ColumnA = "manufacturerId" },
					new SqlInnerJoin { Table = "boostingType", AliasA = "a", AliasB = "c", ColumnA = "boostingTypeId" }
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
			string newQuery = SqlQueries.Declare_turbId_newBoost_new +
				sql.Insert(newColumns_turbType, "turbType") +
				SqlQueries.Output_turbId_newBoost_new +
				sql.Select(newColumns_turbType) +
				sql.From(newTables_turbType) +
				sql.Where(newFilters_turbType) +
				SqlQueries.End +
				SqlQueries.Select_turbId_newBoost_new +
				sql.Insert(newColumns_turbo, "turbo") +
				sql.Select(newColumns_turbo) +
				SqlQueries.End;
			string new_query = "DECLARE @turbTypeId_table TABLE(turbTypeId INT);" +
				"DECLARE @turbTypeId_new INT;" +
				"INSERT INTO turbType (manufacturerId, manufacturerPn, customerPn, boostingTypeId) " +
				"OUTPUT INSERTED.turbTypeId INTO @turbTypeId_table " +
				"SELECT a.manufacturerId, @manufacturerPn, @customerPn, b.boostingTypeId " +
				"FROM dbo.manufacturer AS a, dbo.boostingType AS b " +
				"WHERE a.manufacturer = @manufacturer AND b.boostingType = @boostingType;" +
				"SELECT @turbTypeId_new = turbTypeId " +
				"FROM @turbTypeId_table;" +
				"INSERT INTO turbo (turbSn, turbTypeId) " +
				"VALUES (@turbSn, @turbTypeId_new);";//good

			string existing_query = "DECLARE @turbTypeId_existing INT;" +
				"SELECT @turbTypeId_existing = turbTypeId " +
				"FROM ((turbType AS a " +
				"INNER JOIN dbo.manufacturer AS b ON a.manufacturerId = b.manufacturerId)" +
				"INNER JOIN dbo.boostingType AS c ON a.boostingTypeId = c.boostingTypeId)" +
				"WHERE b.manufacturer = @manufacturer AND c.boostingType = @boostingType " +
				"AND customerPn = @customerPn AND manufacturerPn = @manufacturerPn;" +"" +
				"INSERT INTO turbo (turbSn, turbTypeId) " +
				"VALUES (@turbSn, @turbTypeId_existing);";
			//check to see if entry id exists in table
			using (SqlConnection newturbo_save_con = new SqlConnection())
			{
				newturbo_save_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				SqlCommand newturbo_check_cmd = new SqlCommand(checkQuery, newturbo_save_con);

				newturbo_check_cmd.Parameters.AddWithValue("@manufacturerPn", Turbo_Data.ManufacturerPn);
				newturbo_check_cmd.Parameters.AddWithValue("@customerPn", Turbo_Data.CustomerPn);
				newturbo_check_cmd.Parameters.AddWithValue("@manufacturer", Turbo_Data.Manufacturer);
				newturbo_check_cmd.Parameters.AddWithValue("@boostingType", Turbo_Data.BoostingType);

				newturbo_save_con.Open();

				SqlDataReader newturbo_check_rdr = newturbo_check_cmd.ExecuteReader();
				bool check = false;
				while (newturbo_check_rdr.Read())
				{
					check = true;	//if record is found matching data entered by user, set bool to true
				}
				newturbo_check_rdr.Close();

				//now execute second command based on result
				string save_query =	check ? existing_query : new_query;

				SqlCommand newturbo_save_cmd = new SqlCommand(save_query, newturbo_save_con);

				newturbo_save_cmd.Parameters.AddWithValue("@manufacturerPn", Turbo_Data.ManufacturerPn);
				newturbo_save_cmd.Parameters.AddWithValue("@customerPn", Turbo_Data.CustomerPn);
				newturbo_save_cmd.Parameters.AddWithValue("@manufacturer", Turbo_Data.Manufacturer);
				newturbo_save_cmd.Parameters.AddWithValue("@boostingType", Turbo_Data.BoostingType);
				newturbo_save_cmd.Parameters.AddWithValue("@turbSn", Turbo_Data.SerialNo);

				newturbo_save_cmd.ExecuteNonQuery();

				newturbo_save_con.Close();
			}
		}
		public IActionResult OnPostSubmit()
		{
			SaveTurbo();

			HttpContext.Session.SetString("submit_service", "Eng. Config.");
			HttpContext.Session.SetString("submit_name", "New Boost Unit Form");
			HttpContext.Session.SetString("submit_heading", "Boost Unit Type/Customer Part No:");
			HttpContext.Session.SetString("submit_title", Turbo_Data.BoostingType + "/" + Turbo_Data.CustomerPn);
			HttpContext.Session.SetString("submit_menu", "/Services/EngineConfiguration/EngineConfiguration_MainMenu");
			HttpContext.Session.SetBoolean("submit_newcomponent", true);	//tell confirmation page that this is a form within a form
			return new RedirectResult("/Services/FormSubmit");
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