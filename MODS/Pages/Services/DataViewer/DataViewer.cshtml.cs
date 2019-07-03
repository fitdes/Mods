using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TableUtils;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.DataViewer
{
	public class DataViewerModel : PageModel
	{
		public JsonResult OnPostBuildTable(string sortFilter, string column, string value, string table = null)
		{
			string html = null;
			string display = null;
			(html, display) = BuildTable.Build(RouteData.Values["text"].ToString(), sortFilter, column, value);
			List<string> returnList = new List<string> { html, display };
			return new JsonResult(JsonConvert.SerializeObject(returnList));
		}
	}
}