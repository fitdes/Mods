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
        public static List<ChartData> GetLastValues(TestEngContext context, string column, string locID, int _points)
        {
            List<ChartData> chartDatas = context.LiveData
                .Where(x => x.LocationTypeId == Convert.ToInt16(locID))
                .Select(e => new ChartData
                {
                    DateTime = e.Time,
                    Value = Convert.ToString(e.GetType().GetProperty(column).GetValue(e, null)),
                    Label = Convert.ToString(e.LogNo)
                })
                .TakeTheLastv3(_points)
                .ToList();

            return chartDatas;
        }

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
    }
}
