using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace MODS.Pages.Services.EngineComponents
{
    public class NewPistonModel : PageModel
    {
		[BindProperty]
		public PistonData Piston_Data { get; set; }

		public void SavePiston()
		{
			List<SqlColumn> pistonColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "pistonSn", Parameterized = true, Value = Piston_Data.Serial },
				new SqlColumn { Name = "pistonDesc", Parameterized = true, Value = Piston_Data.Description }
			};
			List<SqlColumn> pistonMeasColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "pistonId", FromVariable = "pistonId_new" },
				new SqlColumn { Name = "creviceVol", Parameterized = true, Value = Piston_Data.CreviceVol.ToString() },
				new SqlColumn { Name = "buttGap", Parameterized = true, Value = Piston_Data.ButtGap.ToString() },
				new SqlColumn { Name = "cylVol", Parameterized = true, Value = Piston_Data.CylVol.ToString() },
				new SqlColumn { Name = "ringGap", Parameterized = true, Value = Piston_Data.RingGap.ToString() },
				new SqlColumn { Name = "cylNum", Parameterized = true, Value = Piston_Data.CylNo.ToString() }
			};
			SqlQueries sql = new SqlQueries();
			string query = SqlQueries.Declare_pistonId_newPiston +
				sql.Insert(pistonColumns, "piston") +
				SqlQueries.Output_pistonId_newPiston +
				sql.Select(pistonColumns) +
				SqlQueries.End +
				SqlQueries.Select_pistonId_newPiston +
				sql.Insert(pistonMeasColumns, "pistonMeas") +
				sql.Select(pistonMeasColumns) +
				SqlQueries.End;

			using (SqlConnection pistonCon = new SqlConnection())
			{
				sql.Connect(pistonCon);
				pistonColumns.AddRange(pistonMeasColumns);
				sql.ExecuteVoid(pistonCon, query, pistonColumns);
			}
		}
		public IActionResult OnPostSubmit()
		{
			if (ModelState.IsValid)
			{
				//save data to sql db
				SavePiston();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Piston Form");
				HttpContext.Session.SetString("submit_heading", "Piston Serial No:");
				HttpContext.Session.SetString("submit_title", Piston_Data.Serial);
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
	public class PistonData
	{
		[Required(ErrorMessage = "Serial Number Required!")]
		public string Serial { get; set; }
		[Required(ErrorMessage = "Piston Description Required!")]
		public string Description { get; set; }
		[Required(ErrorMessage = "Crevice Volume Required!")]
		[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
		public decimal CreviceVol { get; set; }
		[Required(ErrorMessage = "Butt Gap Required!")]
		[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
		public decimal ButtGap { get; set; }
		[Required(ErrorMessage = "Cylinder Volume Required!")]
		[RegularExpression(@"^\d+\.\d{3}$", ErrorMessage = "3 Decimal Places Required")]
		public decimal CylVol { get; set; }
		[Required(ErrorMessage = "Ring Gap Required!")]
		[RegularExpression(@"^\d+\.\d{3}$", ErrorMessage = "3 Decimal Places Required")]
		public decimal RingGap { get; set; }
		[Required(ErrorMessage = "Cylinder Number Required!")]
		public int CylNo { get; set; }
	}
}