using System.Collections.Generic;
using MODS;

namespace MODS.FormsTablesLib
{
    public static class HtmlBuilder
    {
<<<<<<< HEAD
        #region generic html strings
        private static readonly string _closeTag = ">";
        private static readonly string _close = "\" ";
        private static readonly string _class = "class=\"";
        private static readonly string _classParam = "{0}";
        private static readonly string _id = "id=\"";
        private static readonly string _idParam = "{1}";
        private static readonly string _divOpen = "<div";
        private static readonly string _divClose = "</div>";
        private static readonly string _selectOpen = "<select";
        private static readonly string _selectClose = "</select>";
        private static readonly string _style = "style=\"";
        #endregion

=======
>>>>>>> origin/Ben's_Branch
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

        #region list
        private static readonly string _listUnorderedOpen = "<ul>";
        private static readonly string _listItemOpen = "<li>";
        private static readonly string _listUnorderedClose = "</ul>";
        private static readonly string _listItemClose = "</li>";
        #endregion

        #region html section variables
        static string divVisibility;
        static string iconDisplay;
        //static int section;
        //static int series;
        //static List<string> channels;
        #endregion

        //build html table
        public static string BuildTable(List<List<string>> rows)   //call inside table tags --> id etc already applied
        {
            string tableHTML = null;

            for (int i = 0; i < rows.Count; i++)
            {
                if (i == 0)
                {
                    tableHTML += _headerOpen;                   //<thead>
                    tableHTML += BuildRow(rows[0], "header");   //<tr><th>...</th></tr>
                    tableHTML += _headerClose;                  //</thead>
                    tableHTML += _bodyOpen;                     //<tbody>
                }
                else
                {
                    tableHTML += BuildRow(rows[i], "body");
                }
            }
            tableHTML += _bodyClose;

            return tableHTML;
        }
        private static string BuildRow(List<string> row, string columnType)
        {
            //columnType = "header" or "body" --> affects opening/closing tags of columns --> passed straight through to BuildColumn function
            string rowHTML = null;
            rowHTML += _rowOpen;
            foreach (string s in row)
            {
                rowHTML += BuildColumn(s, columnType);
            }
            rowHTML += _rowClose;
            return rowHTML;
        }
        private static string BuildColumn(string value, string columnType)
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

        //build html list
        public static string BuildList(List<string> options, string selected = null)
        {
            string listHTML = null;
            for (int i = 0; i < options.Count; i++)
            {
                //listHTML +=
            }
            return listHTML;
        }

        //public static string BuildChartConfig(List<string> dbChannels, int section = 1, int series = 1)
        //{
        //    // Tried - not used as is veeeerrryyyy clunky. Alternative method with clearer content used below - "BuildCellChannelFields"

        //    // location = 1 (left), 2 (middle) or 3 (right)
        //    // chart = 1, 2, 3... n
        //    string html = null;
        //    List<string> classItems = new List<string>();
        //    //Config section within <div class="accordion_datacontainer">
        //    classItems.Add("chartConfig");
        //    html += BuildOpeningSection(_divOpen, classItems, $"chartConfig_{section}_{series}", null);
        //    html += _listUnorderedOpen;
        //    html += _listItemOpen;

        //    //** plotConfig **
        //    classItems.Clear();
        //    classItems.Add("plotConfig");
        //    html += BuildOpeningSection(_divOpen, classItems, null, null);
        //    //cell selector dropdown div
        //    classItems.Clear();
        //    classItems.Add("channel_select");
        //    classItems.Add("global_text");
        //    html += BuildOpeningSection(_divOpen, classItems, null, "display:flex");
        //    classItems.Clear();
        //    classItems.Add("dropdown_small");
        //    classItems.Add("global_text");
        //    html += BuildOpeningSection(_selectOpen, classItems, $"cell_dropDown_{section}_{series}", null);
        //    html += BuildDropdown(CellDropDownHTML());
        //    html += _selectClose;
        //    html += _divClose;
        //    //channel selector dropdown div
        //    classItems.Clear();
        //    classItems.Add("channel_select");
        //    classItems.Add("global_text");
        //    html += BuildOpeningSection(_divOpen, classItems, null, null);
        //    classItems.Clear();
        //    classItems.Add("dropdown_large");
        //    classItems.Add("global_text");
        //    html += BuildOpeningSection(_selectOpen, classItems, $"channel_dropDown_{section}_{series}", null);
        //    html += BuildDropdown(dbChannels);
        //    html += _selectClose;
        //    html += _divClose;
        //    html += _divClose;

        //    return html;
        //}

        public static string BuildChartConfigOpener(int section, int series)
        {
            int accordionMenuNum = (2 * (section - 1));
            string html = null;
            html += $"<div id=\"nav\">";
            html += $"<div class=\"accordion_single\">";
            html += $"<button class=\"accordion_button\" type=\"button\" onclick=\"accordionMenu({accordionMenuNum})\">Chart {section} Config</button>";
            html += $"<div class=\"accordion_panel\">";
            html += $"<div class=\"accordion_datacontainer\">";
            html += $"<div class=\"chartConfig\" id=\"chartConfig_{section}_{series}\">";
            html += $"<ul>";
            return html;
        }

        public static string BuildSeriesConfig(List<string> dbChannels, int section, int series)
        {
            divVisibility = series > 1 ? "hidden" : "visible";
            iconDisplay = series > 1 ? "none" : "inherit";

            string html = null;
            html += BuildCellChannelFields(dbChannels, section, series);
            html += BuildDateFields(section, series);
            html += BuildYAxisConfig(section, series);
            html += BuildPlotOptions(section, series);
            return html;
        }

        private static string BuildCellChannelFields(List<string> dbChannels, int section, int series)
        {
            string html = null;
            html += $"<li>";
            html += $"<div id=\"{section}_{series}\" style=\"visibility: {divVisibility}\">";
            html += $"<div class=\"plotConfig\">";
            html += $"<div class=\"channel_select global_text\" style=\"display:flex\">";
            html += $"<select class=\"dropdown_small global_text\" id=\"cell_dropDown_{section}_{series}\">";
            html += BuildDropdown(CellDropDownHTML());
            html += $"</select>";
            html += $"</div>";
            html += $"<div class=\"channel_select global_text\">";
            html += $"<select class=\"dropdown_large global_text\" id=\"channel_dropDown_{section}_{series}\">";
            html += BuildDropdown(dbChannels);
            html += $"</select>";
            html += $"</div>";
            html += $"</div>";

            return html;
        }

        private static string BuildDateFields(int section, int series)
        {
            string html = null;
            html += $"<div id=\"editDate_{section}_{series}\">";
            if (series == 1)
            {
                html += $"<img class=\"imageIcon date\" id=\"shareDate_{section}_{series}\" src=\"/images/logos-icons_png/calendar.png\" alt=\"Date\" style=\"float:left;\"/>";
            }
            else
            {
                html += $"<img class=\"imageIcon date\" id=\"changeDate_{section}_{series}\" src=\"/images/logos-icons_png/calendar_add.png\" alt=\"Date\" style=\"float:left;\"/>";
                html += $"<img class=\"imageIcon date\" id=\"shareDate_{section}_{series}\" src=\"/images/logos-icons_png/calendar.png\" alt=\"Date\" style=\"float:left; display:{iconDisplay};\"/>";
            }
            html += $"</div>";
            html += $"<div id =\"chartPeriod_{section}_{series}\" style=\"visibility:{divVisibility};\">";
            html += $"<input class=\"date_input global_text\" type=\"text\" id=\"from_{section}_{series}\" size=\"8\">";
            html += $"<text class=\"global_text bold\">&nbsp–&nbsp</text>";
            html += $"<input class=\"date_input global_text\" type=\"text\" id=\"to_{section}_{series}\" size=\"8\">";
            html += $"</div>";
            return html;
        }

        private static string BuildYAxisConfig(int section, int series)
        {
            string html = null;
            html += $"<div class=\"yAxis\" style=\"display:flex;\">";
            html += $"<div class=\"label bold\">Y<span style=\"vertical-align:sub\">min</span>:</div>";
            html += $"<input placeholder=\"Edit\" class=\"axis_input global_text\" type=\"text\" id=\"yMin_{section}_{series}\">";
            html += $"<div class=\"label bold ylabel\">Y<span style=\"vertical-align:sub\">max</span>:</div>";
            html += $"<input placeholder=\"Edit\" class=\"axis_input global_text\" type=\"text\" id=\"yMax_{section}_{series}\">";
            html += $"</div>";
            return html;
        }

        private static string BuildPlotOptions(int section, int series)
        {
            string html = null;
            html += $"<div class=\"chartOptions\">";
            html += $"<img class=\"imageIcon graphType active\" id=\"graphType_{section}_{series}_1\" src=\"/images/logos-icons_png/line_graph.png\" alt=\"Line\" title=\"Line\"/>";
            html += $"<img class=\"imageIcon graphType\" id=\"graphType_{section}_{series}_2\" src=\"/images/logos-icons_png/bar.png\" alt=\"Bar\" title=\"Bar\"/>";
            html += $"<img class=\"imageIcon graphType\" id=\"graphType_{section}_{series}_3\" src=\"/images/logos-icons_png/contour.png\" alt=\"Contour\" title=\"Contour [N/A]\"/>";
            html += $"<button class=\"button_small plot_data\" id=\"plot_{section}_{series}\" type=\"button\" style=\"float: right;\">Plot {series}/3</button>";
            html += $"</div>";
            html += $"</div>";
            html += $"</li>";
            return html;
        }

        public static string BuildChartConfigCloser(int section)
        {
            string html = null;
            html += $"</ul>";
            html += $"</div>";
            html += $"<div class=\"label bold\">Performance will decrease with large datasets. Data are logged and displayed at 1 point / minute.</div>";
            html += $"<hr />";
            html += $"<div class=\"download_button\">";
            html += $"<button class=\"button_large download\" id=\"chartDownload_{section}_0\" type=\"button\">Export Plotted Data</button>";
            html += $"<button class=\"button_large download\" id=\"chartDownload_{section}_1\" type=\"button\">Export Zoomed Data</button>";
            html += $"<button class=\"button_large download\" id=\"chartDownload_{section}_2\" type=\"button\">Export Series 1 Dataset</button>";
            html += $"</div>";
            html += $"<div class=\"add_section\">";
            html += $"<button class=\"button_large\" id=\"chartReset_{section}\" type=\"button\">Reset chart</button>";
            html += $"<button class=\"button_large addChart\" id=\"chartAddChart_{section}\" type=\"button\">Add chart</button>";
            html += $"<button class=\"button_large\" id=\"chartSave_{section}\" type=\"button\">Save layout</button>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            return html;
        }

        public static string BuildChartAccordion(int section)
        {
            int accordionMenuNum = (2 * section) - 1;
            string html = null;
            html += $"<div class=\"accordion_single\">";
            html += $"<button class=\"accordion_button\" type=\"button\" onclick=\"accordionMenu({accordionMenuNum})\">Chart {section} View</button>";
            html += $"<div class=\"accordion_panel\">";
            html += $"<div class=\"accordion_datacontainer\">";
            html += $"<div class=\"chart_container\" id=\"chart_{section}\">";
            html += $"<div id=\"chart_{section}\" style=\"width:inherit; height:inherit;\"></div>";
            html += $"<div class=\"red bold\" id=\"placeholder_text\" img=\"\">Select data above</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"<div id=\"blankDiv_{section}\">";
            html += $"</div>";
            return html;
        }

        private static string BuildOpeningSection(string sectionType, List<string> classItems, string id, string CSS)
        {
            string html = sectionType;
            if (classItems.Count > 0)
            {
                html += " " + _class;
                foreach (string _classItem in classItems)
                {
                    html += _classItem + " ";
                }
                html += _close;
            }
            if (id != null)
            {
                html += _id + id + _close;
            }
            if (CSS != null)
            {
                html += "style=\"" + CSS + _close;
            }
            html += _closeTag;
            return html;
        }

        private static List<string> CellDropDownHTML(int cellCount = 12)
        {
            // creates drop-down Test Cell list for input into BuildDropdown function
            List<string> list = new List<string>();
            for (int i = 1; i < cellCount + 1; i++)
            {
                list.Add(($"Test Cell " + i.ToString()));
            }
            return list;
        }
    }
}