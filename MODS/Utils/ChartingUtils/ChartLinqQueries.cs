using System;
using System.Collections.Generic;
using System.Linq;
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

        public static List<List<string>> GetResidencyData(TestEngContext context, string locID, string engID)
        {
            List<string> bin01 = new List<string>(); // 0 - 500

            int _locId = Convert.ToInt16(locID);
            int _engId = Convert.ToInt16(engID);

            double[] torqueBuckets = { -100, 0, 100, 200, 300, 400, 500, 600, 700, 800, 900, 1000, 1100 };
            double[] speedBuckets = { 0, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 4500, 5000, 5500, 6000, 6500, 7000 };

            var rangePairs = torqueBuckets.Select((r, i) => new { Range = r, Index = i }).ToList();

            var query = from a in context.LiveData
                        join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                        join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                        where
                        a.LocationTypeId == _locId
                        && c.EngId == _engId
                        && c.EngUpdated < Convert.ToDateTime("10/2/2051")
                        && Convert.ToDouble(a.EngSpeed) > Convert.ToDouble("10")
                        && Convert.ToDouble(a.EngSpeed) < Convert.ToDouble("1000")
                        group a by a.EngTorqueObs into d
                        select new { Count = d.Count(), Value = d.Key };


            var groupings = query.GroupBy(x => torqueBuckets.First(torqueBucket => (decimal?)torqueBucket >= x.Value));

            //select new
            //{
            //    Torque = string.Concat(Convert.ToString(torqueBuckets[0]), " <> ", Convert.ToString(torqueBuckets[1])),
            //    //                            Convert.ToString(string.Concat(Convert.ToString(speedBuckets[0]), " <> ", Convert.ToString(speedBuckets[1]))) = d.Count(e=>e.EngTorqueObs > torqueBuckets[0] & e=>e.EngTorqueObs < torqueBuckets[1])
            //    col1 = d.Count(e => e.EngTorqueObs >= (decimal?)speedBuckets[0] && e.EngTorqueObs <= (decimal?)speedBuckets[1]),
            //    col2 = d.Count(e => e.EngTorqueObs >= (decimal?)speedBuckets[1] && e.EngTorqueObs <= (decimal?)speedBuckets[2])

            //};

            //select Torque, [0 <> 100];
            //{
            //    bin01 = tempGroup
            //        };


            //var query = context.LiveData
            //    .Select(

            //bin01 = context.LiveData
            //    .Where(a=>a.LocationTypeId == _locId)
            //    .Where
            //    .Select()

            return null;
        }
    }
}
