using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.Tools;

namespace MODS.Services
{
    public class HtmlBuilder
    {
        #region table header html
        private static readonly string headerOpen = "<thead><tr>";
        private static readonly string colOpen = "<th>";
        private static readonly string colClose = "</th>";
        private static readonly string headerClose = "</tr></head>";
        #endregion

        #region table cell content html
        private static readonly string rowOpen = "<tr>";
        private static readonly string cellOpen = "<td>";
        private static readonly string cellClose = "</td>";
        private static readonly string rowClose = "</tr>";
        #endregion

        #region table cell input html
        private static readonly string input1Open = "<input type=\"text\" id=\"";
        private static readonly string input2IdName = "\" name=\"";
        private static readonly string input3NameValue = "\" value=\"";
        private static readonly string input4Close = "\">";

        #endregion

        #region table body strings
        //private static readonly string bodyOpen = "<div class=\"viewmenu_tablecontainer\"style=\"overflow-x:auto;\"><table id=\"fueldata\"style=\"width:100%\"><tbody>";
        private static readonly string bodyOpen = "<tbody>";
        //private static readonly string bodyClose = "</tbody></table>";
        private static readonly string bodyClose = "</tbody>";
        // hmmm
        #endregion

        public string Table(List<string> columns, List<PdfDataTags.FuelData> fuel_certificate)
        {
            string html = string.Empty;
            html = TableColumns(html, columns);
            html = TableContent(html, fuel_certificate);

            return html;
        }

        private string TableColumns(string html, List<string> columns)
        {
            //comment
            //comment 2
            //comment 3
            //toms comment
            //starting string

            html += headerOpen;
            //generate columns
            foreach (string colName in columns)
            {
                html += colOpen + colName + colClose;
            }
            return html += headerClose;
        }

        private string TableContent(string html, List<PdfDataTags.FuelData> fuel_certificate)
        {
            html += bodyOpen;

            foreach (PdfDataTags.FuelData field in fuel_certificate)
            {
                html += rowOpen;
                html += cellOpen + field.Field + cellClose;
                html += cellOpen + input1Open + field.Field + input2IdName + field.Field + input3NameValue + field.Data + input4Close + cellClose;
                html += cellOpen + field.Comment + cellClose;
                html += rowClose;

                //html += rowOpen + cellOpen + field.Field + cellClose;
                //html += cellOpen + field.Data + cellClose;
                //html += cellOpen + field.Comment + cellClose + rowClose;

            }
            return html += bodyClose;
        }
    }
}
