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
            int chanId = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == column)
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault();

            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);
            List<ChartData> chartDatas = context.LiveData1
                .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId && d.LiveDataChannelId == chanId)
                .Select(d => new ChartData
                {
                    DateTime = d.Time,
                    Value = Convert.ToString(d.ChannelValue),
                    Label = Convert.ToString(d.LogNo),
                    Location = Convert.ToString(d.LocationTypeId),
                    Channel = context.LiveDataChannelNames.Where(a => a.LiveDataChannelId == chanId).Select(a => a.LiveDataChannelName).FirstOrDefault()
                })
                .Distinct()
                .OrderBy(d => d.DateTime)
                .ToList();

            return chartDatas;
        }

        public static List<ChartData> GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {
            TestEngContext testEngContext = new TestEngContext();
            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);
            List<ChartData> chartDatas = context.LiveData1
                .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                .Select(d => new ChartData
                {
                    DateTime = d.Time,
                    Value = Convert.ToString(d.ChannelValue),
                    Label = Convert.ToString(d.LogNo),
                    Location = Convert.ToString(d.LocationTypeId),
                    Channel = context.LiveDataChannelNames.Where(a => a.LiveDataChannelId == d.LiveDataChannelId).Select(a => a.LiveDataChannelName).FirstOrDefault()
                })
                .OrderBy(d => d.DateTime)
                .ToList();

            return chartDatas;
        }

        public class Range
        {
            public double Start { get; set; }
            public double End { get; set; }

            public Range(double start, double end)
            {
                this.Start = start;
                this.End = end;
            }
        }

        public static string GetResidencyData(TestEngContext context, string locID, string engID)
        {
            //    List<string> bin01 = new List<string>(); // 0 - 500

            //    int _locId = Convert.ToInt16(locID);
            //    int _engId = Convert.ToInt16(engID);

            //    int[] torqueBuckets = { -100, 0, 100, 200, 300, 400, 500, 600, 700, 800, 900, 1000, 1100 };
            //    int[] speedBuckets = { 50, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 4500, 5000, 5500, 6000, 6500, 7000 };



            //    //  var rangePairs = torqueBuckets.Select((r, i) => new { Range = r, Index = i }).ToList();

            //    //var query = from a in context.LiveData
            //    //            join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //    //            join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //    //            where
            //    //            a.LocationTypeId == _locId
            //    //            && c.EngId == _engId
            //    //            && c.EngUpdated < Convert.ToDateTime("10/2/2051")
            //    //            && Convert.ToDouble(a.EngSpeed) > Convert.ToDouble("10")
            //    //            && Convert.ToDouble(a.EngSpeed) < Convert.ToDouble("1000")
            //    //            group new { a.EngSpeed, a.EngTorqueObs } by (a.EngTorqueObs == 0 ? 0 : ((int)a.EngTorqueObs / 100)) into TorqueGroup
            //    //            orderby TorqueGroup.Key
            //    //            select TorqueGroup;

            //    // v1 ~ 2.5 mins
            //    //var query = from a in context.LiveData
            //    //            where a.LocationTypeId == _locId
            //    //            join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //    //            join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //    //            where c.EngId == _engId
            //    //            && c.EngUpdated < a.Time
            //    //            group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //    //            orderby torqueGroup.Key
            //    //            select new
            //    //            {
            //    //                Torque = $"({100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)})",
            //    //                Zero = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[0] && (int)a.EngSpeed < speedBuckets[1]).Distinct().Count(),
            //    //                One = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[1] && (int)a.EngSpeed < speedBuckets[2]).Distinct().Count(),
            //    //                Two = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[2] && (int)a.EngSpeed < speedBuckets[3]).Distinct().Count(),
            //    //                Three = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[3] && (int)a.EngSpeed < speedBuckets[4]).Distinct().Count(),
            //    //                Four = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[4] && (int)a.EngSpeed < speedBuckets[5]).Distinct().Count(),
            //    //                Five = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[5] && (int)a.EngSpeed < speedBuckets[6]).Distinct().Count(),
            //    //                Six = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[6] && (int)a.EngSpeed < speedBuckets[7]).Distinct().Count(),
            //    //                Seven = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[7] && (int)a.EngSpeed < speedBuckets[8]).Distinct().Count(),
            //    //                Eight = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[8] && (int)a.EngSpeed < speedBuckets[9]).Distinct().Count(),
            //    //                Nine = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[9] && (int)a.EngSpeed < speedBuckets[10]).Distinct().Count(),
            //    //                Ten = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[10] && (int)a.EngSpeed < speedBuckets[11]).Distinct().Count(),
            //    //                Eleven = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[11] && (int)a.EngSpeed < speedBuckets[12]).Distinct().Count(),
            //    //                Twelve = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[12] && (int)a.EngSpeed < speedBuckets[13]).Distinct().Count(),
            //    //                Thirteen = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[13] && (int)a.EngSpeed < speedBuckets[14]).Distinct().Count(),
            //    //                Fourteen = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[14] && (int)a.EngSpeed < speedBuckets[15]).Distinct().Count(),
            //    //                Fifteen = torqueGroup.Where(a => (int)a.EngSpeed >= speedBuckets[15] && (int)a.EngSpeed < speedBuckets[16]).Distinct().Count()
            //    //            };

            //    // v2 / Toms_4 ~ 1.692 secs
            //    var query = (from a in context.LiveData
            //                 join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //                 join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //                 where a.LocationTypeId == _locId
            //                 && a.EngSpeed > 50
            //                 && c.EngId == _engId
            //                 && c.EngUpdated < a.Time
            //                 group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //                 orderby torqueGroup.Key
            //                 select new
            //                 {
            //                     Torque = $"({100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)})",
            //                     Speeds = from d in torqueGroup
            //                              group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
            //                              orderby speed.Key
            //                              select new
            //                              {
            //                                  Speed = $"({500 * speed.Key} <> {500 + (500 * speed.Key)})",
            //                                  Minutes = speed.Count()
            //                              }
            //                 }).ToList();

            //    //var Residencies = query.ToList();

            //    List<List<ChartDataGeneric>> ResidencyData = new List<List<ChartDataGeneric>>();

            //    foreach (var _torqueGroup in query)
            //    {
            //        string _TorqueBracket = _torqueGroup.Torque;

            //        List<ChartDataGeneric> _speeds = new List<ChartDataGeneric>();

            //        foreach (var SpeedRes in _torqueGroup.Speeds)
            //        {
            //            _speeds.Add(
            //                new ChartDataGeneric
            //                {
            //                    Name = SpeedRes.Speed.ToString(),
            //                    Value = SpeedRes.Minutes.ToString()
            //                }
            //                );
            //        }
            //        ResidencyData.Add(
            //            _speeds
            //            );
            //    }

            //    ResidencyData.Add{
            //        new List<string>
            //        {

            //        }
            //        }
            //}

            //int qwe = 1;

            //// v2.1 ~ 12.133
            ////var query =
            ////    from a in context.LiveData
            ////            join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            ////            join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            ////            where
            ////            a.LocationTypeId == _locId
            ////            && Convert.ToDouble(a.EngSpeed) > Convert.ToDouble(50)
            ////            && c.EngId == _engId
            ////            && c.EngUpdated < a.Time
            ////            group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            ////            orderby torqueGroup.Key
            ////            select new
            ////            {
            ////                Torque = $"({100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)})",
            ////                Zero = torqueGroup.Distinct().Select(a => (int)a.EngSpeed >= speedBuckets[0] && (int)a.EngSpeed < speedBuckets[1]).Count()
            ////            };

            //// v6 (in line with sql statement files)
            ////var query = from a in context.LiveData
            ////            join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            ////            join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            ////            where
            ////            a.LocationTypeId == _locId
            ////            && Convert.ToDouble(a.EngSpeed) > Convert.ToDouble(50)
            ////            && c.EngId == _engId
            ////            && c.EngUpdated < a.Time
            ////            group a by new { a.EngTorqueObs, a.EngSpeed } into torqueGroup
            ////            orderby torqueGroup.Key.EngTorqueObs
            ////            group torqueGroup by (Math.Floor(Convert.ToDouble(torqueGroup.Key.EngSpeed / 500))) into speedGroup
            ////            select new
            ////            {
            ////                Torque = $"({100 * speedGroup.Key} <> {100 + (100 * speedGroup.Key)})",
            ////                test = speedGroup.Distinct().Count(d => d. >= speedBuckets[0] && d.EngSpeed < speedBuckets[1])
            ////                //Zero = torqueGroup.Distinct().Select(a => (int)a.EngSpeed >= speedBuckets[0] && (int)a.EngSpeed < speedBuckets[1]).Count()
            ////                //Speed = from e in torqueGroup
            ////                //        group e by (Math.Floor(Convert.ToDouble(e.Key))) into speed
            ////                //        orderby speed.Key
            ////                //        select new
            ////                //        {
            ////                //            Speed = $"({500 * speed.Key} <> {500 + (500 * speed.Key)})",
            ////                //            Minutes = speed.Distinct().Count()
            ////                //        }
            ////            };






            ////from a in context.LiveData
            ////join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            ////join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            ////where
            ////a.LocationTypeId == _locId
            ////&& Convert.ToDouble(a.EngSpeed) > Convert.ToDouble(50)
            ////&& c.EngId == _engId
            ////&& c.EngUpdated < a.Time
            ////group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            ////orderby torqueGroup.Key
            ////select new
            ////{
            ////    Torque = $"({100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)})",
            ////    Zero = torqueGroup.Distinct().Select(a => (int)a.EngSpeed >= speedBuckets[0] && (int)a.EngSpeed < speedBuckets[1]).Count()
            ////};

            ////group Convert.ToInt16(a.EngSpeed) by speedBuckets into SpeedGroup

            ////select new { Cat = SpeedGroup.Key, Count = SpeedGroup. };


            ////var query2 = from a in context.LiveData
            ////             join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            ////             join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            ////             where
            ////             a.LocationTypeId == _locId
            ////             && c.EngId == _engId
            ////             && c.EngUpdated < DateTime.Now
            ////             && Convert.ToDouble(a.EngSpeed) > Convert.ToDouble(50)
            ////             select a;




            ////group a by torqueBuckets.Where(x => a.EngTorqueObs >= x)
            ////.DefaultIfEmpty().Last();

            ////foreach (var group in query)
            ////{
            ////    Console.WriteLine("{0}: {{{1}}}", group.Key,
            ////        string.Join(", ", group));
            ////}


            ////Console.WriteLine(query.LongCount());

            ////foreach (var TorqGrup in query)
            ////{
            ////    foreach (var item in TorqGrup)
            ////    {

            ////        Console.WriteLine($"item.EngTorqueObs");
            ////    }
            ////}


            ////where a.EngTorqueObs >= torqueBuckets[0] && a.EngTorqueObs <= torqueBuckets[1]
            ////group a by a.EngTorqueObs into d
            ////where a.EngTorqueObs >= torqueBuckets[1] && a.EngTorqueObs <= torqueBuckets[2]
            ////group a by a.EngTorqueObs into e
            ////select new { Count = d.Count(), Value = d.Key };


            ////var groupings = query.GroupBy(x => torqueBuckets.First(torqueBucket => (decimal?)torqueBucket >= x.Value));

            ////select new
            ////{
            ////    Torque = string.Concat(Convert.ToString(torqueBuckets[0]), " <> ", Convert.ToString(torqueBuckets[1])),
            ////    //                            Convert.ToString(string.Concat(Convert.ToString(speedBuckets[0]), " <> ", Convert.ToString(speedBuckets[1]))) = d.Count(e=>e.EngTorqueObs > torqueBuckets[0] & e=>e.EngTorqueObs < torqueBuckets[1])
            ////    col1 = d.Count(e => e.EngTorqueObs >= (decimal?)speedBuckets[0] && e.EngTorqueObs <= (decimal?)speedBuckets[1]),
            ////    col2 = d.Count(e => e.EngTorqueObs >= (decimal?)speedBuckets[1] && e.EngTorqueObs <= (decimal?)speedBuckets[2])

            ////};

            ////select Torque, [0 <> 100];
            ////{
            ////    bin01 = tempGroup
            ////        };


            ////var query = context.LiveData
            ////    .Select(

            ////bin01 = context.LiveData
            ////    .Where(a=>a.LocationTypeId == _locId)
            ////    .Where
            ////    .Select()
            //string hfaoifs = query.ToString();

            return null;
        }
    }
}
