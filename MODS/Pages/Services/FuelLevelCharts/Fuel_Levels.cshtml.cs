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
            List<string> fuelTypes = new List<string>();
            using (TestEngContext context = new TestEngContext())
            {
                int ullageId = context.FuelTankChannels.Where(x => x.FuelTankChannelsName == "ULLAGE").Select(x => x.FuelTankChannelsId).FirstOrDefault();
                lastDate = (DateTime)context.FuelTankLevels.OrderByDescending(x => x.FuelTankLevelsId).Select(x => x.FuelTankDate).FirstOrDefault();

                // If lastData > 7 days
                string fuelStartDate = DateTime.Now.AddDays(-7).ToShortDateString();
                if (lastDate < DateTime.Now.AddDays(-7))
                {
                    fuelStartDate = lastDate.ToShortDateString();
                }

                for (int tank = 1; tank < 7; tank++)
                {
                    var chartDatas = ChartLinqQueries.GetFuelLevelDataBetween(context, "VOLUME", tank.ToString(), fuelStartDate, DateTime.Now.ToShortDateString());
                    chartData.Add(chartDatas);
                }
                List<decimal> volumes = new List<decimal>();
                foreach (var data in chartData)
                {
                    var lastTankVolume = data.Where(x => x.DateTime == lastDate).Select(x => Convert.ToDecimal(x.Value)).Single();
                    volumes.Add(lastTankVolume);
                }

                var ullages = context.FuelTankLevels.Where(x => x.FuelTankDate == lastDate && x.FuelTankChannelsId == ullageId).Select(x => (decimal)x.FuelTankValue).ToList();

                for (int i = 1; i < 7; i++)
                {
                    var fuelType = context.FuelType.Where(x => x.TankTypeId == i).OrderByDescending(x => x.FuelTypeId).Select(x => x.FuelType1).FirstOrDefault();
                    fuelTypes.Add(fuelType != null ? fuelType : "Unknown");
                }

                result.Add(volumes);
                result.Add(ullages);

            }
            List<string> emptyTimes = calcEmptyTime(chartData);
            return new JsonResult(JsonConvert.SerializeObject(new List<dynamic>() { fuelTypes, emptyTimes, result, lastDate.ToString() }));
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
                double sumX = 0;
                double sumY = 0;
                double sumXX = 0;
                double sumYY = 0;
                double sumXY = 0;
                for (int i = 0; i < tankData.Count(); i++)
                {
                    DateTime tmpx = (DateTime)tankData[i].DateTime;
                    double x = tmpx.Ticks;
                    double y = Convert.ToDouble(tankData[i].Value);

                    sumX += x;
                    sumY += y;
                    sumXX += (x * x);
                    sumYY += (y * y);
                    sumXY += (x * y);
                }

                var grad = ((n * sumXY) - (sumX * sumY)) / ((n * sumXX) - (sumX * sumX));
                var intercept = (sumY / n) - (grad * sumX / n);

                long emptyTicks = (long)(-(intercept) / grad);
                if (emptyTicks < 0)
                {
                    emptyTicks = 0;
                }
                DateTime emptyDate = new DateTime(emptyTicks);
                if (emptyDate < DateTime.Now)
                {
                    emptyDate = DateTime.Now;
                }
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