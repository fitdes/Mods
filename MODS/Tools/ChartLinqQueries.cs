using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.Utils.TestEngDb;
using MODS.Tools;
using static MODS.Pages.Services.Charting.DashModel;
using System.Reflection;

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

        public static List<LiveData> GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {
            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);

            // Get data
            List<LiveData> _SqlResult = context.LiveData
                             .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                             .Select(d => d)
                             .OrderBy(d => d.Time)
                             .ToList();

            return _SqlResult;
        }
    }
}
