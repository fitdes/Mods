using Microsoft.AspNetCore.Http;
using MODS.Tools;
using System.Collections.Generic;
using System.ComponentModel;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Utils.FormTableUtils
{
	public class FilterTable
	{
		public List<SqlFilter> EngineConfig(FilterInput newFilter, string page, string table = null)
		{
			//update session names

			List<SqlFilter> filters = new List<SqlFilter>();
			string sessionName = null;
			string filterString = null;		//string used to tell user what filters are applied

			//get current table filters from session storage
			HttpContextAccessor access = new HttpContextAccessor();
			switch (page)	//replace page and section with session name as param
			{
				case "enterMenu":
					switch (table)
					{
						case "update":
							sessionName = "engineConfig_enterMenuUpdate";
							break;
						case "edit":
							sessionName = "engineConfig_enterMenuEdit";
							break;
						default:
							return filters; //return empty list
					}
					break;
				case "viewMenu":
					sessionName = "engineConfig_viewMenu";
					break;
				default:
					return filters;
			}
			if (access.HttpContext.Session.GetObject<List<SqlFilter>>(sessionName + "Filters") != null)
			{
				filters = access.HttpContext.Session.GetObject<List<SqlFilter>>(sessionName + "Filters");
			}
			filterString = access.HttpContext.Session.GetString(sessionName + "FilterString");

			//get new filter type and value
			string newFilterType = newFilter.Type;
			string newFilterValue = newFilter.Value;
			if (newFilterValue != null)
			{
				newFilterValue.Replace(",", "");
			}

			//instantiate StringConverter class
			StringConverter sc = new StringConverter();

			//now add new filter(s) to list, and to filter display string
			switch (newFilterType)
			{
				case "default": //no filtering --> if sql query building functions get a filter where filterType = default, they do not apply any filtering
					filters.Add(new SqlFilter { Type = "default", Value = "" });
					filterString = "";
					break;
				case "lastName":
					//turn filter string into first and last name
					string[] name = newFilterValue.Split(" ");
					string firstName = name[1].Trim();
					string lastName = name[0];
					//assign firstname to array
					filters.AddRange(new List<SqlFilter>
					{
						new SqlFilter { Type = "lastName", Join = "e", Value = lastName },
						new SqlFilter { Type = "firstName", Join = "e", Value = firstName }
					});
					if (string.IsNullOrEmpty(filterString))
					{
						//filterString = sc.EngineConfig(newFilterType) + "/" + lastName + ", " + firstName;
					}
					else
					{
						//filterString += "<br>" + sc.EngineConfig(newFilterType) + "/" + lastName + ", " + firstName;
					}
					break;
				case "projectCode":
					string[] project = newFilterValue.Split(" ");
					string engType = project[1].Trim();
					string code = project[0];
					filters.AddRange(new List<SqlFilter>
					{
						new SqlFilter { Type = "engineType", Join = "c", Value = engType },
						new SqlFilter { Type = "projectCode", Join = "c", Value = code }
					});
					if (string.IsNullOrEmpty(filterString))
					{
						//filterString = sc.EngineConfig(newFilterType) + "/" + code + " " + engType;
					}
					else
					{
						//filterString += "<br>" + sc.EngineConfig(newFilterType) + "/" + code + " " + engType;
					}
					break;
				default:
					filters.Add(new SqlFilter { Type = newFilterType, Value = newFilterValue });
					if (string.IsNullOrEmpty(filterString))
					{
						//filterString = sc.EngineConfig(newFilterType) + "/" + newFilterValue;
					}
					else
					{
						//filterString += "<br>" + sc.EngineConfig(newFilterType) + "/" + newFilterValue;
					}
					break;
			}

			//finally store values in session
			access.HttpContext.Session.SetObject(sessionName + "Filters", filters);
			access.HttpContext.Session.SetString(sessionName + "FilterString", filterString);

			return filters;
		}
	}
	public class FilterInput
	{
		public string Type { get; set; }

		public string Value { get; set; }
	}
}