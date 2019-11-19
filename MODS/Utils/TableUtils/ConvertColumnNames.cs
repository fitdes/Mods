using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.TableUtils
{
    public static class ConvertColumnNames
    {
        //can just copy values and header names from column lists
        public static string Convert(List<TableColumn> columns, string headerName)
        {
            //get column name from list using header name (use string replace to match values)
            if (headerName != null)
            {
                string columnName = columns
                    .Where(x => x.HeaderName == headerName
                        .Replace(" ", "_")
                        .Replace("(", "oBRK")
                        .Replace(")", "cBRK")
                        .Replace("%", "PCT")
                        .Replace("?", "QST"))
                    .Select(x => x.SqlColumnName
                        .Replace("+", "")
                        .Replace("(", "")
                        .Replace(")", ""))
                    .FirstOrDefault();

                if (columnName == null)
                {
                    //columns with no specific column name as header name is the same
                    columnName = headerName;
                }

                //remove string text
                var wLoop = 1;
                while (columnName.Contains("\"") && wLoop == 1)
                {
                    int index1 = columnName.IndexOf("\"");
                    int index2 = columnName.IndexOf("\"", index1 + 1);
                    //exception caused by excessing count value when sorting by column with links in values
                    try
                    {
                        columnName = columnName.Remove(index1, index2 + 2 - index1).Trim();
                    }
                    catch (Exception)
                    {
                        wLoop = 0;
                    }
                }
                //remove double spaces
                while (columnName.Contains("  "))
                {
                    columnName = columnName.Replace("  ", " ");
                }
                return columnName;
            }
            else
            {
                return null;
            }
        }
    }
}
