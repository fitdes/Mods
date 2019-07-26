using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.Tables
{
	public class TableModel : PageModel
	{
		public JsonResult OnPostBuildTable(string sortFilter, string column, string value, string editUpdate)
		{
			var (html, display) = BuildTable.Build(RouteData.Values["text"].ToString(), editUpdate, sortFilter, 
				ConvertColumnNames.Convert(column, RouteData.Values["text"].ToString(), editUpdate), value);
			return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
		}
	}
}