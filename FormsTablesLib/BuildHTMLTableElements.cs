using System.Collections.Generic;

namespace FormsTablesLib
{
    public static class BuildHTMLTableElements
    {
        public static List<List<string>> Build(List<List<string>> rows, List<(int columnIndex, bool allRows, List<int> rowList, string html)> htmlElements)
        {
            //elements --> int is column index, list of ints is rows it applies to, string is html
            for (int i = 0; i < htmlElements.Count; i++)
            {
                int columnIndex = htmlElements[i].columnIndex;
                bool allRows = htmlElements[i].allRows;
                List<int> rowList = htmlElements[i].rowList;
                string html = htmlElements[i].html;
                for (int j = 0; j < rows.Count; j++)
                {
                    if (allRows || rowList.Contains(j))
                    {
                        string rowHtml = null;
                        if (html.Contains("###INDEX###"))
                        {
                            rowHtml = html.Replace("###INDEX###", j.ToString());
                        }
                        else
                        {
                            rowHtml = html;
                        }
                        rows[j][columnIndex] = rowHtml.Replace("###REPLACE###", rows[j][columnIndex]);
                        if (rows[j][columnIndex].Contains("###REPLACETIT###"))
                        {
                            rows[j][columnIndex] = rows[j][columnIndex].Replace("###REPLACETIT###", rows[j][columnIndex + 1]);
                        }
                    }
                }
            }
            return rows;
        }
    }
}