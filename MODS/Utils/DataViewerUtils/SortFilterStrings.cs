using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.DataViewerUtils
{
	public static class SortFilterStrings
	{
		public static string BuildFilterRowString(string type, string method, string col, string value)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			List<string> rowFilters = new List<string>();
			List<string> sessionRowFilters = http.HttpContext.Session.GetObject<List<string>>("dataViewer_" + type + "_filterRow");
			List<string> rowFilterValues = new List<string>();
			List<string> sessionRowFilterValues = http.HttpContext.Session.GetObject<List<string>>("dataViewer_" + type + "_filterRowValues");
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
					http.HttpContext.Session.Remove("dataViewer_" + type + "_filterRow");
					http.HttpContext.Session.Remove("dataViewer_" + type + "_filterRowValues");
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
					http.HttpContext.Session.SetObject("dataViewer_" + type + "_filterRow", rowFilters);
					http.HttpContext.Session.SetObject("dataViewer_" + type + "_filterRowValues", rowFilterValues);
				}
			}
			if (defaultFilter || rowFilters == null || rowFilters.Count == 0 || method == "resetFilterRow")
			{
				rowFilterString = "1 = 1";
				if (method == "resetFilterRow")
				{
					http.HttpContext.Session.Remove("dataViewer_" + type + "_filterRow");
					http.HttpContext.Session.Remove("dataViewer_" + type + "_filterRowValues");
				}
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
		public static (string, List<string>) BuildFilterColumnString(List<string> headers, List<string> columns, List<string> values)
		{
			string filterColumnString = null;
			filterColumnString += "new(";
			for (int i = 0; i < columns.Count; i++)
			{
				filterColumnString += values[i];
				if (columns[i] != values[i]) //ie value is combination of 2 columns or from a joined table
					filterColumnString += " as " + columns[i];
				if (i < columns.Count - 1)
					filterColumnString += ", ";
			}
			filterColumnString += ")";
			return (filterColumnString, headers);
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
			if (sortCol == null || method == "resetSort")
			{
				sortCol = defaultCol;
				sortValue = defaultValue;
				if (method == "resetSort")
				{
					http.HttpContext.Session.Remove("dataViewer_" + type + "_sortCol");
					http.HttpContext.Session.Remove("dataViewer_" + type + "_sortValue");
				}
			}
			sortString = sortCol + " " + sortValue;
			return sortString;
		}
		public static string BuildDisplayString(string type, string method, string col, string value)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			string display = null;
			if (method != "none" && method != "resetSort" && method != "resetFilterRow" && method != "resetFilterColumn")
			{
				if (method == "filterRow" || method == "filterColumn")
				{
					display = http.HttpContext.Session.GetString("dataViewer_" + type + "_" + method + "String");
					if (display != null)
						display += "<br />";
				}
				display += StringConverter.Col(col) + "/" + value;
				if (method == "filterRow" || method == "filterColumn")
					http.HttpContext.Session.SetString("dataViewer_" + type + "_" + method + "String", display);
			}
			else if (method == "resetSort" || method == "resetFilterRow" || method == "resetFilterColumn")
			{
				display = "None";
				http.HttpContext.Session.Remove("dataViewer_" + type + "_" + method + "String");
			}
			return display;
		}
	}
}
