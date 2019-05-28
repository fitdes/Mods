using System.Collections.Generic;
using System.Reflection;

namespace UtilitiesExtensionsLib.Utilities
{
	public static class DynamicListToStringList
	{
		public static List<List<string>> Convert(List<dynamic> valueList, List<string> includeList)
		{
			List<List<string>> rows = new List<List<string>>();
			foreach (dynamic d in valueList)
			{
				List<string> row = new List<string>();
				foreach (PropertyInfo p in d.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
				{
					if (includeList.Contains(p.Name))
					{
						if (d.GetType().GetProperty(p.Name).PropertyType == typeof(decimal?))
						{
							if (d.GetType().GetProperty(p.Name).GetValue(d, null) == null)
							{
								d.GetType().GetProperty(p.Name).SetValue(d, default(decimal));
							}
						}
						else if (d.GetType().GetProperty(p.Name).PropertyType == typeof(string))
						{
							if (d.GetType().GetProperty(p.Name).GetValue(d, null) == null)
							{
								d.GetType().GetProperty(p.Name).SetValue(d, "");
							}
						}
						row.Add(d.GetType().GetProperty(p.Name).GetValue(d, null).ToString());
					}	
				}
				rows.Add(row);
			}
			return rows;
		}
	}
}