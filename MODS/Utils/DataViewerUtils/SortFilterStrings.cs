using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Utils.DataViewerUtils
{
	public static class SortFilterStrings
	{
		public static string BuildFilterString(string type, string method, string col, string value)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			List<string> rowFilters = new List<string>();
			List<string> sessionRowFilters = http.HttpContext.Session.GetObject<List<string>>("dataViewer_" + type + "_filters");
			List<string> rowFilterValues = new List<string>();
			List<string> sessionRowFilterValues = http.HttpContext.Session.GetObject<List<string>>("dataViewer_" + type + "_filterValues");
			if (sessionRowFilters != null)
				rowFilters = sessionRowFilters;
			if (sessionRowFilterValues != null)
				rowFilterValues = sessionRowFilterValues;
			string rowFilterString = null;
			bool defaultFilter = false;
			if (method == "filterRow")
			{
				if (col == "default")
				{
					defaultFilter = true;
					http.HttpContext.Session.Remove("dataViewer_" + type + "_filters");
					http.HttpContext.Session.Remove("dataViewer_" + type + "_filterValues");
				}
				else
				{
					if (col.Contains(' '))
					{
						string[] colSpace = col.Split(" ");
						rowFilters.Add(colSpace[0].Trim());
						rowFilters.Add(colSpace[1].Trim());
						if (value.Contains(","))
							value = value.Replace(",", "");
						string[] valueSpace = value.Split(" ");
						rowFilterValues.Add(valueSpace[0].Trim());
						rowFilterValues.Add(valueSpace[1].Trim());
					}
					else
					{
						rowFilters.Add(col);
						rowFilterValues.Add(value);
					}
					http.HttpContext.Session.SetObject("dataViewer_" + type + "_filters", rowFilters);
					http.HttpContext.Session.SetObject("dataViewer_" + type + "_filterValues", rowFilterValues);
				}
			}
			if (defaultFilter || rowFilters == null || rowFilters.Count == 0)
			{
				rowFilterString = "1 = 1";
			}
			else
			{
				for (int i = 0; i < rowFilters.Count; i++)
				{
					rowFilterString += rowFilters[i] + " = \"" + rowFilterValues[i] + "\"";
					if (i < rowFilters.Count - 1)
						rowFilterString += " AND ";
				}
			}
			return rowFilterString;
		}
		public static string BuildSortString(string type, string method, string col, string value, string defaultCol, string defaultValue)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			string sortCol = null;
			string sortValue = null;
			string sessionSortCol = http.HttpContext.Session.GetString("dataViewer_" + type + "_sortCol");
			string sessionSortValue = http.HttpContext.Session.GetString("dataViewer_" + type + "_sortValue");
			if (sessionSortCol != null)
				sortCol = sessionSortCol;
			if (sessionSortValue != null)
				sortValue = sessionSortValue;
			string sortString = null;
			if (method == "sort")
			{
				sortCol = col;
				sortValue = value;
				if (sortValue.Contains(" "))
				{
					string[] sortValueSpace = sortValue.Split(" ");
					sortValue = sortValueSpace[0];
				}
				else if (sortValue.Contains(", "))
				{
					string[] sortValueComma = sortValue.Split(",");
					sortValue = sortValueComma[0];
				}
				if (sortCol == "default")
				{
					http.HttpContext.Session.Remove("dataViewer_" + type + "_sortCol");
					http.HttpContext.Session.Remove("dataViewer_" + type + "_sortValue");
				}
				else
				{
					http.HttpContext.Session.SetString("dataViewer_" + type + "_sortCol", sortCol);
					http.HttpContext.Session.SetString("dataViewer_" + type + "_sortValue", sortValue);
				}
			}
			if (sortCol == null)
			{
				sortCol = defaultCol;
				sortValue = defaultValue;
			}
			sortString = sortCol + " " + sortValue;
			return sortString;
		}
	}
}
