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

        public static List<LiveData> GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {

            List<string> _props = new List<string>();

            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);

            List<LiveData> _SqlResult = context.LiveData
                             .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                             .Select(d => d)
                             .ToList();

            //chartDataGlobal = _SqlResult
            //    .Select(d=> new ChartDataGlobal
            //    {
            //        DateTime = d.Time,
            //        Value = _SqlResult.
            //    })

            // Get field properties
            //_props = context.LiveData.GetType().GetProperties()
            //    .Where(d => d.Name != "Tom")
            //    .Select(d => d.Name)
            //    .ToList();

            //foreach (var prop in context.LiveData.GetType().GetProperties())
            //{
            //    props.Add(prop.Name);
            //}

            //List<ChartDataGlobal> chartDataGlobal = context.LiveData
            //    .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //    .Select(d => new List<string>
            //    {

            //    })
            //    .OrderBy(d => d.DateTime)
            //List<List<string>> _valueArray = new List<List<string>>();

            //foreach (string channel in _props)
            //{
            //    List<string> _values = context.LiveData
            //        .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //        .Select(d => Convert.ToString(d.GetType().GetProperty(channel).GetValue(d, null)))
            //        .ToList();
            //    _valueArray.Add(_values);
            //}

            //List<ChartDataGlobal> chartDataGlobal = context.LiveData
            //    .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //    .Select(d => new ChartData
            //    {
            //        DateTime = d.Time,
            //        Value = new List<string>
            //        { (
            //            foreach (string channel in _props)
            //{
            //    Convert.ToString(d.GetType().GetProperty(channel).GetValue(d, null));
            //}


            //        )},
            //        Label = Convert.ToString(d.LogNo),
            //        Location = Convert.ToString(d.LocationTypeId)
            //    })
            //    .OrderBy(d => d.DateTime)
            //    .ToList<>;

            return _SqlResult;
        }
    }
}
