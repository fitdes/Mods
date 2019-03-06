using System.Collections.Generic;

namespace MODS.Services
{
	public class HtmlBuilder
    {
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

        #region table cell text input html
        private static readonly string _input1Open = "<input type=\"text\" size=\"15\" id=\"";
        private static readonly string _input2IdName = "\" name=\"";
        private static readonly string _input3NameValue = "\" value=\"";
        private static readonly string _input4Close = "\">";
        #endregion

        #region table body strings
        //private static readonly string bodyOpen = "<table id=\"fueldata\" style=\"width:90%\"><tbody>";
        private static readonly string _bodyOpen = "<tbody>";
        //private static readonly string bodyClose = "</tbody></table>";
        private static readonly string _bodyClose = "</tbody>";
		#endregion


		public string BuildTable (TableRow header, List<TableRow> rows)	//call inside table tags --> id etc already applied
		{
			string tableHTML = null;

			//build header row in thead
			tableHTML += _headerOpen;					//<thead>
			tableHTML += BuildRow(header, "header"); //<tr><th>...</th></tr>
			tableHTML += _headerClose;                  //</thead>

			//then build body rows (data) in tbody
			tableHTML += _bodyOpen;
			foreach (TableRow r in rows)
			{
				tableHTML += BuildRow(r, "body");
			}
			tableHTML += _bodyClose;
			return tableHTML;
		}
		public string BuildRow (TableRow row, string columnType)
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
		public string BuildColumn (TableColumn column, string columnType)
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
			columnHTML += column.Value;	//value should be converted as required beforehand --> if it needs to be an input/link, do that beforehand
			columnHTML += endTag;
			return columnHTML;
		}
		public string PdfToTable (PdfDataTags.DataandSourceDoc fuelCertificate, PdfDataTags.TableData tableData)
		{
			//converts PdfDataTags.DataandSourceDoc and PdfDataTags.TableData to html table
			string tableHtml = null;
			TableRow header = new TableRow();
			List<TableRow> rows = new List<TableRow>();
			//convert data types here
			tableHtml = BuildTable(header, rows);
			return tableHtml;
		}

		/*public string Table(List<string> columns, PdfDataTags.DataandSourceDoc fuel_certificate = null,
            PdfDataTags.TableData tableData = null)
        {
            string html = string.Empty;
            int cols;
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

            html += _tableClose;
            return html;
        }

        private Tuple<string, int> TableColumns(string html, List<string> columns)
        {
            //column counter
            int cols = 0;
            //starting string
            html += _headerOpen;
            //generate columns
            foreach (string colName in columns)
            {
                html += _colOpen + colName + _colClose;
                cols++;
            }
            //return (html += _headerClose, cols);
            return Tuple.Create(html += _headerClose, cols);
        }

        private string TableContent(string html, PdfDataTags.TableData tableData, int cols, bool isFuelCheck)
        {
            html += _bodyOpen;

            //for (int i = 0; i < tableData.TableRows.Count; i++)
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

            }
            return html += _bodyClose;
        }*/
    }
	public class TableRow
	{
		public List<TableColumn> Columns;
	}
	public class TableColumn
	{
		public string Value;
	}
}
