using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.Utils.TestEngDb;
using static MODS.Pages.Services.Charting.DashModel;

namespace MODS.Tools
{
    public class ChartLinqQueries
    {
        public static List<ChartData> GetDataBetween(TestEngContext context, string column, string locID, string from, string to)
        {
            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);
            List<ChartData> chartDatas = context.LiveData
                .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                .Select(d => new ChartData
                {
                    DateTime = d.Time,
                    Value = Convert.ToString(d.GetType().GetProperty(column).GetValue(d, null)),
                    Label = Convert.ToString(d.LogNo),
                    Location = Convert.ToString(d.LocationTypeId)
                })
                .OrderBy(d => d.DateTime)
                .ToList();
            return chartDatas;
        }

        public static List<ChartDataGlobal> GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {
            List<ChartDataGlobal> chartDataGlobal = new List<ChartDataGlobal>();
            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);
            List<string> props = new List<string>();

            props = context.LiveData.GetType().GetProperties()
                .Where(d => d.Name != "Tom")
                .Select(d => d.Name)
                .ToList();

            // Get field properties
            foreach (var prop in context.LiveData.GetType().GetProperties())
            {

                props.Add(prop.Name);
            }

            //List<ChartData> chartDatas = context.LiveData
            //    .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //    .Select(d => new ChartData
            //    {
            //        DateTime = d.Time,
            //        Value = new List<string> { Convert.ToString(d.GetType().GetProperty(column).GetValue(d, null)) },
            //        Label = Convert.ToString(d.LogNo),
            //        Location = Convert.ToString(d.LocationTypeId)
            //    })
            //    .OrderBy(d => d.DateTime)
            //    .ToList<>;

            return chartDataGlobal;
        }
    }
}
