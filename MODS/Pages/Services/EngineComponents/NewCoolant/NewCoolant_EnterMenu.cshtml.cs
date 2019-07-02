using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using Newtonsoft.Json;

namespace MODS.Pages.Services.EngineComponents.NewCoolant
{
	public class NewCoolant_EnterMenuModel : PageModel
    {
		public IActionResult OnPostCreate()
		{
			if (ModelState.IsValid)
			{
				return new RedirectResult("/Services/EngineComponents/NewCoolant/NewCoolant/new/0");
			}
			else
			{
				return Page();
			}
		}
		public JsonResult OnPostBuildTable(string method, string col, string value, string table)
		{
			string html = null;
			string display = null;
			(html, display) = BuildTableWrapper(method, col, value);
			List<string> returnList = new List<string> { html, display };
			return new JsonResult(JsonConvert.SerializeObject(returnList));
		}
		public (string, string) BuildTableWrapper(string method, string col, string value)
		{
			//instantiate variables
			if (method == null)
				method = "none";
			if (col == null)
				col = "default";
			string html = null;
			string display = null;
			string type = "newCoolantEdit";
			List<string> headers = TableLists.newCoolantEditHeaders;
			List<(int, bool, List<int>, string)> htmlElements = TableLists.newCoolantEditHtmlElements;
			(html, display) = BuildTableLINQ.BuildCoolantTypeTable("newCoolant_enterMenu", type, method, col, value, headers, htmlElements);
			return (html, display);
		}
	}
}