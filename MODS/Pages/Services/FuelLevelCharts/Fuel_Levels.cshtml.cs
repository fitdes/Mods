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

namespace MODS.Pages.Services.FuelLevelCharts
{
    [BindProperties]
    public class Fuel_LevelsModel : PageModel
    {
        public string tankNo { get; set; }
        public string channelName { get; set; }
        public JsonResult OnPostGetFuelLevelData()
        {
            List<List<decimal>> result = new List<List<decimal>>();
            DateTime lastDate;
            using (TestEngContext context = new TestEngContext())
            {
                int volumeId = context.FuelTankChannels.Where(x => x.FuelTankChannelsName == "VOLUME").Select(x => x.FuelTankChannelsId).FirstOrDefault();
                int ullageId = context.FuelTankChannels.Where(x => x.FuelTankChannelsName == "ULLAGE").Select(x => x.FuelTankChannelsId).FirstOrDefault();
                lastDate = (DateTime)context.FuelTankLevels.OrderByDescending(x => x.FuelTankLevelsId).Select(x => x.FuelTankDate).FirstOrDefault();
                var volumes = context.FuelTankLevels.Where(x => x.FuelTankDate == lastDate && x.FuelTankChannelsId == volumeId).Select(x => (decimal)x.FuelTankValue).ToList();
                var ullages = context.FuelTankLevels.Where(x => x.FuelTankDate == lastDate && x.FuelTankChannelsId == ullageId).Select(x => (decimal)x.FuelTankValue).ToList();
                //for (int i = 0; i < volumes.Count(); i++)
                //{
                //    result.Add(new fuelLevelsSnapshot
                //    {
                //        tankNo = (int)volumes[i].TankTypeId,
                //        volume = (decimal)volumes[i].FuelTankValue,
                //        ullage = (decimal)ullages[i].FuelTankValue
                //    });
                //}
                result.Add(volumes);
                result.Add(ullages);
            }
            return new JsonResult(JsonConvert.SerializeObject(new List<dynamic>() { result, lastDate.ToString() }));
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