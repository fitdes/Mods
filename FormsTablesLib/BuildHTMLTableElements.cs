using System;
using System.Collections.Generic;

namespace FormsTablesLib
{
	public static class BuildHTMLTableElements
	{
		public static List<List<string>> Build(List<List<string>> rows, List<List<string>> htmlElements)
		{
			foreach (List<string> htmlElement in htmlElements)
			{
				int index = Convert.ToInt32(htmlElement[0]);    //index is first element, value is second
				string html = htmlElement[1];
				foreach(List<string> row in rows)
				{
					row[index] = html.Replace("###REPLACE###", row[index]);
				}
			}
			return rows;
		}
	}
}