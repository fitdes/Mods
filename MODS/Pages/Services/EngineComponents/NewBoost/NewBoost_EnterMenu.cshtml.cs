using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineComponents.NewBoost
{
    public class NewBoost_EnterMenuModel : PageModel
    {
		public IActionResult OnPostCreate()
		{
			if (ModelState.IsValid)
			{
				return new RedirectResult("/Services/EngineComponents/NewBoost/NewBoost/new/0");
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
			(html, display) = BuildTableWrapper(method, col, value, table);
			List<string> returnList = new List<string> { html, display };
			return new JsonResult(JsonConvert.SerializeObject(returnList));
		}
		public (string, string) BuildTableWrapper(string method, string col, string value, string table)
		{
			//instantiate variables
			if (method == null)
				method = "none";
			if (col == null)
				col = "default";
			string type = null;
			string html = null;
			string display = null;
			//call build table method
			List<string> columns = new List<string>();
			List<string> values = new List<string>();
			List<string> headers = new List<string>();
			string defaultSortCol = null;
			string defaultSortValue = null;
			List<(int, bool, List<int>, string)> htmlElements = null;
			//get correct lists from tablelists class in switch statement and pass to buildtable fn
			switch (table)
			{
				case "update":
					type = "newBoostUpdate";
					columns = TableLists.newBoostUpdateColumns;
					values = TableLists.newBoostUpdateValues;
					headers = TableLists.newBoostUpdateHeaders;
					defaultSortCol = TableLists.newBoostUpdateDefaultSortCol;
					defaultSortValue = TableLists.newBoostUpdateDefaultSortValue;
					htmlElements = TableLists.newBoostUpdateHtmlElements;
					(html, display) = BuildTableLINQ.BuildTable<TurbType>("newBoost_enterMenu", type, method, col, value, columns, values, headers,
				defaultSortCol, defaultSortValue, htmlElements);
					break;
				case "edit":
					type = "newBoostEdit";
					columns = TableLists.newBoostEditColumns;
					values = TableLists.newBoostEditValues;
					headers = TableLists.newBoostEditHeaders;
					defaultSortCol = TableLists.newBoostEditDefaultSortCol;
					defaultSortValue = TableLists.newBoostEditDefaultSortValue;
					htmlElements = TableLists.newBoostEditHtmlElements;
					(html, display) = BuildTableLINQ.BuildTable<Turbo>("newBoost_enterMenu", type, method, col, value, columns, values, headers,
				defaultSortCol, defaultSortValue, htmlElements);
					break;
				default:
					break;
			}
			return (html, display);
		}
	}
}