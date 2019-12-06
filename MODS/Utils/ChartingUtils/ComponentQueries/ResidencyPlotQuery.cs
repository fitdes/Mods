using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using MODS.Utils.TestEngDb;
using System.Data.EntityClient;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.ChartingUtils;
using static MODS.Pages.Services.Charting.DashModel;
using MODS.Pages.Services.Charting;
using System.Linq.Expressions;
using System.Dynamic;

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public static class ResidencyPlotQuery
    {
        public static List<dynamic> GenericSelect(TestEngContext context, int engId)
        {
            var query = (from a in context.LiveData
                         join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                         join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                         where a.EngSpeed > 50
                         && c.EngId == engId
                         && c.EngUpdated < a.Time
                         group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                         orderby torqueGroup.Key
                         select new
                         {
                             Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                             Speeds = from d in torqueGroup
                                      group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                      orderby speed.Key
                                      select new
                                      {
                                          Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                          Minutes = speed.Count()
                                      }
                         }).ToDynamicList();
            return query;
        }

        public static EngLinkedResidencySqlResult GenericSelect(TestEngContext context, int engId, DateTime start, DateTime? end)
        {
            string _start = start.ToString();
            // Fill in Time as now if blank
            end = end == null ? DateTime.Now : end;

            List<ResidencySqlResult> response = new List<ResidencySqlResult>();

            string engineSerial = context.Eng
                .Where(a => a.EngId == engId)
                .Select(a => a.EngNumb)
                .FirstOrDefault();

            int? engSpeedChanId = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == "Eng_Speed")
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault(); // 7

            int? engTorqueChanId = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == "Eng_TorqueObs")
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault(); // 8

            DateTime startT = DateTime.Now.AddDays(-1);

            //var _lData = context.LiveData1.AsQueryable();
            //var _lType = context.LocationType.AsQueryable();
            //var _eng = context.Eng.AsQueryable();

            //_lData = _lData.Where(x => x.LiveDataChannelId == engTorqueChanId || x.LiveDataChannelId == engSpeedChanId);

            //var ef = context.LiveData1.Where(a => a.Time > start && a.Time < end)
            //    .Select(a => new
            //    {
            //        Torque = a.LiveDataChannelId.a = .LiveData1.Where(a.LiveDataChannelId = engTorqueChanId),

            //    })


            //var testList = (from a in context.LiveData1
            //                where (a.LiveDataChannelId == 8 || a.LiveDataChannelId == 7)
            //                && a.LocationTypeId == 10
            //                select ( gr =>
            //                {
            //                    var trq = (a.LiveDataChannelId == engTorqueChanId);
            //                    var spd = (a.LiveDataChannelId == engSpeedChanId);
            //                    return new
            //                    {
            //                        Torque = trq,
            //                        Speed = spd
            //                    }

            //})
            //group new { a } by new
            //{
            //    a.LiveDataChannelId,
            //    a.ChannelValue
            //} into grp1
            //select new
            //{
            //    TrqGrp = grp1.Key.ChannelValue
            //}
            //select a.ChannelValue).Count();
            int debug = 0;
            // Main SQL query
            //foreach (DateTime Time in context.LiveData1.SelectMany(i => new { i.Time, i.LiveDataChannelId }).Distinct())
            //{

            //}

            //////REF. A:///////DateTime recent = DateTime.Now.AddDays(-2);
            ////////////////////var step0 = context.LiveData1
            ////////////////////    .Where(x => (x.LiveDataChannelId == engSpeedChanId && x.ChannelValue > 50 || x.LiveDataChannelId == engTorqueChanId && x.ChannelValue < 150))
            ////////////////////    .Where(x => x.Time > recent)
            ////////////////////    .GroupBy(x => x.Time)
            ////////////////////    .Select(y => new
            ////////////////////    {
            ////////////////////        Date = y.Key,
            ////////////////////        Torque = y.Where(t => t.LiveDataChannelId == engTorqueChanId).Sum(c => c.ChannelValue),
            ////////////////////        Speed = y.Where(t => t.LiveDataChannelId == engSpeedChanId).Sum(c => c.ChannelValue)
            ////////////////////    }).ToList();


            //DateTime recent = DateTime.Now.AddDays(-2);
            //var step0 = context.LiveData1
            //    .Where(x => (x.LiveDataChannelId == engSpeedChanId && x.ChannelValue > 50 || x.LiveDataChannelId == engTorqueChanId))
            //    .Where(x => x.Time > recent)
            //    //.Where(x => x.LocationTypeId == 10)
            //    //.GroupBy(x => new { x.LiveDataChannelId, x.Time, x.LocationTypeId, x.ChannelValue })// x.Time)
            //    .GroupBy(x => x.Time)
            //    .Select(y => new
            //    {
            //        Date = y.Key,     /// /// /// Group the O-G list of times and speed/torque values here
            //        Torque = y.Where(t => t.LiveDataChannelId == engTorqueChanId).Sum(c => c.ChannelValue), //.Select(t => t.ChannelValue).FirstOrDefault(),
            //        Speed = y.Where(t => t.LiveDataChannelId == engSpeedChanId).Sum(c => c.ChannelValue) //.Select(t => t.ChannelValue).FirstOrDefault()
            //        //Speeds = y.GroupBy(f => f.LiveDataChannelId).Select(m => new { Sub = m.Key, Score = m.Count() })
            //        //                    details = y.GroupBy(y.Where(s => s.LiveDataChannelId == engTorqueChanId).Where(s => s.ChannelValue < 100)).Select(y => new {)
            //        //Details = y.GroupBy(t => t.ChannelValue).Select(z => new
            //        //{
            //        //    SpeedLow = y.Where(x => x.LiveDataChannelId == engSpeedChanId && x.ChannelValue < 3000).Count(),
            //        //    SpeedHigh = y.Where(x => x.LiveDataChannelId == engSpeedChanId && x.ChannelValue >= 3000).Count()
            //        //}).ToList()
            //    });

            //var step00 = from a in context.LiveData1
            //             join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //             join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //             where ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || a.LiveDataChannelId == engTorqueChanId)
            //             && a.Time > start && a.Time < end // Time constraints
            //             && c.EngId == engId  // Engine constraints
            //             group a by a.Time into Timed
            //             select new
            //             {
            //                 Date = Timed.Key,     /// /// /// Group the O-G list of times and speed/torque values here
            //                 Torque = Timed.Where(t => t.LiveDataChannelId == engTorqueChanId).Sum(c => c.ChannelValue), //.Select(t => t.ChannelValue).FirstOrDefault(),
            //                 Speed = Timed.Where(t => t.LiveDataChannelId == engSpeedChanId).Sum(c => c.ChannelValue)
            //             };



            //var step001 = (from a in context.LiveData1
            //                   //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //               join c in context.Eng on a.LocationTypeId equals c.LocationTypeId
            //               where ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || a.LiveDataChannelId == engTorqueChanId)
            //               && a.Time > start && a.Time < end // Time constraints
            //               && c.EngId == engId
            //               group a by a.LogNo into Logs
            //               select Logs)// Engine constraints
            //              .ToLookup(a => a.Key);

            //var step002 = (from a in context.LiveData1
            //               where ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || a.LiveDataChannelId == engTorqueChanId)
            //               && a.Time > start && a.Time < end // Time constraints
            //                                                 //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //               join c in context.Eng on a.LocationTypeId equals c.LocationTypeId
            //               where c.EngId == engId
            //               group a by a.LogNo into Logs
            //               select Logs)// Engine constraints
            //              .ToLookup(a => a.Key);

            //    //.GroupBy(x => new { x.LiveDataChannelId, x.Time, x.LocationTypeId, x.ChannelValue })// x.Time)

            //var step003 = context.LiveData1
            //    .Where(d => d.Time >= start && d.Time <= end)
            //    .Join(context.LocationType,
            //    lData => lData.LocationTypeId,
            //    location => location.LocationTypeId,
            //    (lData, location) => new { LData = lData, Location = location })
            //    .Where(ldataAndlocation => ldataAndlocation.LData.LocationTypeId == ldataAndlocation.Location.LocationTypeId)
            //    .Select(d => new
            //    {
            //        d.Location.LiveData1.Count
            //    });

            //response = (from a in step001
            //            group a by (Convert.ToInt16(a.Torque / 100)) into torqueGroup
            //            orderby torqueGroup.Key
            //            select new ResidencySqlResult
            //            {
            //                TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                TorqueMin = 100 * torqueGroup.Key,
            //                TorqueMax = 100 + (100 * torqueGroup.Key),
            //                Speeds = (from d in torqueGroup
            //                          group d by (Math.Floor(Convert.ToDouble(d.Speed / 500))) into speedGroup
            //                          orderby speedGroup.Key
            //                          select new Speeds
            //                          {
            //                              SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
            //                              SpeedMin = 500 * (int)speedGroup.Key,
            //                              SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                              Minutes = speedGroup.Count()
            //                          })
            //            }).ToList();

            //var testing = (from a in context.LiveData1
            //               where a.Time > start && a.Time < end
            //               && ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            //               join b in context.Eng on a.LocationTypeId equals b.LocationTypeId
            //               where b.EngId == engId
            //               group a by a.Time into timed
            //               select new
            //               {
            //                   Torque = (timed.Key.Value where ,
            //                   Values = from c in
            //                   {
            //                       Torque = async
            //                   }

            //               }
            //               select new
            //               {
            //                   a.Time,
            //                   a.ChannelValue,
            //                   a.LiveDataChannelId
            //               });

            //var speedRows = (from a in context.LiveData1
            //                 where a.Time > start && a.Time < end && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50)
            //                 where a.LocationTypeId == 3

            //                 //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //                 //join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //                 //where c.EngId == engId
            //                 select new
            //                 {
            //                     a.Time,
            //                     a.ChannelValue,
            //                     a.LocationTypeId
            //                 });

            debug = 1;
            //var rows = (from a in context.LiveData1
            //            where a.Time > start && a.Time < end // && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50)
            //            where a.LocationTypeId == 3

            //            //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //            //join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //            //where c.EngId == engId
            //            select new
            //            {
            //                a.Time,
            //                speed = from b in context.LiveData1 where (b.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50) select b.ChannelValue,
            //                torque = from b in context.LiveData1 where (b.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100) select b.ChannelValue,
            //                a.LocationTypeId
            //            }).ToList();

            //var torqueRows = (from a in context.LiveData1
            //                  where a.Time > start && a.Time < end && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100)
            //                  where a.LocationTypeId == 3
            //                  //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //                  //join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //                  //where c.EngId == engId
            //                  select new
            //                  {
            //                      a.Time,
            //                      a.ChannelValue,
            //                      a.LocationTypeId
            //                  });

            var speedRows = (from a in context.LiveData1
                             where a.Time > start && a.Time < end // && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50)
                             where a.LocationTypeId == 3

                             //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                             //join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                             //where c.EngId == engId
                             select new
                             {
                                 a.Time,
                                 value = (from b in context.LiveData1 where (b.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50) select a.ChannelValue).FirstOrDefault(),
                                 a.LocationTypeId
                             });

            var torqueRows = (from a in context.LiveData1
                              where a.Time > start && a.Time < end // && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100)
                              where a.LocationTypeId == 3
                              //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                              //join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                              //where c.EngId == engId
                              select new
                              {
                                  a.Time,
                                  value = (from b in context.LiveData1 where (b.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100) select a.ChannelValue).FirstOrDefault(),
                                  a.LocationTypeId
                              });


            var rows = speedRows.Join(torqueRows, arg => arg.Time, arg => arg.Time,
                (speed, torque) => new { Id = speed.Time, Speed = speed.value, Torque = torque.value });

            //var rows = (from a in context.LiveData1
            //            where a.Time > start && a.Time < end // && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50)
            //            where a.LocationTypeId == 3

            //            //join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //            //join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //            //where c.EngId == engId
            //            select new
            //            {
            //                a.Time,

            //                torque = from b in context.LiveData1 where (b.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100) select b.ChannelValue,
            //                speed = from b in context.LiveData1 where (b.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50) select b.ChannelValue,

            //                a.LocationTypeId
            //            }).ToList();

            debug = 1;

            response = (from a in rows
                        group a by (Convert.ToInt16(a.Torque) / 100) into torqueGroup
                        orderby torqueGroup.Key
                        select new ResidencySqlResult
                        {
                            TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                            TorqueMin = 100 * torqueGroup.Key,
                            TorqueMax = 100 + (100 * torqueGroup.Key),
                            Speeds = (from d in torqueGroup
                                      group d by (Math.Floor((Convert.ToDouble(d.Speed)) / 500)) into speedGroup
                                      orderby speedGroup.Key
                                      select new Speeds
                                      {
                                          SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
                                          SpeedMin = 500 * (int)speedGroup.Key,
                                          SpeedMax = 500 + (500 * (int)speedGroup.Key),
                                          Minutes = speedGroup.Count()
                                      })
                        }).ToList();

            //group a by a.Time into Timed
            //select new
            //{
            //    Date = Timed.Key,     /// /// /// Group the O-G list of times and speed/torque values here
            //    Torque = Timed.Where(t => t.LiveDataChannelId == engTorqueChanId).Sum(c => c.ChannelValue), //.Select(t => t.ChannelValue).FirstOrDefault(),
            //    Speed = Timed.Where(t => t.LiveDataChannelId == engSpeedChanId).Sum(c => c.ChannelValue)
            //};

            debug = 1;


            //var step1 = step0.GroupBy(x => x.Torque / 100)
            //    .Select(xy => new
            //    {
            //        Torque = 100 * xy.Key,
            //        Speeds = xy.GroupBy(xz => xz.Speed / 500)
            //        .Select(yy => new
            //        {
            //            Speed = 500 * yy.Key,
            //            Mins = yy.Count()
            //        })
            //    });

            //foreach (var entry in context.LiveData1.GroupBy(line => line.Time)

            //    .Select(group => new
            //    {
            //        Metric = group.Key,
            //        Count = group.Count()
            //    })
            //    .OrderBy(x => x.Metric).ToList()) ;

            debug = 1;

            //var step1 = (from a in context.LiveData1
            //             join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //             join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //             //join d in context.LiveDataChannelNames on a.LiveDataChannelId equals d.LiveDataChannelId
            //             //where (d.LiveDataChannelName == "Eng_Speed" && a.ChannelValue > 50) || d.LiveDataChannelName == "Eng_TorqueObs"
            //             where ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || a.LiveDataChannelId == engTorqueChanId)
            //             && a.Time > start && a.Time < end // Time constraints
            //             && c.EngId == 6  // Engine constraints
            //             group a by new { a.Time, a.LiveDataChannelId, a.ChannelValue, a.LocationTypeId, c.EngId } into grp1
            //             //orderby grp1.Key.Time
            //             select new
            //             {
            //                 TimeKey = grp1.Key,
            //                 //ChanId = grp1.Key.LiveDataChannelId,
            //                 //Value = grp1.Key.ChannelValue,
            //                 Trq = grp1.Where(x => x.LiveDataChannelId == engTorqueChanId).Select(x => x.ChannelValue.Value), //.Select(x => x.ChannelValue).Count(x => x != null),
            //                 Speed = grp1.Where(x => x.LiveDataChannelId == engSpeedChanId).Select(x => x.ChannelValue.Value), // && x.ChannelValue < 1000).Count()
            //                 Count = grp1.Count()   //TrqTest = grp1.Where(x => x.LiveDataChannelId == engTorqueChanId).Count(), //.Sum(x => x.ChannelValue),
            //                                        //SpdTest = grp1.Where(x => x.LiveDataChannelId == engSpeedChanId).Select(x => x.ChannelValue).Count() //grp1.Where(grp1.Key.LiveDataChannelId == engTorqueChanId).
            //                                        //Torque = grp1.Where(d => d.Time == grp1.Key && d.LiveDataChannelId == engTorqueChanId).Select(e => e.ChannelValue).FirstOrDefault(),
            //                                        // Speed = grp1.Where(d => d.Time == grp1.Key && d.LiveDataChannelId == engSpeedChanId).Select(e => e.ChannelValue).FirstOrDefault()
            //             }).ToList();



            //ILookup<DateTime, string> lookup =
            //    step1.ToLookup(p=> p.)

            //var step2 = step1
            //    .GroupBy(a => a.Trq)
            //    .Select(b => new
            //    {
            //        Torque = b.Key,
            //        SpeedLow = b.Where(a => a.Speed < Convert.ToDecimal(2500)).Sum(a => a.Count),
            //        SpeedHigh = b.Where(a => a.Speed > 2500).Sum(a => a.Count)
            //    });

            //https://stackoverflow.com/questions/35745186/c-sharp-linq-rows-to-column
            //group engId by new { a.Time, a.LiveDataChannelId, a.ChannelValue } into grp1
            //                 select new
            //                 {
            //                     TimeKey = grp1.Key,
            //                     ChanId = grp1.Key.LiveDataChannelId,
            //                     Value = grp1.Key.ChannelValue //grp1.Where(grp1.Key.LiveDataChannelId == engTorqueChanId).
            //                 }).ToArray();
            //
            //var pivArray = ToPivotArray(response1, i => i.ChanId, i => i.TimeKey, items => items.Any() ? items.FirstOrDefault().Value : null);

            debug = 2;


            //var resp2= (from a in context.LiveData1
            //            join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //            join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //            where ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || a.LiveDataChannelId == engTorqueChanId)
            //            && a.Time > start && a.Time < end // Time constraints
            //            && c.EngId == engId  // Engine constraints




            //.GroupBy(x => new { x.LiveDataChannelId })
            //.Select(x => new
            //{
            //    Speed = x.Where(z => z.LiveDataChannelId == engSpeedChanId).Select(y => y.ChannelValue).FirstOrDefault(),
            //    Torque = x.Where(z => z.LiveDataChannelId == engTorqueChanId).Select(y => y.ChannelValue).FirstOrDefault()
            //});

            //group a by new { a.LiveDataChannelId, a.ChannelValue } into part1
            //                 orderby part1.Key ascending
            //                 //group a by new { a.ChannelValue } into resp1
            //                 //group a by (Convert.ToInt16(a.ChannelValue where (a.LiveDataChannelId == engTorqueChanId) / 100)) into torqueGroup
            //select new
            //                 {
            //                     aT = part1.Count(x => x.LiveDataChannelId == engTorqueChanId),
            //                     groupId = part1.Key,
            //                     Torq = part1.Count(a => a.LiveDataChannelId == engTorqueChanId),
            //                     Speed = part1.Count(a => a.LiveDataChannelId == engSpeedChanId)
            //                 });
            ////select new { a.LiveDataChannelId, a.ChannelValue, a.Time })
            //select new List<Tuple<int?, decimal?, DateTime?>>()
            //{
            //    Tuple.Create(a.LiveDataChannelId, a.ChannelValue, a.Time)
            //    //Torque = x.Where(x.LiveDataChannelId == engTorqueChanId).Select(y => y.

            //}).ToList();

            //var response2 = from a in response1
            //                select new
            //                {
            //                    Torque = response1.Where(a.)
            //                }

            //select new SimpleLiveData1
            //{
            //    ChanId = a.LiveDataChannelId,
            //    Value = a.ChannelValue,
            //    Time = a.Time
            //}
            //;



            //select (x => new
            //{
            //    RowData = new List<Tuple<int?, decimal?>>()
            //    {
            //        Tuple.Create(a.LiveDataChannelId, a.ChannelValue)
            //    }
            //})


            //var response2 = response1.Select(x => new
            //{
            //    RowData = new List<Tuple<string, string, int>>()
            //    {
            //        Tuple.Create(x.Value, x.)
            //    }
            //})


            //group new { a, d } by new
            //{
            //    a.ChannelValue,
            //    d.LiveDataChannelName
            //} into gr1
            //group gr1 by (Math.Floor(Convert.ToDouble(gr1.Key.ChannelValue))) into gr2
            //orderby gr2.Key
            //select new
            //{
            //    Count = gr2.Count(),
            //}).ToList();



            //var response1 = (from a in context.LiveData1
            //                 join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //                 join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //                 join d in context.LiveDataChannelNames on a.LiveDataChannelId equals d.LiveDataChannelId
            //                 where (d.LiveDataChannelName == "Eng_Speed" && a.ChannelValue > 50) || d.LiveDataChannelName == "Eng_TorqueObs"
            //                 && a.Time > start && a.Time < end

            //                 //let trqCol = a.ChannelValue
            //                 //where (a.LiveDataChannelId == engTorqueChanId)
            //                 //let spdCol = a.ChannelValue
            //                 //where a.LiveDataChannelId == engSpeedChanId
            //                 group a by new
            //                 {
            //                     Torque = trqCol,
            //                     Speed = spdCol,
            //                     ThisTime = a.Time
            //                 } into trqGrp
            //                 //group end by new { a.LiveDataChannelId, a.ChannelValue } into grp
            //                 //group end by string.Format("{0}", join e in context.LiveData1 on a.ChannelValue) into groupOne
            //                 select new
            //                 {
            //                     ChanId = trqGrp.Key.LiveDataChannelId,
            //                     Val = trqGrp.Key.ChannelValue,
            //                     TheTime = trqGrp.Key.Time
            //                     //grp.Key.LiveDataChannelId,
            //                     //grp.Key.ChannelValue,
            //                     //Count = grp.Count()
            //                 }).ToList();

            // Main SQL query
            //response = (from a in context.LiveData1
            //            join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //            join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //            where a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50
            //            && a.Time > start && a.Time < end
            //            && c.EngId == engId
            //            group a by (Convert.ToInt16(a.EngTorqueObs / 100)) into torqueGroup
            //            orderby torqueGroup.Key
            //            select new ResidencySqlResult
            //            {
            //                TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                TorqueMin = 100 * torqueGroup.Key,
            //                TorqueMax = 100 + (100 * torqueGroup.Key),
            //                Speeds = from d in torqueGroup
            //                         group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speedGroup
            //                         orderby speedGroup.Key
            //                         select new Speeds
            //                         {
            //                             SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
            //                             SpeedMin = 500 * (int)speedGroup.Key,
            //                             SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                             Minutes = speedGroup.Count()
            //                         }
            //            }).ToList();

            // Put into final structure
            EngLinkedResidencySqlResult result = new EngLinkedResidencySqlResult
            {
                ResidencySqlResult = response,
                EngineId = engId,
                EngineSerial = engineSerial
            };

            return result;
        }

        public static dynamic[] ToPivotArray<T, TColumn, TRow, TData>(
    this IEnumerable<T> source,
    Func<T, TColumn> columnSelector,
    Expression<Func<T, TRow>> rowSelector,
    Func<IEnumerable<T>, TData> dataSelector)
        {

            var arr = new List<object>();
            var cols = new List<string>();
            String rowName = ((MemberExpression)rowSelector.Body).Member.Name;
            var columns = source.Select(columnSelector).Distinct();

            cols = (new[] { rowName }).Concat(columns.Select(x => x.ToString())).ToList();

            var rows = source.GroupBy(rowSelector.Compile())
                             .Select(rowGroup => new
                             {
                                 Key = rowGroup.Key,
                                 Values = columns.GroupJoin(
                                     rowGroup,
                                     c => c,
                                     r => columnSelector(r),
                                     (c, columnGroup) => dataSelector(columnGroup))
                             }).ToArray();

            foreach (var row in rows)
            {
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Key);
                var obj = GetAnonymousObject(cols, items);
                arr.Add(obj);
            }
            return arr.ToArray();
        }

        private static dynamic GetAnonymousObject(IEnumerable<string> columns, IEnumerable<object> values)
        {
            IDictionary<string, object> eo = new ExpandoObject() as IDictionary<string, object>;
            int i;
            for (i = 0; i < columns.Count(); i++)
            {
                eo.Add(columns.ElementAt<string>(i), values.ElementAt<object>(i));
            }
            return eo;
        }
    }


}
