using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using MODS.Pages.Services.Charting;
using MODS.FormsTablesLib;
using MODS.Tools;
using System.Globalization;
using System.Numerics;

namespace MODS.Pages.Services.FuelLevelCharts
{
    [BindProperties]
    public class Fuel_LevelsModel : PageModel
    {
        public string tankNo { get; set; }
        public string channelName { get; set; }
        public JsonResult OnPostGetFuelLevelData()
        {
            List<List<FuelLevelChartData>> chartData = new List<List<FuelLevelChartData>>();
            List<List<decimal>> result = new List<List<decimal>>();
            DateTime lastDate;
            using (TestEngContext context = new TestEngContext())
            {
                int ullageId = context.FuelTankChannels.Where(x => x.FuelTankChannelsName == "ULLAGE").Select(x => x.FuelTankChannelsId).FirstOrDefault();
                lastDate = (DateTime)context.FuelTankLevels.OrderByDescending(x => x.FuelTankLevelsId).Select(x => x.FuelTankDate).FirstOrDefault();

                for (int tank = 1; tank < 7; tank++)
                {
                    var chartDatas = ChartLinqQueries.GetFuelLevelDataBetween(context, "VOLUME", tank.ToString(), DateTime.Now.AddDays(-7).ToShortDateString(), DateTime.Now.ToShortDateString());
                    chartData.Add(chartDatas);
                }
                List<decimal> volumes = new List<decimal>();
                foreach (var data in chartData)
                {
                    var lastTankVolume = data.Where(x => x.DateTime == lastDate).Select(x => Convert.ToDecimal(x.Value)).Single();
                    volumes.Add(lastTankVolume);
                }

                var ullages = context.FuelTankLevels.Where(x => x.FuelTankDate == lastDate && x.FuelTankChannelsId == ullageId).Select(x => (decimal)x.FuelTankValue).ToList();
                result.Add(volumes);
                result.Add(ullages);
            }
            List<string> emptyTimes = calcEmptyTime(chartData);
            return new JsonResult(JsonConvert.SerializeObject(new List<dynamic>() { emptyTimes, result, lastDate.ToString() }));
        }

        public IActionResult OnPostBindChartData(string column, string locID, string from, string to)
        {
            List<FuelLevelChartData> chartDatas = new List<FuelLevelChartData>();

            using (TestEngContext context = new TestEngContext())
            {
                chartDatas = ChartLinqQueries.GetFuelLevelDataBetween(context, column, locID, from, to);
            }
            return new JsonResult(JsonConvert.SerializeObject(chartDatas, Formatting.None));
        }

        public IActionResult OnPostAddSection(int section, string selectedCell = null)
        {
            string html = string.Empty;
            html += HtmlBuilder.BuildChartConfigOpener(section);

            List<string> channels = new List<string>();
            using (TestEngContext context = new TestEngContext())
            {
                channels = context.FuelTankChannels
                    .Select(a => a.FuelTankChannelsName)
                    .ToList();
            }
            for (int series = 1; series < 4; series++)
            {
                html += HtmlBuilder.BuildSeriesConfig(channels, section, series, selectedCell);
            }
            html += HtmlBuilder.BuildChartConfigCloser(section);
            html += HtmlBuilder.BuildChartAccordion(section);
            return Content(html);
        }

        private List<string> calcEmptyTime(List<List<FuelLevelChartData>> weeksFuelData)
        {
            List<string> list = new List<string>();
            foreach (List<FuelLevelChartData> tankData in weeksFuelData)
            {
                int n = tankData.Count();
                //long sumX = 0;
                //double sumY = 0;
                //double sumXX = 0;
                //double sumYY = 0;
                //double sumXY = 0;
                //for (int i = 0; i < tankData.Count(); i++)
                //{
                //    DateTime tmpx = (DateTime)tankData[i].DateTime;
                //    long x = tmpx.Ticks;
                //    double y = Convert.ToDouble(tankData[i].Value);

                //    sumX += x;
                //    sumY += y;
                //    sumXX += (x * x);
                //    sumYY += (y * y);
                //    sumXY += (x * y);
                //}

                //var ssX = sumXX - ((sumX * sumX) / n);
                //var ssY = sumYY - ((sumY * sumY) / n);

                //var rNumerator = (n * sumXY) - (sumX * sumY);
                //var rDenom = (n * sumXX - (sumX * sumX)) * (n * sumYY - (sumY * sumY));
                //var sCo = sumXY - ((sumX * sumY) / n);

                //var meanX = sumX / n;
                //var meanY = sumY / n;
                //var dblR = rNumerator / Math.Sqrt(rDenom);

                //var rSqu = dblR * dblR;

                //var grad = ((n * sumXY) - (sumX * sumY)) / ((n * sumXX) - (sumX * sumX));
                //var intercept = (sumY - (grad * sumX)) / n;

                //var intercept = meanY - ((sCo / ssX) * meanX);
                //var grad = sCo / ssX;

                //var grad = ((n * sumXY) - (sumX * sumY)) / ((n * sumXX) - (sumX * sumX));
                //var intercept = (sumY / n) - (grad * sumX / n);

                double y1 = Convert.ToDouble(tankData[0].Value);
                double y2 = Convert.ToDouble(tankData[n-1].Value);
                DateTime tmpx1 = (DateTime)tankData[0].DateTime;
                double x1 = tmpx1.Ticks;
                DateTime tmpx2 = (DateTime)tankData[n-1].DateTime;
                double x2 = tmpx2.Ticks;
                var grad = (y2 - y1) / (x2 - x1);
                var intercept = y2 - (grad * x2);

                long emptyTicks = (long)(-(intercept) / grad);
                DateTime emptyDate = new DateTime(emptyTicks);
                list.Add(emptyDate.ToShortDateString());
            }
            return list;
        }

        public class FuelLevelChartData : IEquatable<FuelLevelChartData> // Preventing duplicate results: https://stackoverflow.com/questions/1365748/distinct-not-working-with-linq-to-objects
        {
            public DateTime? DateTime { get; set; }
            public string Value { get; set; }
            public string Label { get; set; }
            public string Location { get; set; }
            public string Channel { get; set; }

            public bool Equals(FuelLevelChartData other)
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
    }
}