using System;
using System.Collections.Generic;

namespace FormsTablesLib
{
	public static class BuildHTMLTableElements
	{
		public static List<List<string>> Build(List<List<string>> rows, List<List<string>> htmlElements)
		{
			for (int i = 0; i < htmlElements.Count; i++)
			{
				int index = Convert.ToInt32(htmlElements[i][0]);    //index is first element, value is second
				string html = htmlElements[i][1];
				for (int j = 0; j < rows.Count; j++)
				{
					if (html.Contains("###INDEX###"))
						html = html.Replace("###INDEX###", j.ToString());
					rows[j][index] = html.Replace("###REPLACE###", rows[j][index]);
				}
			}
			return rows;
		}
	}
}