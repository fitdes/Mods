using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DbEFModel;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewCoolantModel : PageModel
    {
		//[BindProperty]
		//public CoolantData Coolant_Data { get; set; }
		[BindProperty]
		public coolantType FormCoolantType { get; set; }

		public void SaveCoolant()
		{
			/*List<List<SqlColumn>> coolantColumns = new List<List<SqlColumn>>();
			SqlQueries sql = new SqlQueries();
			string query = null;
			for (int i = 50; i >= 20; i -= 10)	//start at 50, decrement by 10 to 20
			{
				coolantColumns.Add(new List<SqlColumn>
				{
					new SqlColumn { Name = "coolantType", Parameterized = true, Value = Coolant_Data.Type },
					new SqlColumn { Name = "productCode", Parameterized = true, Value = Coolant_Data.ProductCode },
					new SqlColumn { Name = "coolantRatio", Parameterized = true, ParameterName = "coolantRatio" + i, Value = i + ":" + (100 - i) }
				});
			}
			List<SqlColumn> paramColumns = new List<SqlColumn>();
			for (int i = 0; i <= 3; i++)
			{
				//build query
				query += sql.Insert(coolantColumns[i], "coolantType") +
					sql.Select(coolantColumns[i]) +
					SqlQueries.End;
				//parameterization
				paramColumns.AddRange(coolantColumns[i]);
			}
			using (SqlConnection coolantCon = new SqlConnection())
			{
				sql.Connect(coolantCon);
				sql.ExecuteVoid(coolantCon, query, paramColumns);
			}*/

			List<coolantType> ratios = new List<coolantType>();
			for (int i = 0; i <= 3; i++)
			{
				ratios.Add(new coolantType());
				ratios[i].coolantType1 = FormCoolantType.coolantType1;
				ratios[i].productCode = FormCoolantType.productCode;
				ratios[i].coolantRatio = (50 - (i * 10)) + ":" + (50 + (i * 10));
			}
			using (var context = new TestEngEntities())
			{
				context.coolantTypes.AddRange(ratios);
				context.SaveChanges();
			}
		}
        public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data to sql db
				SaveCoolant();
				//session
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "New Coolant Form");
				HttpContext.Session.SetString("submit_heading", "Coolant Type:");
				HttpContext.Session.SetString("submit_title", FormCoolantType.coolantType1);
				HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");				//redirect
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
		}
		public class CoolantData
		{
			[Required(ErrorMessage = "Coolant Type Required!")]
			public string Type { get; set; }
			[Required(ErrorMessage = "Product Code Required!")]
			public string ProductCode { get; set; }
		}
    }
}