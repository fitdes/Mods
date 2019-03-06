using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.Tools;

namespace MODS.Services
{
    public class HtmlBuilder
    {
        #region table ID
        private static readonly int _tableWidthPercent = 90;
        private static readonly string _tableOpen = "<table id=\"fueldata\" style=\"width:" + _tableWidthPercent + "%\">";
        private static readonly string _tableClose = "</table>";
        #endregion

        #region table header html
        private static readonly string _headerOpen = "<thead><tr>";
        private static readonly string _colOpen = "<th>";
        private static readonly string _colClose = "</th>";
        private static readonly string _headerClose = "</tr></head>";
        #endregion

        #region table cell content html
        private static readonly string _rowOpen = "<tr>";
        private static readonly string _cellOpen = "<td>";
        private static readonly string _cellClose = "</td>";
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

        public string Table(List<string> columns, List<PdfDataTags.FuelandSource> fuel_certificate)
        {
            string html = string.Empty;
            //build html string
            html += _tableOpen;
            html = TableColumns(html, columns);
            html = TableContent(html, fuel_certificate);
            html += _tableClose;
            return html;
        }

        private string TableColumns(string html, List<string> columns)
        {
            //starting string
            html += _headerOpen;
            //generate columns
            foreach (string colName in columns)
            {
                html += _colOpen + colName + _colClose;
            }
            return html += _headerClose;
        }

        //private string TableContent(string html, List<PdfDataTags.FuelData> fuel_certificate)
        private string TableContent(string html, List<PdfDataTags.FuelandSource> fuel_certificate)
        {
            html += _bodyOpen;

            foreach (PdfDataTags.FuelData field in fuel_certificate[0].FuelData)
            {
                html += _rowOpen;
                
                //col 1
                html += _cellOpen + field.Field + _cellClose;
                //col 2
                html += _cellOpen + _input1Open + field.Field + _input2IdName + field.Field + _input3NameValue + field.Data + _input4Close + _cellClose;
                //col 3
                html += _cellOpen + field.Comment + _cellClose;
                //col 4


                html += _rowClose;

                //html += rowOpen + cellOpen + field.Field + cellClose;
                //html += cellOpen + field.Data + cellClose;
                //html += cellOpen + field.Comment + cellClose + rowClose;

            }
            return html += _bodyClose;
        }
    }
}
