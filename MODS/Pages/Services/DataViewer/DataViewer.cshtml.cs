using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Pages.Services.DataViewer
{
	public class DataViewerModel : PageModel
	{
		public JsonResult OnPostBuildTable(string method, string col, string value)
		{
			return new JsonResult(BuildTableWrapper(method, col, value));
		}
		public string BuildTableWrapper (string method, string col, string value)
		{
			//null values (initial load)
			if (method == null)
				method = "none";
			if (col == null)
				col = "default";
			//get type from url
			string type = RouteData.Values["text"].ToString();
			string html = null;
			//call build table method
			List<string> columns = new List<string>();
			List<string> values = new List<string>();
			List<string> headers = new List<string>();
			string defaultSortCol = null;
			string defaultSortValue = null;
			switch (type)
			{
				case "eng":
					columns = TableLists.engColumns;
					values = TableLists.engValues;
					headers = TableLists.engHeaders;
					defaultSortCol = TableLists.engDefaultSortCol;
					defaultSortValue = TableLists.engDefaultSortValue;
					html = BuildTableLINQ.BuildVariableTable<Eng>(type, method, col, value, columns, values, headers, defaultSortCol, defaultSortValue);
					break;
				default:
					break;
			}
			return html;
		}
	}
}