using System.Collections.Generic;

namespace FormsTablesLib
{
    public static class BuildHTMLTableElements
    {
        public static List<List<string>> Build(List<List<string>> rows, int columnIndex, string html)
        {
			//for each row ...
			for (int j = 0; j < rows.Count; j++)
            {
				//init html string
                string rowHtml = null;

				//replace index (row no)
                if (html.Contains("###INDEX###"))
                {
                    rowHtml = html.Replace("###INDEX###", j.ToString());
                }
                else
                {
                    rowHtml = html;
                }

				//column no
                rows[j][columnIndex] = rowHtml.Replace("###REPLACE###", rows[j][columnIndex]);

				//title
                if (rows[j][columnIndex].Contains("###REPLACETIT###"))
                {
                    rows[j][columnIndex] = rows[j][columnIndex].Replace("###REPLACETIT###", rows[j][columnIndex + 1]);
                }
            }
            return rows;
        }
    }
}