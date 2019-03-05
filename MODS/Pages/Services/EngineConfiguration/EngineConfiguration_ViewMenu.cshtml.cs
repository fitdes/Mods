using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Services;

namespace MODS.Pages.Services.EngineConfiguration
{
    public class EngineConfiguration_ViewMenuModel : PageModel
    {
        [BindProperty]
        public ViewmenuSortInputs Sort_Inputs { get; set; }
        [BindProperty]
        public ViewmenuFilterInputs Filter_Inputs { get; set; }

        //generate table displaying all available submitted forms
        public string ViewmenuGenerateTable(List<SqlFilter> filters, SqlSort sort)
        {
            //list columns
            List<SqlColumn> columns = new List<SqlColumn>
            {
                new SqlColumn { Name = "engNumb", Alias = "Engine Number" },
                new SqlColumn { Name = "engDesc", Alias = "Description" },
                new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project" },
                new SqlColumn { Name = "locationType", Alias = "Location" },
                new SqlColumn { Name = "(lastName + ', ' + firstName)", Alias = "Author" },
                new SqlColumn { Name = "userName", Alias = "Username" },
                new SqlColumn { Name = "CONVERT(varchar(19), engUpdated, 120)", Alias = "Date Updated" },
                new SqlColumn { Name = "cylNo", Alias = "Cylinders" },
                new SqlColumn { Name = "capacity", Alias = "Capacity (cm\xB3)" },
                new SqlColumn { Name = "bore", Alias = "Bore (mm)" },
                new SqlColumn { Name = "stroke", Alias = "Stroke (mm)" },
                new SqlColumn { Name = "crankOffset", Alias = "Crank Offset (\xB0)" },
                new SqlColumn { Name = "rodLength", Alias = "Rod Len. (mm)" },
                new SqlColumn { Name = "cr", Alias = "Comp. Ratio" }
            };

            //list table and inner joins to that table
            List<SqlTable> tables = new List<SqlTable>
            {
                new SqlTable { Name = "eng", Alias = "a", InnerJoins = new List<SqlInnerJoin>
                {
                    new SqlInnerJoin { Table = "locationType", AliasA = "a", AliasB = "b", ColumnA = "locationTypeId" },
                    new SqlInnerJoin { Table = "project", AliasA = "a", AliasB = "c", ColumnA = "projectId" },
                    new SqlInnerJoin { Table = "engType", AliasA = "a", AliasB = "d", ColumnA = "engTypeId" },
                    new SqlInnerJoin { Table = "employees", AliasA = "a", AliasB = "e", ColumnA = "employeeId" }
                }}
            };

            //get strings from sql query builder
            SqlQueries sql = new SqlQueries();
            string query = sql.Select(columns) +
                sql.From(tables) +
                sql.Where(filters, "engineconfig_viewfilter") +
                sql.Order(sort, "engineconfig_viewsort");

            using (SqlConnection engineconfig_view_con = new SqlConnection())
            {
                engineconfig_view_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                SqlCommand engineconfig_view_cmd = new SqlCommand(query, engineconfig_view_con);

                //add parameters to query
                if (filters != null)
                {
                    for (int i = 0; i < filters.Count; i++)
                    {
                        if (filters[i].Type != "default")
                        {
                            engineconfig_view_cmd.Parameters.AddWithValue("@" + filters[i].Type, filters[i].Value);
                        }
                    }
                }

                engineconfig_view_con.Open();
                SqlDataReader engineconfig_view_rdr = engineconfig_view_cmd.ExecuteReader();

                //create string of sql data and html elements to make table
                string engineconfig_tablehtml = null;
                int row = 0;
                while (engineconfig_view_rdr.Read())
                {
                    if (row == 0)
                    {
                        engineconfig_tablehtml += "<thead>";
                        engineconfig_tablehtml += "<tr>";
                        for (int i = 0; i < engineconfig_view_rdr.FieldCount; i++)
                        {
                            engineconfig_tablehtml += "<th>";
                            engineconfig_tablehtml += engineconfig_view_rdr.GetName(i);
                            engineconfig_tablehtml += "</th>";
                        }
                        engineconfig_tablehtml += "</tr>";
                        engineconfig_tablehtml += "</thead>";
                        engineconfig_tablehtml += "<tbody>";
                    }
                    row++;
                    engineconfig_tablehtml += "<tr>";
                    for (int i = 0; i < engineconfig_view_rdr.FieldCount; i++)
                    {
                        engineconfig_tablehtml += "<td>";
                        engineconfig_tablehtml += engineconfig_view_rdr.GetValue(i);
                        engineconfig_tablehtml += "</td>";
                    }
                    engineconfig_tablehtml += "</tr>";
                }
                engineconfig_tablehtml += "</tbody>";
                //close sql connection
                engineconfig_view_rdr.Close();
                engineconfig_view_con.Close();

                return engineconfig_tablehtml;
            }
        }
        //create query string and string to display current filters to user --> add extra cases for concatenated values
        public List<SqlFilter> ViewmenuFilter()
        {
            string filter_display = HttpContext.Session.GetString("engineconfig_viewmenu_filterdisplay");
            List<SqlFilter> filters = new List<SqlFilter>();
            if (HttpContext.Session.GetObject<List<SqlFilter>>("engineconfig_viewmenu_filters") != null)
            {
                filters = HttpContext.Session.GetObject<List<SqlFilter>>("engineconfig_viewmenu_filters");
            }
            string new_filter_type = Filter_Inputs.Type;
            string new_filter_value = null;
            if (Filter_Inputs.DropDownValue != null)
            {
                new_filter_value = Filter_Inputs.DropDownValue.ToString().Replace(",", "");
            }

            switch (new_filter_type)
            {
                case "default": //"no filtering" option
                    filters.Add(new SqlFilter { Type = "default", Value = "" });
                    filter_display = "";
                    break;
                case "lastName":
                    //turn filter string into first and last name
                    string[] name = new_filter_value.Split(" ");
                    string firstname = name[1].Trim();
                    string lastname = name[0];
                    //assign firstname to array
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "lastName", Value = lastname },
                        new SqlFilter { Type = "firstName", Value = firstname }
                    });
                    if (string.IsNullOrEmpty(filter_display))
                    {
                        filter_display = ConvertString(new_filter_type) + "/" + lastname + ", " + firstname;
                    }
                    else
                    {
                        filter_display += "<br>" + ConvertString(new_filter_type) + "/" + lastname + ", " + firstname;
                    }
                    break;
                case "projectCode":
                    string[] project = new_filter_value.Split(" ");
                    string engType = project[1].Trim();
                    string code = project[0];
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "engineType", Value = engType },
                        new SqlFilter { Type = "projectCode", Value = code }
                    });
                    if (string.IsNullOrEmpty(filter_display))
                    {
                        filter_display = ConvertString(new_filter_type) + "/" + code + " " + engType;
                    }
                    else
                    {
                        filter_display += "<br>" + ConvertString(new_filter_type) + "/" + code + " " + engType;
                    }
                    break;
                default:
                    filters.Add(new SqlFilter { Type = new_filter_type, Value = new_filter_value });
                    if (string.IsNullOrEmpty(filter_display))
                    {
                        filter_display = ConvertString(new_filter_type) + "/" + new_filter_value;
                    }
                    else
                    {
                        filter_display += "<br>" + ConvertString(new_filter_type) + "/" + new_filter_value;
                    }
                    break;
            }
            //save filter data to session again
            HttpContext.Session.SetObject("engineconfig_viewmenu_filters", filters);
            HttpContext.Session.SetString("engineconfig_viewmenu_filterdisplay", filter_display);

            return (filters);
        }
        public SqlSort ViewmenuSort()
        {
            string sort_display = HttpContext.Session.GetString("engineconfig_viewmenu_sortdisplay");
            SqlSort sort = new SqlSort { Type = Sort_Inputs.Type, Order = Sort_Inputs.Order };

            if (Sort_Inputs.Type == "default")
            {
                sort_display = "";
            }
            else
            {
                sort_display = ConvertString(Sort_Inputs.Type) + "/" + Sort_Inputs.Order;
            }

            HttpContext.Session.SetObject("engineconfig_viewmenu_sorts", sort);
            HttpContext.Session.SetString("engineconfig_viewmenu_sortdisplay", sort_display);

            return (sort);
        }
        public string ConvertString(string input_string)
        {
            string return_string = "";
            switch (input_string)
            {
                case "engNumb":
                    return_string = "Engine Number";
                    break;
                case "engDesc":
                    return_string = "Description";
                    break;
                case "projectCode":
                    return_string = "Project";
                    break;
                case "locationType":
                    return_string = "Location";
                    break;
                case "lastName":
                    return_string = "Author";
                    break;
                case "engUpdated":
                    return_string = "Date Updated";
                    break;
                case "engType":
                    return_string = "Engine Type";
                    break;
                case "capacity":
                    return_string = "Capacity (cm\xB3)";
                    break;
                case "cylNo":
                    return_string = "Cylinders";
                    break;
                case "bore":
                    return_string = "Bore (mm)";
                    break;
                case "stroke":
                    return_string = "Stroke (mm)";
                    break;
                case "crankOffset":
                    return_string = "Crank Offset (\xB0)";
                    break;
                case "rodLength":
                    return_string = "Rod Length (mm)";
                    break;
                case "cr":
                    return_string = "Compression Ratio";
                    break;
                default:
                    return_string = input_string;
                    break;
            }
            return return_string;
        }
        public IActionResult OnPostFilter()
        {
            HttpContext.Session.SetBoolean("engineconfig_viewmenu_filter", true);
            return Page();
        }
        public IActionResult OnPostFilterReset()
        {
            ClearSession ss = new ClearSession();
            ss.Table("engineconfig_viewfilter");
            return Page();
        }
        public IActionResult OnPostSort()
        {
            HttpContext.Session.SetBoolean("engineconfig_viewmenu_sort", true);
            return Page();
        }
        public IActionResult OnPostSortReset()
        {
            ClearSession ss = new ClearSession();
            ss.Table("engineconfig_viewsort");
            return Page();
        }
    }
    public class ViewmenuSortInputs
    {
        //class to bind filter and sort inputs to server-side
        public string Type { get; set; }

        public string Order { get; set; }
    }
    public class ViewmenuFilterInputs
    {
        public string Type { get; set; }

        public string DropDownValue { get; set; }
    }
}