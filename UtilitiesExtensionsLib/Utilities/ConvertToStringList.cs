using System.Collections.Generic;
using System.Reflection;

namespace UtilitiesExtensionsLib.Utilities
{
	public static class ConvertToStringList
	{
		public static List<List<string>> Convert<T>(List<T> valueList, List<string> includeList)
		{
			List<List<string>> rows = new List<List<string>>();
			//add values
			foreach (T item in valueList)
			{
				List<string> row = new List<string>();
				foreach (PropertyInfo prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
				{
					if (includeList.Contains(prop.Name))
					{
						row.Add(item.GetType().GetProperty(prop.Name).GetValue(item, null).ToString());
					}
				}
				rows.Add(row);
			}
			return rows;
		}
	}
}