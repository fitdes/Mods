using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using MODS.Tools;
using MODS.FormsTablesLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Rewrite.Internal.UrlMatches;
using Newtonsoft.Json;
using UtilitiesExtensionsLib.Utilities;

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

        public IActionResult OnPostBindChartData(string column, string locID, string points, string from, string to)
        {
            column = column.Replace("_", string.Empty);
            int _points = Convert.ToInt16(points);

            List<ChartData> chartDatas = new List<ChartData>();

            using (TestEngContext context = new TestEngContext())
            {
               // chartDatas = ChartLinqQueries.GetLastValues(context, column, locID, _points);
                chartDatas = ChartLinqQueries.GetDataBetween(context, column, locID, from, to);
            }
            return new JsonResult(JsonConvert.SerializeObject(chartDatas, Formatting.None));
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
            //TestEngContext context = new TestEngContext();

            ////https://docs.microsoft.com/en-us/aspnet/core/data/ef-rp/update-related-data?view=aspnetcore-2.2

            //List<string> channels = ListClassProperties.PropertiesFromType(context.LiveData).ToList();
            //return CommonDD(channels);
            LiveData _liveData = new LiveData();
            List<string> channels = ListClassProperties.PropertiesFromType(_liveData)
                .OrderBy(x => x)
                .ToList();
            //string dropdown = HtmlBuilder.BuildDropdown(channels);
            return CommonDD(channels);

        }

        public string CellDropDownHTML()
        {
            List<string> list = new List<string>();
            for (int i = 1; i < 13; i++)
            {
                list.Add(i.ToString());
            }
            return CommonDD(list);
        }

        public string PlotPoints()
        {
            List<string> cells = new List<string>();
            for (int i = 1; i < 101; i++)
            {
                cells.Add((i * 10).ToString());
            }
            return CommonDD(cells);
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
            public string DateTime { get; set; }
            public string Value { get; set; }
            public string Label { get; set; }
        }
    }
}