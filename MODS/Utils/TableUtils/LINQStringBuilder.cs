using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UtilitiesExtensionsLib.Extensions;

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
            string display = null;
            if (sortFilter != null && sortFilter.ToLower().Contains("filter") && !sortFilter.ToLower().Contains("reset"))
            {
                display = Display(siteArea, editUpdate, rows);  //only need to build a new display string if filtering
            }
            return (select, sort, filter, display);
        }
        public static string BuildSelect(List<TableColumn> rows)
        {
            return Select(rows);
        }
        private static string Select(List<TableColumn> rows)
        {
            string select = "new(";
            //loop through all columns in column list and build select string using sql column values and alias/header names
            foreach (TableColumn tC in rows)
            {
                //build query string
                select += tC.SqlColumnName;
                if (tC.HeaderName != null)
                {
                    //remove punctuation from header names to avoid breaking LINQ queries, replace with placeholders
                    tC.HeaderName = tC.HeaderName
                        .Replace(" ", "_")
                        .Replace("(", "oBRK")
                        .Replace(")", "cBRK")
                        .Replace("%", "PCT")
                        .Replace("?", "QST");
                    select += " as " + tC.HeaderName;
                }
                if (tC != rows.Last())
                {
                    select += ", ";
                }
            }
            select += ")";
            return select;
        }
        private static string Sort(string siteArea, string editUpdate, string sortFilter, string column, string[] values,
            string defaultSortCol, string defaultSortValue)
        {
            //init values
            string sortString = null;
            HttpContextAccessor http = new HttpContextAccessor();
            string currentSortColumn = null;
            string currentSortValue = null;

            //get previous values from session
            string previousSortColumn = http.HttpContext.Session.GetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn);
            string previousSortValue = http.HttpContext.Session.GetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue);

            //set previous sort as new if exists
            if (previousSortColumn != null)
            {
                currentSortColumn = previousSortColumn;
                currentSortValue = previousSortValue;
            }

            //if sorting
            if (sortFilter == "sort")
            {
                //set sort column/value as values sent from client (ie chosen by user)
                currentSortColumn = column;
                currentSortValue = values[0];

                //check if column name contains a space or comma and remove it
                string[] sortColSplit = null;
                if (currentSortColumn.Contains(" "))
                {
                    sortColSplit = currentSortColumn.Split(" ");
                    currentSortColumn = sortColSplit[0];
                }
                else if (currentSortColumn.Contains(", "))
                {
                    sortColSplit = currentSortColumn.Split(",");
                    currentSortColumn = sortColSplit[0];
                }

                //store current sort column and value in session for future table building
                http.HttpContext.Session.SetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn, currentSortColumn);
                http.HttpContext.Session.SetString(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue, currentSortValue);
            }

            //if resetting or if there is no sort applied at all
            if (currentSortColumn == null || sortFilter == "resetSort")
            {
                //set sort column and value as the default for this table
                currentSortColumn = defaultSortCol;
                currentSortValue = defaultSortValue;

                //remove previous sort values from session if resetting
                if (sortFilter == "resetSort")
                {
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumn);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.sortColumnValue);
                }
            }

            //build and return sort LINQ query string
            sortString = currentSortColumn + " " + currentSortValue;
            return sortString;
        }
        private static string Filter(string siteArea, string editUpdate, string sortFilter, string column, string[] values)
        {
            //init values
            string filterString = null;
            bool defaultFilter = false; //flag for using default filter (WHERE 1 = 1)
            HttpContextAccessor http = new HttpContextAccessor();
            List<string> currentFilterColumns = new List<string>();
            List<string[]> currentFilterValues = new List<string[]>();  //store values as string arrays such that we can store ranges of values

            //get previous filter values from session
            List<string> previousFilterColumns = http.HttpContext.Session.GetObject<List<string>>(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
            List<string[]> previousFilterValues = http.HttpContext.Session.GetObject<List<string[]>>(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);

            //add previous filters to current filter list (if they exist)
            if (previousFilterColumns != null)
            {
                currentFilterColumns = previousFilterColumns;
                currentFilterValues = previousFilterValues;
            }

            //if filtering by single value/range of values
            if (sortFilter == "filter" || sortFilter == "filterByRange")
            {
                //if filter column is default (if user selected "no filtering" option)
                if (column == "default")
                {
                    //set default filter flag and remove all previous filters
                    defaultFilter = true;
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);
                }
                //otherwise, if filtering by an actual column
                else
                {
                    //check if column contains a space --> corresponds to multiple SQL columns so apply multiple filters
                    //single value columns only
                    if (column.Contains(' '))
                    {
                        //split up column value
                        string[] columnSplit = column.Split(" ");
                        //if a filter has already been applied on this column, remove it so it can be replaced with the new one
                        if (currentFilterColumns.Contains(columnSplit[0]))
                        {
                            int index = currentFilterColumns.FindIndex(a => a == columnSplit[0]);
                            //if column has been split, there will be 2 filters applied, so remove both of them
                            currentFilterColumns.RemoveAt(index);
                            currentFilterColumns.RemoveAt(index);
                            //don't forget to remove values from the value list either
                            currentFilterValues.RemoveAt(index);
                            currentFilterValues.RemoveAt(index);
                        }
                        //finally add split columns to list of filters to be applied
                        for (int i = 0; i < columnSplit.Length; i++)
                        {
                            currentFilterColumns.Add(columnSplit[i].Trim());
                        }

                        //split values and add to the list of filter values
                        string[] valueSplit = values[0].Split(" ", 2);
                        for (int i = 0; i < valueSplit.Length; i++)
                        {
                            if (valueSplit[i].Contains(","))
                            {
                                valueSplit[i] = valueSplit[i].Replace(",", "");
                            }
                            currentFilterValues.Add(new[] { valueSplit[i].Trim() });
                        }
                    }
                    //if column values has no spaces (ie corresponds to only one SQL column)
                    else
                    {
                        //check that a filter has already been applied to this column --> remove it if it has
                        if (currentFilterColumns.Contains(column))
                        {
                            int index = currentFilterColumns.FindIndex(a => a == column);
                            currentFilterColumns.RemoveAt(index);
                            currentFilterValues.RemoveAt(index);
                        }
                        //add column and value to list of filters to be applied
                        currentFilterColumns.Add(column);
                        currentFilterValues.Add(values);
                    }

                    //finally store the new list of filters in the session for the future
                    http.HttpContext.Session.SetObject(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow, currentFilterColumns);
                    http.HttpContext.Session.SetObject(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues, currentFilterValues);
                }
            }

            //if either the default filter has been applied, if no filtering is applied, or if filtering is being reset
            if (defaultFilter || currentFilterColumns == null || currentFilterColumns.Count == 0 || sortFilter == "resetFilter")
            {
                //set default filter string (WHERE 1 = 1)
                filterString = "1 = 1";

                //if resetting filtering, remove filters from session
                if (sortFilter == "resetFilter")
                {
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
                    http.HttpContext.Session.Remove(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);
                }
            }
            //otherwise, if applying value filters
            else
            {
                //loop through filters and build filter string
                for (int i = 0; i < currentFilterColumns.Count; i++)
                {
                    //if value is a date --> convert and add to string
                    string[] dtFormatExact = { "yyyy-MM-dd HH:mm:ss", "dd/MM/yyyy HH:mm:ss" };
                    if (DateTime.TryParseExact(currentFilterValues[i][0], dtFormatExact,
                        new CultureInfo("en-US"), DateTimeStyles.None, out DateTime dt))
                    {
                        filterString += currentFilterColumns[i] + " = Convert.ToDateTime(\"" + dt + "\")";
                    }
                    //otherwise
                    else
                    {
                        //filter by single value
                        if (currentFilterValues[i].Length == 1)
                        {
                            filterString += currentFilterColumns[i] + " = \"" + currentFilterValues[i][0] + "\"";
                        }
                        //filter by range of values
                        else
                        {
                            filterString += currentFilterColumns[i] + " >= \"" + currentFilterValues[i][0] + "\"";
                            filterString += " AND ";
                            filterString += currentFilterColumns[i] + " <= \"" + currentFilterValues[i][1] + "\"";
                        }
                    }
                    if (i < currentFilterColumns.Count - 1)
                        filterString += " AND ";
                }
            }
            //return completed LINQ query string
            return filterString;
        }
        private static string Display(string siteArea, string editUpdate, List<TableColumn> rows)
        {
            //display string only built for filtering, not sorting

            //init values
            string displayString = null;
            HttpContextAccessor http = new HttpContextAccessor();

            //retrieve filter values from session (updated with new values, this function gets called after filter builder fn)
            List<string> columns = http.HttpContext.Session.GetObject<List<string>>(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRow);
            List<string[]> values = http.HttpContext.Session.GetObject<List<string[]>>(siteArea + "_" + editUpdate + DataViewerSessionNames.filterRowValues);

            //build string
            for (int i = 0; i < columns.Count; i++)
            {
                //convert column names using column lists
                for (int j = 0; j < rows.Count; j++)
                {
                    if (rows[j].SqlColumnName.Contains(columns[i]))
                    {
                        if (rows[j].HeaderName != null)
                        {
                            columns[i] = rows[j].HeaderName
                            .Replace("_", " ")
                            .Replace("oBRK", "(")
                            .Replace("cBRK", ")")
                            .Replace("PCT", "%")
                            .Replace("QST", "?");
                        }
                    }
                }

                displayString += columns[i] + "/";
                displayString += values[i][0];
                //range
                if (values[i].Length > 1)
                {
                    displayString += " to " + values[i][1];
                }
                if (i < (columns.Count - 1))
                    displayString += "<br />";
            }

            //return
            return displayString;
        }
    }
}