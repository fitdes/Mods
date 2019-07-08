using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.DataViewerUtils
{
	public static class SortFilterStrings
	{
		public static string BuildFilterRowString(string area, string type, string method, string col, string value)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			List<string> rowFilters = new List<string>();
			List<string> sessionRowFilters = http.HttpContext.Session.GetObject<List<string>>(area + "_" + type + DataViewerSessionNames.filterRow);
			List<string> rowFilterValues = new List<string>();
			List<string> sessionRowFilterValues = http.HttpContext.Session.GetObject<List<string>>(area + "_" + type + DataViewerSessionNames.filterRowValues);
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
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.filterRow);
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.filterRowValues);
				}
				else
				{
					if (col.Contains(' '))
					{
						string[] colSpace = col.Split(" ");
						if (rowFilters.Contains(colSpace[0]))
						{
							int index = rowFilters.FindIndex(a => a == colSpace[0]);
							rowFilters.RemoveAt(index);
							rowFilters.RemoveAt(index);	//repeat to move second/split filter too
							rowFilterValues.RemoveAt(index);
							rowFilterValues.RemoveAt(index);
						}
						rowFilters.Add(colSpace[0].Trim());
						rowFilters.Add(colSpace[1].Trim());
						if (value.Contains(","))
							value = value.Replace(",", "");
						string[] valueSpace = value.Split(" ", 2);
						rowFilterValues.Add(valueSpace[0].Trim());
						rowFilterValues.Add(valueSpace[1].Trim());
					}
					else
					{
						if (rowFilters.Contains(col))
						{
							int index = rowFilters.FindIndex(a => a == col);
							rowFilters.RemoveAt(index);
							rowFilterValues.RemoveAt(index);
						}
						rowFilters.Add(col);
						rowFilterValues.Add(value);
					}
					http.HttpContext.Session.SetObject(area + "_" + type + DataViewerSessionNames.filterRow, rowFilters);
					http.HttpContext.Session.SetObject(area + "_" + type + DataViewerSessionNames.filterRowValues, rowFilterValues);
				}
			}
			if (defaultFilter || rowFilters == null || rowFilters.Count == 0 || method == "resetFilterRow")
			{
				rowFilterString = "1 = 1";
				if (method == "resetFilterRow")
				{
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.filterRow);
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.filterRowValues);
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
		public static string BuildSortString(string area, string type, string method, string col, string value, string defaultCol, string defaultValue)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			string sortCol = null;
			string sortValue = null;
			string sessionSortCol = http.HttpContext.Session.GetString(area + "_" + type + DataViewerSessionNames.sortColumn);
			string sessionSortValue = http.HttpContext.Session.GetString(area + "_" + type + DataViewerSessionNames.sortColumnValue);
			if (sessionSortCol != null)
				sortCol = sessionSortCol;
			if (sessionSortValue != null)
				sortValue = sessionSortValue;
			string fS_sortCurrentDiv = null;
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
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.sortColumn);
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.sortColumnValue);
				}
				else
				{
					http.HttpContext.Session.SetString(area + "_" + type + DataViewerSessionNames.sortColumn, sortCol);
					http.HttpContext.Session.SetString(area + "_" + type + DataViewerSessionNames.sortColumnValue, sortValue);
				}
			}
			if (sortCol == null || method == "resetSort")
			{
				sortCol = defaultCol;
				sortValue = defaultValue;
				if (method == "resetSort")
				{
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.sortColumn);
					http.HttpContext.Session.Remove(area + "_" + type + DataViewerSessionNames.sortColumnValue);
				}
			}
			fS_sortCurrentDiv = sortCol + " " + sortValue;
			return fS_sortCurrentDiv;
		}
		public static string BuildDisplayString(string area, string type, string method, string col, string value)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			List<string> displayCols = new List<string>();
			List<string> displayValues = new List<string>();
			List<string> sessionCols = http.HttpContext.Session.GetObject<List<string>>(area + "_" + type + "_" + method + DataViewerSessionNames.displayColumns);
			List<string> sessionValues = http.HttpContext.Session.GetObject<List<string>>(area + "_" + type + "_" + method + DataViewerSessionNames.displayValues);
			string displayString = null;
			if (method != "none" && method != "resetSort" && method != "resetFilterRow" && method != "resetFilterColumn")
			{
				if (method == "filterRow" || method == "filterColumn")
				{
					if (sessionCols != null)
					{
						displayCols = sessionCols;
						displayValues = sessionValues;
					}
					if (displayCols.Contains(col))
					{
						int index = displayCols.FindIndex(x => x == col);
						displayCols.RemoveAt(index);
						displayValues.RemoveAt(index);
					}
				}
				displayCols.Add(col);
				displayValues.Add(value);
				for (int i = 0; i < displayCols.Count; i++)
				{
					displayString += StringConverter.Col(displayCols[i]) + "/" + displayValues[i];
					if (i < (displayCols.Count - 1))
						displayString += "<br />";
				}
				if (method == "filterRow" || method == "filterColumn")
				{
					http.HttpContext.Session.SetObject(area + "_" + type + "_" + method + DataViewerSessionNames.displayColumns, displayCols);
					http.HttpContext.Session.SetObject(area + "_" + type + "_" + method + DataViewerSessionNames.displayValues, displayValues);
				}
			}
			else if (method == "resetSort" || method == "resetFilterRow" || method == "resetFilterColumn")
			{
				switch (method)
				{
					case "resetFilterRow":
						method = "filterRow";
						break;
					case "resetFilterColumn":
						method = "filterColumn";
						break;
					default:
						break;
				}
				http.HttpContext.Session.Remove(area + "_" + type + "_" + method + DataViewerSessionNames.displayColumns);
				http.HttpContext.Session.Remove(area + "_" + type + "_" + method + DataViewerSessionNames.displayValues);
				displayString = "None";
			}
			return displayString;
		}
	}
}