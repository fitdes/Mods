using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MODS.Pages.Services.DataViewer
{
	public class DataViewerModel : PageModel
	{
		public JsonResult OnPostBuildTable(string method, string col, string value, string table = null)
		{
			string html = null;
			string display = null;
			(html, display) = BuildTableWrapper(method, col, value);
			List<string> returnList = new List<string> { html, display };
			return new JsonResult(JsonConvert.SerializeObject(returnList));
		}
		public (string, string) BuildTableWrapper (string method, string col, string value)
		{
			//null values (initial load)
			if (method == null)
				method = "none";
			if (col == null)
				col = "default";
			//get type from url
			string type = RouteData.Values["text"].ToString();
			string html = null;
			string display = null;
			List<string> columns = new List<string>();
			List<string> values = new List<string>();
			List<string> headers = new List<string>();
			string defaultSortCol = null;
			string defaultSortValue = null;
			//call build table method
			switch (type)
			{
				case "eng":
					columns = TableLists.engColumns;
					values = TableLists.engValues;
					headers = TableLists.engHeaders;
					defaultSortCol = TableLists.engDefaultSortCol;
					defaultSortValue = TableLists.engDefaultSortValue;
					(html, display) = BuildTableLINQ.BuildTable<Eng>("dataViewer", type, method, col, value, columns, values, headers, 
						defaultSortCol, defaultSortValue);
					break;
				default:
					break;
			}
			return (html, display);
		}
	}
}