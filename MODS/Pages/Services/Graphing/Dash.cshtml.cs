using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using MODS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Rewrite.Internal.UrlMatches;
using Newtonsoft.Json;

namespace MODS.Pages.Services.Graphing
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
        public DashDataViewModel DashDataVM { get; set; }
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

        //public IActionResult OnPostBindChartData(string column = "EngTorqueObs", string locID = "2", int points = 10)
        public IActionResult OnPostBindChartData(string column, string locID, string points = "10")
        //public IActionResult OnPostBindChartData() //string column = "EngTorqueObs", string locID = "2")
        {
            column = column.Replace("_", string.Empty);
            int _points = Convert.ToInt16(points);
            //string column = "EngTorqueObs";
            //string locID = "12";
            //List<ChartData> chartDatas = new List<ChartData>();

            using (TestEngContext context = new TestEngContext())
            {
                //https://stackoverflow.com/questions/44574225/ajax-call-for-json-using-ef-core-is-failing-aborting
                //chartDatas 
                //var chartDatas = context.CamType
                //    .Where(x => x.CamType1 == "Intake")
                var chartDatas = context.LiveData
                    //.Where(x => x.LocationTypeId == Convert.ToInt16(locID))
                    .Select(e => e)
                    //.Where(x => x.TestNo == Convert.ToDecimal("3010"))
                    .Where(x => x.LocationTypeId == Convert.ToInt16(locID))
                    //.OrderBy(y => y.LiveDataId)
                    //.Select(e => e)
                    .Select(e => new ChartData
                    {
                        DateTime = Convert.ToString(e.Time),
                        Value = Convert.ToString(e.GetType().GetProperty(column).GetValue(e, null)),
                        Label = Convert.ToString(e.LogNo)
                    })
                    .Take(_points)
                    .ToList();
                // https://forums.asp.net/t/1948070.aspx?Send+property+name+to+search+LINQ+query+with+AJAX
                //var query = (from d in context.LiveData where d.LocationTypeId == Convert.ToInt16(locID) let property = d.GetType().GetProperty(column) select property.GetValue(d, null)).ToList();

                int i = 1;

                // var testSerialised = JsonConvert.SerializeObject(chartDatas, Formatting.None);
                return new JsonResult(JsonConvert.SerializeObject(chartDatas, Formatting.None));

            }

            //List<ResponseMessage> respmsg = new List<ResponseMessage>
            //{
            //    new ResponseMessage { ColorLongDesc = "BLUE", StyleNumber = "124578", DistroDesc = "MARIO BRACKEN", Status = "SUCCESS" }
            //};

            //var testSerialised = JsonConvert.SerializeObject(chartDatas, Formatting.None);

            //return new JsonResult(testSerialised);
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

        public string PlotType()
        {
            List<string> list = new List<string>
            {
                "line",
                "bar"
            };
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

        public interface IChartData
        {
            List<ChartData> GetAll();
        }

    }
}