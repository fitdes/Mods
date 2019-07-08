using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
	public static class ValueToHtml
	{
		public static List<dynamic> ConvertValue(List<dynamic> tableData, List<TableColumn> tableColumns)
		{
			for(int i = 0; i < tableColumns.Count; i++)
			{
				//if tc has html element then replace with value and set as tablecolumn value
				if (tableColumns[i].Html != null)
				{
					string html = tableColumns[i].Html;
					foreach(dynamic d in tableData)
					{ 
						string value = d.GetType().GetProperty(tableColumns[i].HeaderName).GetValue(d, null);
						html = html.Replace("###REPLACE###", value);
						d.GetType().GetProperty(tableColumns[i].HeaderName).SetValue(d, html, null);
					}
				}
			}
			return tableData;
		}
	}
}