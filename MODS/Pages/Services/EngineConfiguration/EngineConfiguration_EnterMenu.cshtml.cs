using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Services;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfiguration_EnterMenuModel : PageModel
    {
        //bind client-side user inputs to server-side variables using model binding
        [BindProperty]
        public EntermenuFilterInputs Update_Filter { get; set; }
        [BindProperty]
        public EntermenuFilterInputs Edit_Filter { get; set; }

        //on pressing "create new form" button
        public IActionResult OnPostCreate()
        {
            //set formtype to new
            return new RedirectResult("/Services/EngineConfiguration/EngineConfigurationForm/new/0");
        }
        //create table displaying previously saved forms ready to be updated
        public string EntermenuGenerateTable(string tableType, List<SqlFilter> filters)
        {
            List<SqlColumn> columns = new List<SqlColumn>();  //list of columns --> custom data type defined in SqlQueries.cs
            List<SqlTable> tables = new List<SqlTable>();

            //create lists of columns, tables and joins for queries
            switch (tableType)
            {
                case "Update":
                    columns.AddRange(new List<SqlColumn>
                    {
                        new SqlColumn { Name = "engId", Alias = "Link"},
                        new SqlColumn { Name = "engNumb", Alias = "Engine Number"},
                        new SqlColumn { Name = "engDesc", Alias = "Description"},
                        new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project"}
                    });
                    tables.Add(new SqlTable
                    {
                        Name = "eng",
                        Alias = "a",
                        InnerJoins = new List<SqlInnerJoin>
                    {
                        new SqlInnerJoin { Table = "project", AliasA = "a", AliasB = "b", ColumnA = "projectId" }
                    }
                    });
                    break;
                case "Edit":
                    columns.AddRange(new List<SqlColumn>
                    {
                        new SqlColumn { Name = "engId", Alias = "Link" },
                        new SqlColumn { Name = "engNumb", Alias = "Engine Number" },
                        new SqlColumn { Name = "engDesc", Alias = "Description" },
                        new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project" },
                        new SqlColumn { Name = "locationType", Alias = "Location" },
                        new SqlColumn { Name = "(lastName + ', ' + firstName)", Alias = "Author" },
                        new SqlColumn { Name = "userName", Alias = "Username" },
                        new SqlColumn { Name = "CONVERT(varchar(19), engUpdated, 120)", Alias = "Date Updated" }
                    });
                    tables.Add(new SqlTable
                    {
                        Name = "eng",
                        Alias = "a",
                        InnerJoins = new List<SqlInnerJoin>
                    {
                        new SqlInnerJoin { Table = "project", AliasA = "a", AliasB = "b", ColumnA = "projectId" },
                        new SqlInnerJoin { Table = "locationType", AliasA = "a", AliasB = "c", ColumnA = "locationTypeId" },
                        new SqlInnerJoin { Table = "employees", AliasA = "a", AliasB = "d", ColumnA = "employeeId" }
                    }
                    });
                    break;
                default:
                    return "";
            }
			List<SqlSort> sorts = new List<SqlSort>
			{
				new SqlSort { Type = "engNumb", Order = "ASC" }
			};

            //create sql string
            //instantiate sql queries class (from MODS.Services)
            SqlQueries sql = new SqlQueries();
            string query = sql.Select(columns) +
                sql.From(tables) +
                sql.Where(filters, "engineconfig_" + tableType.ToLower() + "filter") +
                sql.Order(sorts, "engineconfig_" + tableType.ToLower() + "sort");

            using (SqlConnection engineConfigEnterMenuCon = new SqlConnection())
            {
				sql.Connect(engineConfigEnterMenuCon);
				List<TableRow> tableRows = sql.ExecuteTable(engineConfigEnterMenuCon, query, columns, filters);
				//now edit rows/columns as necessary before passing to function
				string tableTypeShort = (tableType == "Update") ? "upd" : "edt";
				for (int i = 1; i < tableRows.Count; i++)
				{
					//change first column to links (not first row)
					tableRows[i].Columns[0].Link_Href = "/Services/EngineConfiguration/EngineConfigurationForm/" +
						tableTypeShort + "/" + tableRows[i].Columns[0].Value;
					tableRows[i].Columns[0].Value = tableType;
					tableRows[i].Columns[0].Class = "tablelink";
				}
				HtmlBuilder html = new HtmlBuilder();
				string engineconfig_tablehtml = html.BuildTable(tableRows);

                return engineconfig_tablehtml;
            }
        }
        public List<SqlFilter> EntermenuFilter(string tabletype)
        {
            List<SqlFilter> filters = new List<SqlFilter>();
            string new_filter_type = null;
            string new_filter_value = null;
            string filter_display = null;
            string type_lowercase = tabletype.ToLower();
            object obj = null;

            switch (tabletype)
            {
                case "Update":
                    obj = Update_Filter;
                    break;
                case "Edit":
                    obj = Edit_Filter;
                    break;
            }
            new_filter_type = obj.GetType().GetProperty("Type").GetValue(obj, null).ToString();
            if (obj.GetType().GetProperty("DropDownValue").GetValue(obj, null) != null)
            {
                new_filter_value = obj.GetType().GetProperty("DropDownValue").GetValue(obj, null).ToString().Replace(",", "");
            }
            filter_display = HttpContext.Session.GetString("engineconfig_entermenu_" + type_lowercase + "filterdisplay");
            if (HttpContext.Session.GetObject<List<SqlFilter>>("engineconfig_entermenu_" + type_lowercase + "filters") != null)
            {
                filters = HttpContext.Session.GetObject<List<SqlFilter>>("engineconfig_entermenu_" + type_lowercase + "filters");
            }

            //create query string
            switch (new_filter_type)
            {
                case "default":
                    filters.Add(new SqlFilter { Type = "default", Value = "" });
                    filter_display = "";
                    break;
                case "lastName":
                    string[] name = new_filter_value.Split(" ");
                    string firstname = name[1].Trim();
                    string lastname = name[0];
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "lastName", Value = lastname },
                        new SqlFilter { Type = "firstName", Value = firstname }
                    });
                    if (string.IsNullOrEmpty(filter_display))
                    {
                        filter_display += ConvertString(new_filter_type) + "/" + lastname + ", " + firstname;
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
                        filter_display += ConvertString(new_filter_type) + "/" + code + " " + engType;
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
                        filter_display += ConvertString(new_filter_type) + "/" + new_filter_value;
                    }
                    else
                    {
                        filter_display += "<br>" + ConvertString(new_filter_type) + "/" + new_filter_value;
                    }
                    break;
            }
            //save query string to session
            HttpContext.Session.SetObject("engineconfig_entermenu_" + type_lowercase + "filters", filters);
            HttpContext.Session.SetString("engineconfig_entermenu_" + type_lowercase + "filterdisplay", filter_display);

            return (filters);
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
        public IActionResult OnPostUpdateFilter()
        {
            HttpContext.Session.SetBoolean("engineconfig_entermenu_updatefilter", true);
            return Page();
        }
        public IActionResult OnPostUpdateFilterReset()
        {
            HttpContext.Session.SetBoolean("engineconfig_entermenu_updatefilter_reset", true);
            ClearSession ss = new ClearSession();
            ss.Table("engineconfig_updatefilter");
            return Page();
        }
        public IActionResult OnPostEditFilter()
        {
            HttpContext.Session.SetBoolean("engineconfig_entermenu_editfilter", true);
            return Page();
        }
        public IActionResult OnPostEditFilterReset()
        {
            HttpContext.Session.SetBoolean("engineconfig_entermenu_editfilter_reset", true);
            ClearSession ss = new ClearSession();
            ss.Table("engineconfig_editfilter");
            return Page();
        }
    }
    public class EntermenuFilterInputs
    {
        public string Type { get; set; }

        public string DropDownValue { get; set; }
    }
}