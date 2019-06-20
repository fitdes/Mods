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

        #endregion

        #region On Get method

        #endregion

        #region to plot

        protected void ChannelSelection(object sender, EventArgs e)
        {

        }

        public IActionResult OnPostBindChartData(string column, string locID, string from, string to)
        {
            column = column.Replace("_", string.Empty);

            List<ChartData> chartDatas = new List<ChartData>();

            using (TestEngContext context = new TestEngContext())
            {
                chartDatas = ChartLinqQueries.GetDataBetween(context, column, locID, from, to);
            }
            return new JsonResult(JsonConvert.SerializeObject(chartDatas, Formatting.None));
        }

        public IActionResult OnPostExportAllData(string locID, string from, string to)
        {
            List<LiveData> chartDataGlobal = new List<LiveData>();

            using (TestEngContext context = new TestEngContext())
            {
                chartDataGlobal = ChartLinqQueries.GetDataBetweenGlobal(context, locID, from, to);
            }
            return new JsonResult(JsonConvert.SerializeObject(chartDataGlobal, Formatting.None));
        }

        public class ResponseMessage
        {
            public string StyleNumber { get; set; }
            public string ColorLongDesc { get; set; }
            public string DistroDesc { get; set; }
            public string Status { get; set; }
        }
        #endregion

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
            for (int i = 1; i < 13; i++)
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

        public class ChartData
        {
            public DateTime? DateTime { get; set; }
            public string Value { get; set; }
            public string Label { get; set; }
            public string Location { get; set; }
        }

        public class ChartDataGlobal
        {
            public DateTime? DateTime { get; set; }
            public List<string> Value { get; set; }
            public string Label { get; set; }
            public string Location { get; set; }
        }

        public class ChartDataGeneric
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }

        public string BuildChartConfigOpener(int section, int series)
        {
            return HtmlBuilder.BuildChartConfigOpener(section, series);
        }

        public string BuildSeriesConfigLoop(int section)
        {
            string html = string.Empty;

            for (int series = 1; series < 4; series++)
            {
                html += BuildSeriesConfig(section, series);
            }
            return html;
        }

        public string BuildSeriesConfig(int section, int series)
        {
            // inaccessible from library
            LiveData _liveData = new LiveData();
            List<string> channels = ListClassProperties.PropertiesFromType(_liveData)
                .OrderBy(x => x)
                .ToList();

            return HtmlBuilder.BuildSeriesConfig(channels, section, series);
        }

        public string BuildSeriesConfigCloser(int section, int series)
        {
            return HtmlBuilder.BuildChartConfigCloser(section, series);
        }

        public string BuildChartAccordion(int section)
        {
            return HtmlBuilder.BuildChartAccordion(section);
        }

        //public string BuildCellChannel(int section, int series)
        //{
        //    // inaccessible from library
        //    LiveData _liveData = new LiveData();
        //    List<string> channels = ListClassProperties.PropertiesFromType(_liveData)
        //        .OrderBy(x => x)
        //        .ToList();

        //    string html = HtmlBuilder.BuildCellChannelFields(channels, section, series);

        //    return html;
        //}


        //public string BuildDateFields(int section, int series)
        //{
        //    string html = HtmlBuilder.BuildDateFields(section, series);

        //    return html;
        //}

        //public string BuildYAxisConfig(int section, int series)
        //{
        //    string html = HtmlBuilder.BuildYAxisConfig(section, series);
        //    return html;
        //}

        //public string BuildPlotOptions(int section, int series)
        //{
        //    string html = HtmlBuilder.BuildPlotOptions(section, series);
        //    return html;
        //}
    }
}