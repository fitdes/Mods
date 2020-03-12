using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Http;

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
        private static readonly string bodyColumnOpenError = "<td bgcolor=\"red\">";
        private static readonly string bodyColumnClose = "</td>";
        #endregion

        #region dropdown html
        private static readonly string _dropdownOpen = "<option ";
        private static readonly string _dropdownSelected = "selected=\"selected\" ";
        private static readonly string _dropdownValue = "value=\"";
        private static readonly string _dropdownClose = "\">";
        private static readonly string _dropdownCloseTag = "</option>";
        #endregion

        #region html section variables
        static string divVisibility;
        static string iconDisplay;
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
                        tableHtml += headColumnOpen;
                        //replace placeholder strings --> dynamic linq queries can't parse special characters
                        tableHtml += pI.Name.Replace("_", " ").Replace("oBRK", "(").Replace("cBRK", ")").Replace("PCT", "%").Replace("QST", "?");
                        tableHtml += headColumnClose;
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
        public static string BuildOilSampleTable(List<dynamic> rows)
        {
            string tableHtml = null;
            if (rows.Count > 0)
            {
                tableHtml = tHeadOpen + rowOpen;
                foreach (var kvp in rows[0])
                {
                    tableHtml += headColumnOpen;
                    //replace placeholder strings --> dynamic linq queries can't parse special characters
                    tableHtml += kvp.Key.Replace("_", " ").Replace("oBRK", "(").Replace("cBRK", ")").Replace("PCT", "%").Replace("QST", "?");
                    tableHtml += headColumnClose;
                }
                tableHtml += rowClose + tHeadClose + tBodyOpen;
                foreach (dynamic d in rows)
                {
                    tableHtml += rowOpen;
                    foreach (var kvp in d)
                    {
                        tableHtml += bodyColumnOpen + kvp.Value + bodyColumnClose;
                    }
                    tableHtml += rowClose;
                }
                tableHtml += tBodyClose;
            }
            return tableHtml;
        }
        //build html table
        public static string BuildTable(List<List<string>> rows, bool isValidate = false)   //call inside table tags --> id etc already applied  /// bgcolor="red"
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
                    // check whether has true value to highlight cell
                    if (rows[i][1].Contains("Pass") || isValidate == false)
                    {
                        tableHTML += BuildRow(rows[i], "body");
                    }
                    else
                    {
                        tableHTML += BuildRow(rows[i], "body", false);
                    }
                }
            }
            tableHTML += tBodyClose;

            return tableHTML;
        }
        private static string BuildRow(List<string> row, string columnType, bool isValid = true)
        {
            //columnType = "header" or "body" --> affects opening/closing tags of columns --> passed straight through to BuildColumn function
            string rowHTML = null;
            bool firstCol = true;
            rowHTML += rowOpen;
            foreach (string s in row)
            {
                rowHTML += BuildColumn(s, columnType, (firstCol ? true : isValid));
                firstCol = false;
            }
            rowHTML += rowClose;
            return rowHTML;
        }


        private static string BuildColumn(string value, string columnType, bool isValid)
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
                startTag = (isValid ? bodyColumnOpen : bodyColumnOpenError);    //<td>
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

        //table filtering accordion
        public static string BuildTableFilter(string tableType)
        {
            string html = null;
            //form

            html += "<form method=\"post\">";
            //accordions
            html += "<div class=\"accordionDiv\">";
            html += "<button class=\"accordionButton\" type=\"button\">Filter Data</button>";
            html += "<div class=\"accordionPanelDiv\">";
            //radio buttons
            html += $"<div class=\"filterSortDiv\" id=\"{tableType}Filter\">";
            html += "<div class=\"filterSortTextDiv\">Filter By:</div>";
            html += "<label>";
            html += $"<input class=\"filterSortRadio\" id=\"{tableType}Default\" name=\"{tableType}FilterInputs\" type=\"radio\" " +
                "value=\"default\" checked=\"checked\" />No Filtering";
            html += "</label>";
            html += "<br />";
            html += "</div>";
            //filter by value or range or less/greater than a given value
            html += $"<div class=\"filterSortDiv\" id=\"fS_{tableType}ValueOrRange\" style=\"display: none\">";
            html += "<div class=\"filterSortTextDiv\">Filter Type:</div>";
            html += "<label>";
            html += $"<input class=\"filterSortRadio\" id=\"{tableType}ValueRadio\" name=\"{tableType}ValueOrRangeInputs\" type=\"radio\" " +
                "value=\"value\" checked=\"checked\" />Value";
            html += "</label>";
            html += "<br />";
            html += "<label>";
            html += $"<input class=\"filterSortRadio\" id=\"{tableType}RangeRadio\" name=\"{tableType}ValueOrRangeInputs\" type=\"radio\" " +
                "value=\"range\" />Range of Values";
            html += "</label>";
            html += "<br />";
            html += "<label>";
            html += $"<input class=\"filterSortRadio\" id=\"{tableType}GreaterThanRadio\" name=\"{tableType}ValueOrRangeInputs\" type=\"radio\" " +
                "value=\"range\" />Greater Than (Value)";
            html += "</label>";
            html += "<br />";
            html += "<label>";
            html += $"<input class=\"filterSortRadio\" id=\"{tableType}LessThanRadio\" name=\"{tableType}ValueOrRangeInputs\" type=\"radio\" " +
                "value=\"range\" />Less Than (Value)";
            html += "</label>";
            html += "</div>";
            //value selection
            html += $"<div class=\"filterSortDiv fS_filterValues\" id=\"fS_{tableType}ValueSelection\" style=\"display: none\">";
            //range slider (uses jQuery UI)
            html += $"<div id=\"fS_{tableType}Range\">";
            html += $"<div class=\"filterSortTextDiv\" id=\"fS_{tableType}RangeValue\" style=\"padding-bottom: 8px\"></div>";
            html += $"<div class=\"formSlider\" id=\"fS_{tableType}RangeSlider\"></div>";
            html += "</div>";
            //value dropdown
            html += $"<div id=\"fS_{tableType}Value\">";
            html += "<div class=\"filterSortTextDiv\">Value:</div>";
            html += $"<select class=\"filterSortSelect\" id=\"fS_{tableType}Select\"></select>";
            html += "</div>";
            html += "</div>";
            //greater than

            //less than

            //filter display
            html += "<div class=\"filterSortDiv\">";
            html += "<div class=\"filterSortTextDiv\">Current Filters:</div>";
            html += $"<div id=\"fS_{tableType}FilterCurrentDiv\" >None</div >";
            html += "</div >";
            //buttons
            html += "<div class=\"filterSortDiv fS_buttons\">";
            html += $"<button class=\"filterSortButton\" id=\"fS_{tableType}FilterSubmit\" style=\"margin-right: 0.75%\" type=\"button\">Filter</button>";
            html += $"<button class=\"filterSortButton\" id=\"fS_{tableType}FilterReset\" type=\"button\">Reset</button>";
            html += "</div>";
            //closing tags
            html += "</div>";
            html += "</div>";
            html += "</form>";
            //return
            return html;
        }

        public static string BuildChartConfigOpener(int section)
        {
            int accordionMenuNum = (2 * (section - 1));
            string html = null;
            //html += $"<div id='nav_{section}'>";
            html += $"<div class='accordionDiv'>";
            html += $"<button class='accordionButton' type='button' onclick='accordionMenu({accordionMenuNum})'>Chart {section} Config</button>";
            html += $"<div class='accordionPanelDiv'>";
            html += $"<div class='accordionDatacontainer'>";
            html += $"<div class='chartConfig' id='chartConfig_{section}_1'>";
            html += $"<div class='configList'>";
            return html;
        }

        public static string BuildSeriesConfig(List<string> dbChannels, int section, int series, string selectedCell)
        {
            divVisibility = series > 1 ? "hidden" : "visible";
            iconDisplay = series > 1 ? "none" : "inherit";

            string html = null;
            html += BuildCellChannelFields(dbChannels, section, series, selectedCell);
            html += BuildDateFields(section, series);
            html += BuildYAxisConfig(section, series);
            html += BuildPlotOptions(section, series);
            return html;
        }

        private static string BuildCellChannelFields(List<string> dbChannels, int section, int series, string selectedCell)
        {
            string html = null;
            html += $"<div>";
            html += $"<div id='{section}_{series}' style='visibility: {divVisibility};'>";
            html += $"<div class='plotConfig'>";
            html += $"<div class='channelSelect globalText' style='display:flex'>";
            html += $"<select class='dropdownSmall globalText' id='cellDropDown_{section}_{series}'>";
            html += BuildDropdown(CellDropDownHTML(), selectedCell);
            html += $"</select>";
            html += $"</div>";
            html += $"<div class='channelSelect globalText'>";
            html += $"<select class='dropdownLarge globalText ' id='channelDropDown_{section}_{series}'>";
            //html += $"<select id='channelDropDown_{section}_{series}'>";
            html += BuildDropdown(dbChannels);
            html += $"</select>";
            html += $"</ul>";
            html += $"</div>";
            html += $"</div>";
            return html;
        }

        private static string BuildDateFields(int section, int series)
        {
            string html = null;
            html += $"<div id='editDate_{section}_{series}'>";
            if (series == 1)
            {
                html += $"<img class='imageIcon date' id='shareDate_{section}_{series}' src='/images/logos-icons_png/calendar.png' alt='Date' style='float:left;'/>";
            }
            else
            {
                html += $"<img class='imageIcon date' id='changeDate_{section}_{series}' src='/images/logos-icons_png/calendar_add.png' alt='Date' style='float:left;'/>";
                html += $"<img class='imageIcon date' id='shareDate_{section}_{series}' src='/images/logos-icons_png/calendar.png' alt='Date' style='float:left; display:{iconDisplay};'/>";
            }
            html += $"</div>";
            //html += $"<div id='ui-datepicker-div'>";
            html += $"<div id='chartPeriod_{section}_{series}' style='visibility:{divVisibility};'>";
            html += $"<input class='dateInput globalText datepicker' type='text' id='from_{section}_{series}' size='8'>";
            html += $"<text class='globalText bold'>&nbsp–&nbsp</text>";
            html += $"<input class='dateInput globalText datepicker' type='text' id='to_{section}_{series}' size='8'>";
            html += $"</div>";
            //html += $"</div>";
            return html;
        }

        private static string BuildYAxisConfig(int section, int series)
        {
            string html = null;
            string plhldr = "Auto";
            html += $"<div class='yAxis' style='display:flex;'>";
            html += $"<div class='label bold'>Y<span style='vertical-align:sub'>min</span>:</div>";
            html += $"<input placeholder={plhldr} class='axisInput globalText' type='text' id='yMin_{section}_{series}'>";
            html += $"<div class='label bold ylabel'>Y<span style='vertical-align:sub'>max</span>:</div>";
            html += $"<input placeholder={plhldr} class='axisInput globalText' type='text' id='yMax_{section}_{series}'>";
            html += $"</div>";
            return html;
        }

        private static string BuildPlotOptions(int section, int series)
        {
            string html = null;
            html += $"<div class='chartOptions'>";
            html += $"<img class='imageIcon graphType active' id='graphType_{section}_{series}_1' src='/images/logos-icons_png/line_graph.png' alt='Line' title='Line'/>";
            html += $"<img class='imageIcon graphType' id='graphType_{section}_{series}_2' src='/images/logos-icons_png/bar.png' alt='Bar' title='Bar'/>";
            // html += $"<img class='imageIcon graphType' id='graphType_{section}_{series}_3' src='/images/logos-icons_png/contour.png' alt='Contour' title='Contour [N/A]'/>";
            html += $"<button class='buttonLarge plotData' id='plot_{section}_{series}' type='button' style='float: right;'>Plot {series}/3</button>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            return html;
        }

        public static string BuildChartConfigCloser(int section)
        {
            string html = null;
            html += $"</ul>";
            html += $"</div>";
            html += $"<div class='label bold'>Performance will decrease with large datasets. Data are logged and displayed at 1 point / minute.</div>";
            html += $"<hr />";
            html += $"<div class='downloadButton'>";
            html += $"<button class='buttonLarge download' id='chartDownload_{section}_0' type='button'>Export Plotted Data</button>";
            html += $"<button class='buttonLarge download' id='chartDownload_{section}_1' type='button'>Export Zoomed Data</button>";
            html += $"<button class='buttonLarge download' id='chartDownload_{section}_2' type='button'>Export Series 1 Dataset</button>";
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
            html += $"<div class='accordionDiv'>";
            html += $"<button class='accordionButton' type='button' onclick='accordionMenu({accordionMenuNum})'>Chart {section} View</button>";
            html += $"<div class='accordionPanelDiv'>";
            html += $"<div class='accordionDatacontainer'>";
            html += $"<div class='chartContainer' id='chart_{section}'>";
            html += $"<div id='chart_{section}' style='width:inherit; height:inherit;'></div>";
            html += $"<div class='red bold placeholderText' id='placeholderText_{section}' img=''>Select data</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            html += $"</div>";
            //html += $"</div>";
            return html;
        }

        public static List<string> CellDropDownHTML(int cellCount = 12)
        {
            // creates drop-down Test Cell list for input into BuildDropdown function
            List<string> list = new List<string>();

            for (int i = 1; i < cellCount + 1; i++)
            {
                list.Add(($"Test Cell " + i.ToString()));
            }
            return list;
        }

        public static List<string> ResPlotComponentDropDownHTML()
        {
            List<string> options = new List<string>
            {
                "Engine",
                "Dyno",
                "Turbo",
                "Injector",
                "Cam",
                "Head",
                "Piston"
            };
            options.Sort();
            return options;
        }
    }
}