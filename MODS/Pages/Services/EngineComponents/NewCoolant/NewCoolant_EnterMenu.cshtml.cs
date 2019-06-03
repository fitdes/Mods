using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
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
			List<string> columns = TableLists.newCoolantEditColumns;
			List<string> values = TableLists.newCoolantEditValues;
			List<string> headers = TableLists.newCoolantEditHeaders;
			string defaultSortCol = TableLists.newCoolantEditDefaultSortCol;
			string defaultSortValue = TableLists.newCoolantEditDefaultSortValue;
			List<List<string>> htmlElements = TableLists.newCoolantEditHtmlElements;
			(html, display) = BuildTableLINQ.BuildTable<CoolantType>("newCoolant_enterMenu", type, method, col, value, columns, values, headers,
				defaultSortCol, defaultSortValue, htmlElements);
			return (html, display);
		}
	}
}