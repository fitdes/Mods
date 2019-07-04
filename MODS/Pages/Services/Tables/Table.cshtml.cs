using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.Tables
{
	public class TableModel : PageModel
	{
		public JsonResult OnPostBuildTable(string sortFilter, string column, string value, string table = null)
		{
			//convert columns
			var (html, display) = BuildTable.Build(RouteData.Values["text"].ToString(), sortFilter, column, value, table);	//hardcode tableType for eM
			return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
		}
	}
}