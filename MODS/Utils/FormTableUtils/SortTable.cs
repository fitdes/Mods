using Microsoft.AspNetCore.Http;
using MODS.Tools;
using System.Collections.Generic;
using System.ComponentModel;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Utils.FormTableUtils
{
	public class SortTable
	{
		public List<SqlSort> EngineConfig(SortInput newSort, string page, string table = null)
		{
			//set new filter
			List<SqlSort> sort = new List<SqlSort>
			{
				new SqlSort { Type = newSort.Type, Order = newSort.Order }
			};
			//set string to display sort to user
			string sortString = null;
			StringConverter sc = new StringConverter();
			if (newSort.Type == "default")
			{
				sortString = "";
			}
			else
			{
				//sortString = sc.EngineConfig(newSort.Type) + "/" + newSort.Order;
			}
			//get session storage name	
			string sessionName = null;
			switch (page)
			{
				case "viewMenu":
					sessionName = "engineConfig_viewMenu";
					break;
			}
			//store in session
			HttpContextAccessor access = new HttpContextAccessor();
			access.HttpContext.Session.SetObject(sessionName + "Sorts", sort);
			access.HttpContext.Session.SetString(sessionName + "SortString", sortString);

			//return
			return sort;
		}
	}
	public class SortInput
	{
		public string Type { get; set; }

		public string Order { get; set; }
	}
}