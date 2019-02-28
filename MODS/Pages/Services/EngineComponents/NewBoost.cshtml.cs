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

		public string TurboDropDown(string type)
		{
			string query = null;

			switch (type)
			{
				case "boosttype":
					query = "SELECT boostingType " +
						"FROM boostingType " +
						"ORDER BY boostingTypeId ASC;";
					break;
				case "manufacturer":
					query = "SELECT manufacturer " +
						"FROM manufacturer " +
						"ORDER BY manufacturer ASC;";
					break;
			}
			using (SqlConnection newturbo_load_con = new SqlConnection())
			{
				newturbo_load_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				SqlCommand newturbo_load_cmd = new SqlCommand(query, newturbo_load_con);

				newturbo_load_con.Open();
				SqlDataReader newturbo_load_rdr = newturbo_load_cmd.ExecuteReader();

				string dropdown = null;
				while (newturbo_load_rdr.Read())
				{
					dropdown += "<option";
					dropdown += " value='" + newturbo_load_rdr.GetValue(0) + "'>" + newturbo_load_rdr.GetValue(0);
					dropdown += "</option>";
				}
				newturbo_load_rdr.Close();
				newturbo_load_con.Close();
				return dropdown;
			}
		}
		public void SaveTurbo()
		{
			//check to see if entry id exists in table

			string check_query = "SELECT turbTypeId " +
				"FROM ((turbType AS a " +
				"INNER JOIN dbo.manufacturer AS b ON a.manufacturerId = b.manufacturerId)" +
				"INNER JOIN dbo.boostingType AS c ON a.boostingTypeId = c.boostingTypeId)" +
				"WHERE b.manufacturer = @manufacturer AND c.boostingType = @boostingType " +
				"AND customerPn = @customerPn AND manufacturerPn = @manufacturerPn;";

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
				"VALUES (@turbSn, @turbTypeId_new);";

			string existing_query = "DECLARE @turbTypeId_existing INT;" +
				"SELECT @turbTypeId_existing = turbTypeId " +
				"FROM ((turbType AS a " +
				"INNER JOIN dbo.manufacturer AS b ON a.manufacturerId = b.manufacturerId)" +
				"INNER JOIN dbo.boostingType AS c ON a.boostingTypeId = c.boostingTypeId)" +
				"WHERE b.manufacturer = @manufacturer AND c.boostingType = @boostingType " +
				"AND customerPn = @customerPn AND manufacturerPn = @manufacturerPn;" +"" +
				"INSERT INTO turbo (turbSn, turbTypeId) " +
				"VALUES (@turbSn, @turbTypeId_existing);";

			using (SqlConnection newturbo_save_con = new SqlConnection())
			{
				newturbo_save_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				SqlCommand newturbo_check_cmd = new SqlCommand(check_query, newturbo_save_con);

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