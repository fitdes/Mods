using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewCamModel : PageModel
    {
		[BindProperty]
		public CamTypeData Cam_Data { get; set; }

		public void SaveCam()
		{
			//convert pdf to byte array
			byte[] fileBytes = null;
			if (Cam_Data.Profile.Length > 0)
			{
				using (var ms = new MemoryStream())
				{
					Cam_Data.Profile.CopyTo(ms);
					fileBytes = ms.ToArray();
				}
			}
			//create sql queries
			List<SqlColumn> checkColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "camTypeId" }
			};
			List<SqlTable> checkTables = new List<SqlTable>
			{
				new SqlTable { Name = "camType" }
			};
			List<SqlFilter> checkFilters = new List<SqlFilter>
			{
				new SqlFilter { Type = "camDuration", Value = Cam_Data.Duration.ToString() },
				new SqlFilter { Type = "camMaxLift", Value = Cam_Data.MaxLift.ToString() },
				new SqlFilter { Type = "camProfile", Value = Encoding.ASCII.GetString(fileBytes), ByteArray = true },	//pdf byte array
				new SqlFilter { Type = "camType", Value = Cam_Data.Type },
			};
			SqlQueries sql = new SqlQueries();
			string checkQuery = sql.Select(checkColumns) + sql.From(checkTables) + sql.Where(checkFilters) + SqlQueries.End;
			List<SqlColumn> newColumns_camType = new List<SqlColumn>
			{
				new SqlColumn { Name = "camDuration", Parameterized = true, Value = Cam_Data.Duration.ToString() },
				new SqlColumn { Name = "camMaxLift", Parameterized = true, Value = Cam_Data.MaxLift.ToString() },
				new SqlColumn { Name = "camProfile", Parameterized = true, Value = Encoding.ASCII.GetString(fileBytes), ByteArray = true },
				new SqlColumn { Name = "camType", Parameterized = true, Value = Cam_Data.Type }
			};
			List<SqlColumn> newColumns_cam = new List<SqlColumn>
			{
				new SqlColumn { Name = "camSn", Parameterized = true, Value = Cam_Data.Serial },
				new SqlColumn { Name = "camTypeId", FromVariable = "camTypeId_new" }
			};
			List<SqlTable> newTables_cam = new List<SqlTable>
			{
				new SqlTable { Name = "cam" }
			};
			string newQuery = SqlQueries.Declare_camTypeId_newCam_new +
				sql.Insert(newColumns_camType, "camType") +
				SqlQueries.Output_camTypeId_newCam_new +
				sql.Select(newColumns_camType) +
				SqlQueries.End +
				SqlQueries.Select_camTypeId_newCam_new +
				sql.Insert(newColumns_cam, "cam") +
				sql.Select(newColumns_cam) +
				SqlQueries.End;

			checkColumns[0].ToVariable = "camTypeId_existing";
			newColumns_cam[1].FromVariable = "camTypeId_existing";
																		
			string existingQuery = SqlQueries.Declare_camTypeId_newCam_existing +
				sql.Select(checkColumns) +
				sql.From(checkTables) +
				sql.Where(checkFilters) +
				SqlQueries.End +
				sql.Insert(newColumns_cam, "cam") +
				sql.Select(newColumns_cam) +
				SqlQueries.End;

			//execute queries
			using (SqlConnection newCamCon = new SqlConnection())
			{
				sql.Connect(newCamCon);
				bool check = sql.ExecuteBool(newCamCon, checkQuery, checkColumns, checkFilters);
				string saveQuery = check ? existingQuery : newQuery;
				checkColumns.AddRange(newColumns_camType);
				checkColumns.AddRange(newColumns_cam);
				sql.ExecuteVoid(newCamCon, saveQuery, checkColumns, checkFilters);
			}
		}
		public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid && Cam_Data.Profile.ContentType == "application/pdf")
			{
				//save data
				SaveCam();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Camshaft Form");
				HttpContext.Session.SetString("submit_heading", "Cam Type/Serial No:");
				HttpContext.Session.SetString("submit_title", Cam_Data.Type + "/" + Cam_Data.Serial);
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
	public class CamTypeData
	{
		[Required(ErrorMessage = "Type Required!")]
		public string Type { get; set; }

		[Required(ErrorMessage = "Duration Required!")]
		[RegularExpression(@"^\d+\.\d{1}$", ErrorMessage = "1 Decimal Place Required")]
		public decimal Duration { get; set; }

		[Required(ErrorMessage = "Max Lift Required!")]
		[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
		public decimal MaxLift { get; set; }

		[Required(ErrorMessage = "Camshaft Profile Required!")]
		public IFormFile Profile { get; set; }

		[Required(ErrorMessage = "Serial Number Required!")]
		public string Serial { get; set; }
	}
}