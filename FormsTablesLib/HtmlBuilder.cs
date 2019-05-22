using System.Collections.Generic;

namespace MODS.FormsTablesLib
{
    public static class HtmlBuilder
    {
        #region generic html strings
        private static readonly string _closeTag = ">";
        private static readonly string _close = "\" ";
        private static readonly string _class = "class=\"";
        private static readonly string _classParam = "{0}";
        private static readonly string _id = "id=\"";
        private static readonly string _idParam = "{1}";
        #endregion

        #region table header html
        private static readonly string _headerOpen = "<thead>";
        private static readonly string _headerColOpen = "<th>";
        private static readonly string _headerColClose = "</th>";
        private static readonly string _headerClose = "</thead>";
        #endregion

        #region table cell content html
        private static readonly string _rowOpen = "<tr>";
        private static readonly string _bodyColOpen = "<td>";
        private static readonly string _bodyColClose = "</td>";
        private static readonly string _rowClose = "</tr>";
        #endregion

        #region input html
        private static readonly string _inputOpen = "<input ";
        private static readonly string _inputType = "type=\"";
        private static readonly string _inputName = "name=\"";
        private static readonly string _inputValue = "value=\"";
        private static readonly string _inputSize = "size=\"";
        private static readonly string _inputClose = " />";
        #endregion

        #region link html
        private static readonly string _linkOpen = "<a ";
        private static readonly string _linkHref = "href =\"";
        private static readonly string _linkClose = "</a>";
        #endregion

        #region table body strings
        private static readonly string _bodyOpen = "<tbody>";
        private static readonly string _bodyClose = "</tbody>";
        #endregion

        #region dropdown html
        private static readonly string _dropdownOpen = "<option ";
        private static readonly string _dropdownSelected = "selected=\"selected\" ";
        private static readonly string _dropdownValue = "value=\"";
        private static readonly string _dropdownClose = "\">";
        private static readonly string _dropdownCloseTag = "</option>";
        #endregion

        //build html table
        public static string BuildTable(List<List<string>> rows, int inputWidth = 10)   //call inside table tags --> id etc already applied
        {
            string tableHTML = null;

            for (int i = 0; i < rows.Count; i++)
            {
                if (i == 0)
                {
                    tableHTML += _headerOpen;                   //<thead>
                    tableHTML += BuildRow(rows[0], "header", inputWidth);   //<tr><th>...</th></tr>
                    tableHTML += _headerClose;                  //</thead>
                    tableHTML += _bodyOpen;                     //<tbody>
                }
                else
                {
                    tableHTML += BuildRow(rows[i], "body", inputWidth);
                }
            }
            tableHTML += _bodyClose;

            return tableHTML;
        }
        private static string BuildRow(List<string> row, string columnType, int inputWidth)
        {
            //columnType = "header" or "body" --> affects opening/closing tags of columns --> passed straight through to BuildColumn function
            string rowHTML = null;
            rowHTML += _rowOpen;
            foreach (string s in row)
            {
                rowHTML += BuildColumn(s, columnType, inputWidth);
            }
            rowHTML += _rowClose;
            return rowHTML;
        }
        private static string BuildColumn(string value, string columnType, int inputWidth)
        {
            string columnHTML = null;
            string startTag = null;
            string endTag = null;
            if (columnType == "header")
            {
                startTag = _headerColOpen;  //<th>
                endTag = _headerColClose;
            }
            else
            {
                startTag = _bodyColOpen;    //<td>
                endTag = _bodyColClose;
            }
            columnHTML += startTag;
			columnHTML += value;
            /*if (column.Link_Href != null)
            {
                columnHTML += _linkOpen +
                    _classParam + _idParam +
                    _linkHref + column.Link_Href +
                    _close + _closeTag +
                    column.Value +
                    _linkClose;
                //<a {0}{1} href="Link_Href">Value</a> --> {0} is optional class, {1} is optional id parameter
            }
            else if (column.Input != null)
            {
                columnHTML += _inputOpen +
                    _classParam + _idParam +
                    _inputType + column.Input.Type + _close +
                    _inputName + column.Input.Name + _close +
                    _inputValue + column.Value + _close +
                    _inputSize + inputWidth + _close +
                    _inputClose;
                //<input {0}{1} type="" name="" value="" /> --> name attribute is used for model binding (see class below)
            }
            else                        //normal table value
            {
                columnHTML += column.Value; //value should be converted as required beforehand
            }*/
            columnHTML += endTag;

            /*//add optional class and id as required --> applies to all cell types apart from normal value cell
            string classParam = "";
            string idParam = "";
            if (column.Class != null)
            {
                classParam = _class + column.Class + _close;
            }
            if (column.Id != null)
            {
                idParam = _id + column.Id + _close;
            }
            columnHTML = string.Format(columnHTML, classParam, idParam);*/

            //return string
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
    public class TableRow
    {
        public List<TableColumn> Columns;
    }
    public class TableColumn
    {
        public string Value;
        public string Class = null;
        public string Id = null;
        public string Link_Href = null; //if link to page --> <a href="Link_HRef">Value</a>
                                        //public bool Input = false;		//if text input --> <input value="Value" />
        public TableColumn_Input Input = null;
    }
    public class TableColumn_Input
    {
        public string Type;
        public string Name; //name = model binding variable	--> https://www.learnrazorpages.com/razor-pages/model-binding#binding-complex-collections
    }
}