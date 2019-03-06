using System;
using System.Collections.Generic;

namespace MODS.Services
{
	public class HtmlBuilder
    {
		#region generic html strings
		private static readonly string _closeTag = ">";
		private static readonly string _closeValue = "\"";
		private static readonly string _space = " ";
		private static readonly string _class = "class=\"";
		#endregion

		/*#region table ID
		private static readonly int _tableWidthPercent = 90;
        private static readonly string _tableOpen = "<table id=\"fueldata\" style=\"width:" + _tableWidthPercent + "%\">";
        private static readonly string _tableClose = "</table>";
        #endregion*/

        #region table header html
        private static readonly string _headerOpen = "<thead>";
        private static readonly string _headerColOpen = "<th>";
        private static readonly string _headerColClose = "</th>";
        private static readonly string _headerClose = "</head>";
        #endregion

        #region table cell content html
        private static readonly string _rowOpen = "<tr>";
        private static readonly string _bodyColOpen = "<td>";
		private static readonly string _bodyColClose = "</td>";
        private static readonly string _rowClose = "</tr>";
        #endregion

        #region text input html
        private static readonly string _textInputOpen = "<input type=\"text\" id=\"";
        private static readonly string _textInputName = "name=\"";
        private static readonly string _textInputValue = "value=\"";
        private static readonly string _textInputClose = " />";
		#endregion

		#region link html
		private static readonly string _linkOpen = "<a ";
		private static readonly string _linkHref = "href =\"";
		private static readonly string _linkClose = "</a>";
		#endregion

		#region table body strings
		//private static readonly string bodyOpen = "<table id=\"fueldata\" style=\"width:90%\"><tbody>";
		private static readonly string _bodyOpen = "<tbody>";
        //private static readonly string bodyClose = "</tbody></table>";
        private static readonly string _bodyClose = "</tbody>";
		#endregion

		//build html table
		public string BuildTable (List<TableRow> rows)	//call inside table tags --> id etc already applied
		{
			string tableHTML = null;

			for (int i = 0; i < rows.Count; i++)
			{
				if (i == 0)
				{
					tableHTML += _headerOpen;					//<thead>
					tableHTML += BuildRow(rows[0], "header");	//<tr><th>...</th></tr>
					tableHTML += _headerClose;                  //</thead>
					tableHTML += _bodyOpen;						//<tbody>
				}
				else
				{
					tableHTML += BuildRow(rows[i], "body");
				}
			}
			tableHTML += _bodyClose;

			return tableHTML;
		}
		private string BuildRow (TableRow row, string columnType)
		{
			//columnType = "header" or "body" --> affects opening/closing tags of columns --> passed straight through to BuildColumn function
			string rowHTML = null;
			rowHTML += _rowOpen;
			foreach (TableColumn c in row.Columns)
			{
				rowHTML += BuildColumn(c, columnType);
			}
			rowHTML += _rowClose;
			return rowHTML;
		}
		private string BuildColumn (TableColumn column, string columnType)
		{
			string columnHTML = null;
			string startTag = null;
			string endTag = null;
			if (columnType == "header")
			{
				startTag = _headerColOpen;
				endTag = _headerColClose;
			}
			else
			{
				startTag = _bodyColOpen;
				endTag = _bodyColClose;
			}
			columnHTML += startTag;
			if (column.Link_Href != null)	//link
			{
				columnHTML += _linkOpen;
				if (column.Class != null)
				{
					columnHTML += _class + column.Class + _closeValue + _space;
				}
				columnHTML += _linkHref + column.Link_Href + _closeValue + _closeTag + column.Value + _linkClose;
				//<a href="Link_Href">Value</a>
			}
			else if (column.Input)		//textbox
			{
				columnHTML += _bodyColOpen + _textInputOpen + row.Column + _textInputName + row.Column + _textInputValue + row.Data + _textInputClose + _bodyColClose;
			}
			else						//normal table value
			{
				columnHTML += column.Value; //value should be converted as required beforehand
			}
			columnHTML += endTag;
			return columnHTML;
		}
		
		//build html dropdown
		public string BuildDropdown (List<Dropdown> dropdowns)
		{
			return "";
		}

		//convert data types
		public string PdfToTable (PdfDataTags.DataandSourceDoc fuelCertificate)
		{
			//cert --> pdf byte array
			//tabledata = part of cert
			//pass fuelCertificate.TableRow to function (list of rows) to get a value back --> need to add input

			//converts PdfDataTags.DataandSourceDoc and PdfDataTags.TableData to html table
			string tableHtml = null;
			List<TableRow> rows = new List<TableRow>();
			//convert data types here
			tableHtml = BuildTable(rows);
			return tableHtml;
		}

		//old
		public string Table(List<string> columns, PdfDataTags.DataandSourceDoc fuel_certificate = null,
            PdfDataTags.TableData tableData = null)
        {
            string html = string.Empty;
            /*int cols;
            //build html string
            html += _tableOpen;
            (html, cols) = TableColumns(html, columns);
            if (tableData == null && fuel_certificate != null)
            {
                //html = TableContent(html, fuel_certificate.TableData[0], cols, true);
                html = TableContent(html, fuel_certificate.TableRow, cols, true);
            }
            else if (tableData != null && fuel_certificate == null)
            {
                html = TableContent(html, tableData, cols, false);
            }

            html += _tableClose;*/
            return html;
        }

        private Tuple<string, int> TableColumns(string html, List<string> columns)
        {
            //column counter
            int cols = 0;
            //starting string
            html += _headerOpen;
            //generate columns
            /*foreach (string colName in columns)
            {
                html += _colOpen + colName + _colClose;
                cols++;
            }
            //return (html += _headerClose, cols);*/
            return Tuple.Create(html += _headerClose, cols);
        }

        private string TableContent(string html, PdfDataTags.TableData tableData, int cols, bool isFuelCheck)
        {
            html += _bodyOpen;

            /*//for (int i = 0; i < tableData.TableRows.Count; i++)
            //{
            //    PdfDataTags.TableRow row = tableData.TableRows[i];
            //    foreach (List<string> table in row)
            //    {

            //    }
            //}

            //foreach (PdfDataTags.TableData field in tableData)
            for (int i = 0; i < tableData.TableRows.Count; i++)
            {
                PdfDataTags.TableRow row = tableData.TableRows[i];
            //}
            //foreach (PdfDataTags.TableRow row in tableData)
            //{
                html += _rowOpen;

                //col 1
                html += _cellOpen + row.Column + _cellClose;
                //col 2
                if (isFuelCheck)
                {
                    html += _cellOpen + _input1Open + row.Column + _input2IdName + row.Column + _input3NameValue + row.Data + _input4Close + _cellClose;
                }
                else
                {
                    html += _cellOpen + row.Data + _cellClose;
                }
                //col 3
                html += _cellOpen + row.Comment + _cellClose;
                //col 4


                html += _rowClose;

                //html += rowOpen + cellOpen + field.Field + cellClose;
                //html += cellOpen + field.Data + cellClose;
                //html += cellOpen + field.Comment + cellClose + rowClose;

            }*/
            return html += _bodyClose;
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
		public string Link_Href = null;	//if link to page --> <a href="Link_HRef">Value</a>
		public bool Input = false;		//if text input --> <input value="Value" />
	}
	public class Dropdown
	{
		public string Value;
	}
}
