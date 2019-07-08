using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MODS.FormsTablesLib
{
    public static class HtmlBuilder
    {
        #region table header
        private static readonly string tHeadOpen = "<thead>";
		private static readonly string tHeadClose = "</thead>";
		private static readonly string headColumnOpen = "<th>";
        private static readonly string headColumnClose = "</th>";
        #endregion

        #region table row
        private static readonly string rowOpen = "<tr>";
        private static readonly string rowClose = "</tr>";
		#endregion

		#region table body
		private static readonly string tBodyOpen = "<tbody>";
        private static readonly string tBodyClose = "</tbody>";
		private static readonly string bodyColumnOpen = "<td>";
		private static readonly string bodyColumnClose = "</td>";
		#endregion

		#region dropdown html
		private static readonly string _dropdownOpen = "<option ";
        private static readonly string _dropdownSelected = "selected=\"selected\" ";
        private static readonly string _dropdownValue = "value=\"";
        private static readonly string _dropdownClose = "\">";
        private static readonly string _dropdownCloseTag = "</option>";
        #endregion

		public static string BuildTable(List<dynamic> rows)
		{
			string tableHtml = null;
			if (rows.Count > 0)
			{
				tableHtml = tHeadOpen + rowOpen;
				foreach (PropertyInfo pI in rows[0].GetType().GetProperties())
				{
					if (!(pI.GetIndexParameters().ToList().Count > 0))
					{
						tableHtml += headColumnOpen + pI.Name.Replace("_", " ") + headColumnClose;
					}
				}
				tableHtml += rowClose + tHeadClose + tBodyOpen;
				foreach (dynamic d in rows)
				{
					tableHtml += rowOpen;
					foreach (PropertyInfo pI in d.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
					{
						if (!(pI.GetIndexParameters().ToList().Count > 0))
						{
							tableHtml += bodyColumnOpen + d.GetType().GetProperty(pI.Name).GetValue(d, null) + bodyColumnClose;
						}
					}
					tableHtml += rowClose;
				}
				tableHtml += tBodyClose;
			}
			return tableHtml;
		}
        //build html table
        public static string BuildTable(List<List<string>> rows)   //call inside table tags --> id etc already applied
        {
            string tableHTML = null;

            for (int i = 0; i < rows.Count; i++)
            {
                if (i == 0)
                {
                    tableHTML += tHeadOpen;                   //<thead>
                    tableHTML += BuildRow(rows[0], "header");   //<tr><th>...</th></tr>
                    tableHTML += tHeadClose;                  //</thead>
                    tableHTML += tBodyOpen;                     //<tbody>
                }
                else
                {
                    tableHTML += BuildRow(rows[i], "body");
                }
            }
            tableHTML += tBodyClose;

            return tableHTML;
        }
        private static string BuildRow(List<string> row, string columnType)
        {
            //columnType = "header" or "body" --> affects opening/closing tags of columns --> passed straight through to BuildColumn function
            string rowHTML = null;
            rowHTML += rowOpen;
            foreach (string s in row)
            {
                rowHTML += BuildColumn(s, columnType);
            }
            rowHTML += rowClose;
            return rowHTML;
        }
        private static string BuildColumn(string value, string columnType)
        {
            string columnHTML = null;
            string startTag = null;
            string endTag = null;
            if (columnType == "header")
            {
                startTag = headColumnOpen;  //<th>
                endTag = headColumnClose;
            }
            else
            {
                startTag = bodyColumnOpen;    //<td>
                endTag = bodyColumnClose;
            }
            columnHTML += startTag;
			columnHTML += value;
            columnHTML += endTag;
            return columnHTML;
        }

        //build html dropdown
        public static string BuildDropdown(List<string> options, string selected = null)
        {
            string dropdownHTML = null;
            for (int i = 0; i < options.Count; i++)
            {
				if (options[i] == "N/A" || options[i] == "Null Placeholder")
				{
					continue;
				}
                dropdownHTML += _dropdownOpen;
                if (options[i] == selected)
                {
                    dropdownHTML += _dropdownSelected;
                }
                dropdownHTML += _dropdownValue + options[i] + _dropdownClose + options[i] + _dropdownCloseTag;
            }
            return dropdownHTML;
        }
    }
}