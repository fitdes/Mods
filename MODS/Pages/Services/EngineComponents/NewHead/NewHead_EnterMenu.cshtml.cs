using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

namespace MODS.Pages.Services.EngineComponents.NewHead
{
	public class NewHead_EnterMenuModel : PageModel
    {
		public IActionResult OnPostCreate()
		{
			if (ModelState.IsValid)
			{
				return new RedirectResult("/Services/EngineComponents/NewHead/NewHead/new/0");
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
					type = "newHeadUpdate";
					columns = TableLists.newHeadUpdateColumns;
					values = TableLists.newHeadUpdateValues;
					headers = TableLists.newHeadUpdateHeaders;
					defaultSortCol = TableLists.newHeadUpdateDefaultSortCol;
					defaultSortValue = TableLists.newHeadUpdateDefaultSortValue;
					htmlElements = TableLists.newHeadUpdateHtmlElements;
					(html, display) = BuildTableLINQ.BuildTable<HeadType>("newHead_enterMenu", type, method, col, value, columns, values, headers,
				defaultSortCol, defaultSortValue, htmlElements);
					break;
				case "edit":
					type = "newHeadEdit";
					columns = TableLists.newHeadEditColumns;
					values = TableLists.newHeadEditValues;
					headers = TableLists.newHeadEditHeaders;
					defaultSortCol = TableLists.newHeadEditDefaultSortCol;
					defaultSortValue = TableLists.newHeadEditDefaultSortValue;
					htmlElements = TableLists.newHeadEditHtmlElements;
					(html, display) = BuildTableLINQ.BuildTable<Head>("newHead_enterMenu", type, method, col, value, columns, values, headers,
				defaultSortCol, defaultSortValue, htmlElements);
					break;
				default:
					break;
			}
			return (html, display);
		}
	}
}