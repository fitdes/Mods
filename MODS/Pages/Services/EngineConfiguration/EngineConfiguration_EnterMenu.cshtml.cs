using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_EnterMenuModel : PageModel
	{
		//on pressing "create new form" button
		public IActionResult OnPostCreate()
		{
			if (ModelState.IsValid)
			{
				//set formtype to new
				return new RedirectResult("/Services/EngineConfiguration/EngineConfigurationForm/new/0");
			}
			else
			{
				return Page();
			}
		}
		public JsonResult OnPostBuildTable(string table, string method, string col, string value)
		{
			string html = null;
			string display = null;
			(html, display) = BuildTableWrapper(table, method, col, value);
			List<string> returnList = new List<string> { html, display };
			return new JsonResult(JsonConvert.SerializeObject(returnList));
		}
		public (string, string) BuildTableWrapper(string table, string method, string col, string value)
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
			List<string> columns = TableLists.engUpdateEditColumns;
			List<string> values = TableLists.engUpdateEditValues;
			List<string> headers = TableLists.engUpdateEditHeaders;
			string defaultSortCol = TableLists.engUpdateEditDefaultSortCol;
			string defaultSortValue = TableLists.engUpdateEditDefaultSortValue;
			List<List<string>> htmlElements = null;
			//get correct lists from tablelists class in switch statement and pass to buildtable fn
			switch (table)
			{
				case "update":
					type = "engUpdate";
					htmlElements = TableLists.engUpdateHtmlElements;
					break;
				case "edit":
					type = "engEdit";
					htmlElements = TableLists.engEditHtmlElements;
					break;
				default:
					break;
			}
			(html, display) = BuildTableLINQ.BuildTable<Eng>(type, method, col, value, columns, values, headers, defaultSortCol,
						defaultSortValue, htmlElements);
			return (html, display);
		}
	}
}