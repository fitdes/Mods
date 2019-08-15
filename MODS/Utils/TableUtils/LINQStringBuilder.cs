using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.TableUtils
{
    public static class LINQStringBuilder
    {
        public static (string, string, string, string) BuildAll(List<TableColumn> rows, string siteArea, string editUpdate, string sortFilter,
            string column, string[] values, string defaultSortColumn, string defaultSortValue)
        {
            string select = Select(rows);
            string sort = Sort(siteArea, editUpdate, sortFilter, column, values, defaultSortColumn, defaultSortValue);
            string filter = Filter(siteArea, editUpdate, sortFilter, column, values);
            string display = Display(siteArea, editUpdate, sortFilter, column, values);
            return (select, sort, filter, display);
        }
        private static string Select(List<TableColumn> rows)
        {
            string select = "new(";
            foreach (TableColumn t in rows)
            {
                select += t.SqlColumnName;
                if (t.HeaderName != null)
                    select += " as " + t.HeaderName;
                if (t != rows.Last())
                    select += ", ";
            }
            select += ")";
            return select;
        }
        private static string Sort(string siteArea, string editUpdate, string sortFilter, string column, string[] values,
            string defaultSortCol, string defaultSortValue)
        {
            HttpContextAccessor http = new HttpContextAccessor();
            string sortCol = null;
            string sortValue = null;
            string sessionSortCol = http.HttpContext.Session.GetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn);
            string sessionSortValue = http.HttpContext.Session.GetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue);
            if (sessionSortCol != null)
                sortCol = sessionSortCol;
            if (sessionSortValue != null)
                sortValue = sessionSortValue;
            string sortString = null;
            if (sortFilter == "sort")
            {
                sortCol = column;
                sortValue = values[0];
                if (sortCol.Contains(" "))
                {
                    string[] sortColSpace = sortCol.Split(" ");
					sortCol = sortColSpace[0];
                }
                else if (sortCol.Contains(", "))
                {
                    string[] sortColComma = sortCol.Split(",");
					sortCol = sortColComma[0];
                }
                if (sortCol == "default")
                {
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue);
                }
                else
                {
                    http.HttpContext.Session.SetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn, sortCol);
                    http.HttpContext.Session.SetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue, sortValue);
                }
            }
            if (sortCol == null || sortFilter == "resetSort")
            {
                sortCol = defaultSortCol;
                sortValue = defaultSortValue;
                if (sortFilter == "resetSort")
                {
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue);
                }
            }
            sortString = sortCol + " " + sortValue;
            return sortString;
        }
        private static string Filter(string siteArea, string editUpdate, string sortFilter, string column, string[] values)
        {
            HttpContextAccessor http = new HttpContextAccessor();
            List<string> rowFilters = new List<string>();
            List<string> sessionRowFilters = http.HttpContext.Session.GetObject<List<string>>(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
            List<string> rowFilterValues = new List<string>();
            List<string> sessionRowFilterValues = http.HttpContext.Session.GetObject<List<string>>(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);
            if (sessionRowFilters != null)
                rowFilters = sessionRowFilters;
            if (sessionRowFilterValues != null)
                rowFilterValues = sessionRowFilterValues;
            string rowFilterString = null;
            bool defaultFilter = false;
            if (sortFilter == "filter")
            {
                if (column == "default")
                {
                    defaultFilter = true;
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);
                }
                else
                {
                    if (column.Contains(' '))
                    {
                        //ADD MORE TOM
                        string[] colSpace = column.Split(" ");
                        if (rowFilters.Contains(colSpace[0]))
                        {
                            int index = rowFilters.FindIndex(a => a == colSpace[0]);
                            rowFilters.RemoveAt(index);
                            rowFilters.RemoveAt(index); //repeat to move second/split filter too
                            rowFilterValues.RemoveAt(index);
                            rowFilterValues.RemoveAt(index);
                        }
                        for (int i = 0; i < colSpace.Length; i++)
                        {
                            rowFilters.Add(colSpace[i].Trim());
                        }
                        if (values.Contains(","))
                            values[0] = values[0].Replace(",", "");
                        string[] valueSpace = values[0].Split(" ", 2);
                        rowFilterValues.Add(valueSpace[0].Trim());
                        rowFilterValues.Add(valueSpace[1].Trim());
                    }
                    else
                    {
                        if (rowFilters.Contains(column))
                        {
                            int index = rowFilters.FindIndex(a => a == column);
                            rowFilters.RemoveAt(index);
                            rowFilterValues.RemoveAt(index);
                        }
                        rowFilters.Add(column);
                        rowFilterValues.Add(values[0]);
                    }
                    http.HttpContext.Session.SetObject(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow, rowFilters);
                    http.HttpContext.Session.SetObject(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues, rowFilterValues);
                }
            }
			else if (sortFilter == "filterByRange")
			{
				//"WHERE column BETWEEN value1 AND value2"
				//or "WHERE column < value1 AND column > value2"
				//https://stackoverflow.com/questions/18824823/greater-than-and-less-than-equals-to-in-sql
			}
			if (defaultFilter || rowFilters == null || rowFilters.Count == 0 || sortFilter == "resetFilter")
            {
                rowFilterString = "1 = 1";
                if (sortFilter == "resetFilter")
                {
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);
                }
            }
            else
            {
                for (int i = 0; i < rowFilters.Count; i++)
                {
                    //test if content is correct format before trying to convert
                    string[] dtFormatExact = { "yyyy-MM-dd HH:mm:ss", "dd/MM/yyyy HH:mm:ss" };
                    if (DateTime.TryParseExact(rowFilterValues[i], dtFormatExact,
                        new CultureInfo("en-US"), DateTimeStyles.None, out DateTime dt))
                    {
                        rowFilterString += rowFilters[i] + " = Convert.ToDateTime(\"" + dt + "\")";
                    }
                    else
                    {
                        rowFilterString += rowFilters[i] + " = \"" + rowFilterValues[i] + "\"";
                    }
                    if (i < rowFilters.Count - 1)
                        rowFilterString += " AND ";
                }
            }
            return rowFilterString;
        }
        private static string Display(string siteArea, string editUpdate, string sortFilter, string column, string[] values)
        {
            HttpContextAccessor http = new HttpContextAccessor();
            List<string> displayCols = new List<string>();
            List<string> displayValues = new List<string>();
            List<string> sessionCols = http.HttpContext.Session.GetObject<List<string>>(siteArea + "_" + editUpdate + "_" + sortFilter + DataViewerSessionNames.displayColumns);
            List<string> sessionValues = http.HttpContext.Session.GetObject<List<string>>(siteArea + "_" + editUpdate + "_" + sortFilter + DataViewerSessionNames.displayValues);
            string displayString = null;
            if (sortFilter != "none" && sortFilter != "resetSort" && sortFilter != "resetFilter")
            {
                if (sortFilter == "filter")
                {
                    if (sessionCols != null)
                    {
                        displayCols = sessionCols;
                        displayValues = sessionValues;
                    }
                    if (displayCols.Contains(column))
                    {
                        int index = displayCols.FindIndex(x => x == column);
                        displayCols.RemoveAt(index);
                        displayValues.RemoveAt(index);
                    }
                }
                displayCols.Add(column);
				if (values != null)
					displayValues.Add(values[0]);
				else
					displayValues.Add(null);
                for (int i = 0; i < displayCols.Count; i++)
                {
                    displayString += StringConverter.Col(displayCols[i]) + "/" + displayValues[i];
                    if (i < (displayCols.Count - 1))
                        displayString += "<br />";
                }
                if (sortFilter == "filter")
                {
                    http.HttpContext.Session.SetObject(siteArea + "_" + editUpdate + "_" + sortFilter + DataViewerSessionNames.displayColumns, displayCols);
                    http.HttpContext.Session.SetObject(siteArea + "_" + editUpdate + "_" + sortFilter + DataViewerSessionNames.displayValues, displayValues);
                }
            }
            else if (sortFilter == "resetSort" || sortFilter == "resetFilter")
            {
                if (sortFilter == "resetFilter")
                    sortFilter = "filter";
                http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + "_" + sortFilter + DataViewerSessionNames.displayColumns);
                http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + "_" + sortFilter + DataViewerSessionNames.displayValues);
                displayString = "None";
            }
            return displayString;
        }
    }
}