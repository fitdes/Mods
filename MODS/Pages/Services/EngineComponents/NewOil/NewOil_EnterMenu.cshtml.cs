using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

namespace MODS.Pages.Services.EngineComponents.NewOil
{
	public class NewOil_EnterMenuModel : PageModel
    {
		public IActionResult OnPostCreate()
		{
			if (ModelState.IsValid)
			{
				return new RedirectResult("/Services/EngineComponents/NewOil/NewOil/new/0");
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
			string type = "newOilEdit";
			List<string> columns = TableLists.newOilEditColumns;
			List<string> values = TableLists.newOilEditValues;
			List<string> headers = TableLists.newOilEditHeaders;
			string defaultSortCol = TableLists.newOilEditDefaultSortCol;
			string defaultSortValue = TableLists.newOilEditDefaultSortValue;
			List<(int, bool, List<int>, string)> htmlElements = TableLists.newOilEditHtmlElements;
			(html, display) = BuildTableLINQ.BuildTable<OilType>("newOil_enterMenu", type, method, col, value, columns, values, headers,
				defaultSortCol, defaultSortValue, htmlElements);
			return (html, display);
		}
	}
}