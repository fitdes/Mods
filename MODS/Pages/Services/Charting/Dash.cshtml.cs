using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using MODS.Tools;
using MODS.FormsTablesLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Rewrite.Internal.UrlMatches;
using Newtonsoft.Json;
using UtilitiesExtensionsLib.Utilities;
using System.Data;
using FormsTablesLib;

namespace MODS.Pages.Services.Charting
{
    public class DashModel : PageModel
    {
        #region Private Properties

        private readonly TestEngContext databaseManager;

        #endregion

        #region Default Constructor method

        public DashModel(TestEngContext databaseManagerContext)
        {
            try
            {
                this.databaseManager = databaseManagerContext;
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
        }

        #endregion

        #region Public Properties

        [BindProperty]
        public ChartData Chart_Data { get; set; }
        [BindProperty]
        public LiveData Live_Data { get; set; }
        [BindProperty]
        public LiveDataChannelNames channelSelection { get; set; }

        #endregion

        protected void ChannelSelection(object sender, EventArgs e)
        {

        }

        public IActionResult OnPostBindChartData(string column, string locID, string from, string to)
        {
            // column = column.Replace("_", string.Empty);

            List<ChartData> chartDatas = new List<ChartData>();

            using (TestEngContext context = new TestEngContext())
            {
                //chartDatas = ChartLinqQueries.GetDataBetween(context, column, locID, from, to);
                chartDatas = ChartLinqQueries.GetDataBetween(context, column, locID, from, to);
            }
            return new JsonResult(JsonConvert.SerializeObject(chartDatas, Formatting.None));
        }

        public IActionResult OnPostExportAllData(string locID, string from, string to)
        {
            //List<LiveData> chartDataGlobal = new List<LiveData>();
            List<ChartData> chartDataGlobal = new List<ChartData>();

            using (TestEngContext context = new TestEngContext())
            {
                chartDataGlobal = ChartLinqQueries.GetDataBetweenGlobal(context, locID, from, to);
            }
            return new JsonResult(JsonConvert.SerializeObject(chartDataGlobal, Formatting.None));
        }

        public IActionResult OnPostAddSection(int section, string selectedCell = null)
        {
            selectedCell = (HttpContext.Session.GetString("lastPage") == "/Dashboard") ? selectedCell : null;
            string html = string.Empty;
            html += BuildChartConfigOpener(section);
            html += BuildSeriesConfig(section, selectedCell);
            html += BuildSeriesConfigCloser(section);
            html += BuildChartAccordion(section);
            return Content(html);
        }

        public class ResponseMessage
        {
            public string StyleNumber { get; set; }
            public string ColorLongDesc { get; set; }
            public string DistroDesc { get; set; }
            public string Status { get; set; }
        }

        public string ChannelDropDownHTML()
        {
            //pulls list of channels from NormNames table
            ////https://docs.microsoft.com/en-us/aspnet/core/data/ef-rp/update-related-data?view=aspnetcore-2.2
            LiveData _liveData = new LiveData();
            List<string> channels = ListClassProperties.PropertiesFromType(_liveData)
                .OrderBy(x => x)
                .ToList();
            return CommonDD(channels);
        }

        public string CellDropDownHTML()
        {
            List<string> list = new List<string>();
            for (int i = 1; i < 14; i++)
            {
                list.Add(($"Test Cell " + i.ToString()));
            }
            return CommonDD(list);
        }

        private string CommonDD(List<string> items)
        {
            return HtmlBuilder.BuildDropdown(items);
        }

        public List<ChartData> ItemSelected(string channel)
        {
            LiveData liveData = new LiveData();
            List<ChartData> chartDatas = new List<ChartData>();

            return chartDatas;
        }

        public class ChartData : IEquatable<ChartData> // Preventing duplicate results: https://stackoverflow.com/questions/1365748/distinct-not-working-with-linq-to-objects
        {
            public DateTime? DateTime { get; set; }
            public string Value { get; set; }
            public string Label { get; set; }
            public string Location { get; set; }
            public string Channel { get; set; }

            public bool Equals(ChartData other)
            {
                if (DateTime == other.DateTime && Channel == other.Channel && Value == other.Value)
                    return true;

                return false;
            }

            public override int GetHashCode()
            {
                int hashDateTime = DateTime == null ? 0 : DateTime.GetHashCode();
                return hashDateTime;
            }
        }

        public class GlobalData : IEquatable<GlobalData> // Preventing duplicate results: https://stackoverflow.com/questions/1365748/distinct-not-working-with-linq-to-objects
        {
            public DateTime? DateTime { get; set; }
            public string Value { get; set; }
            public string Label { get; set; }
            public string Location { get; set; }
            public string Channel { get; set; }

            public bool Equals(GlobalData other)
            {
                if (DateTime == other.DateTime && Channel == other.Channel && Value == other.Value)
                    return true;

                return false;
            }

            public override int GetHashCode()
            {
                int hashDateTime = DateTime == null ? 0 : DateTime.GetHashCode();
                return hashDateTime;
            }
        }


        public class ChartDataGlobal
        {
            public DateTime? DateTime { get; set; }
            public List<string> Value { get; set; }
            public string Label { get; set; }
            public string Location { get; set; }
        }

        public class SpeedGroupData
        {
            public string Speeds { get; set; }
            public string Value { get; set; }
        }

        public class ResidencyData
        {
            public string TorqueBand { get; set; }
            public List<SpeedGroupData> Entry { get; set; }
            public int? EngId { get; set; } = null;
        }



        public string BuildChartConfigOpener(int section)
        {
            return HtmlBuilder.BuildChartConfigOpener(section);
        }

        public string BuildSeriesConfig(int section, string selectedCell)
        {
            List<string> channels = new List<string>();
            using (TestEngContext context = new TestEngContext())
            {
                channels = context.LiveDataChannelNames
                    .Select(a => a.LiveDataChannelName)
                    .OrderBy(b => b)
                    .ToList();
            }
            string html = string.Empty;
            for (int series = 1; series < 4; series++)
            {
                html += HtmlBuilder.BuildSeriesConfig(channels, section, series, selectedCell);
            }
            return html;
        }

        public string BuildSeriesConfigCloser(int section)
        {
            return HtmlBuilder.BuildChartConfigCloser(section);
        }

        public string BuildChartAccordion(int section)
        {
            return HtmlBuilder.BuildChartAccordion(section);
        }
    }
}