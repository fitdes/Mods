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

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public class ResidencyPlotQuery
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
            // Fill in Time as now if blank
            end = end == null ? DateTime.Now : end;

            List<ResidencySqlResult> response = new List<ResidencySqlResult>();

            string engineSerial = context.Eng
                .Where(a => a.EngId == engId)
                .Select(a => a.EngNumb)
                .FirstOrDefault();

            int engSpeedChanId = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == "Eng_Speed")
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault(); // 7

            int engTorqueChanId = context.LiveDataChannelNames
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

            // Main SQL query
            var response1 = (from a in context.LiveData1
                             join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                             join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                             //join d in context.LiveDataChannelNames on a.LiveDataChannelId equals d.LiveDataChannelId
                             //where (d.LiveDataChannelName == "Eng_Speed" && a.ChannelValue > 50) || d.LiveDataChannelName == "Eng_TorqueObs"
                             where ((a.LiveDataChannelId == engSpeedChanId && a.ChannelValue > 50) || a.LiveDataChannelId == engTorqueChanId)
                             && a.Time > start && a.Time < end // Time constraints
                             && c.EngId == engId  // Engine constraints
                             group engId by new { a.Time, a.LiveDataChannelId, a.ChannelValue } into grp1
                             //group a by new { a.Time, a.LiveDataChannelId } into grp1
                             //select new
                             //{
                             //    grp1.Key.Time,
                             //    ChanId = grp1.Key.LiveDataChannelId,
                             //    Speed = grp1.GroupBy(d => d.ChannelValue)
                             //    .Select(e => new { Sub = e.Key, Value = e.Count() })
                             //});
                             //group a by a.Time into grp1
                             select new
                             {
                                 TimeKey = grp1.Key,
                                 Data = grp1.Key.ChannelValue
                                 //Torque = grp1.Where(d => d.Time == grp1.Key && d.LiveDataChannelId == engTorqueChanId).Select(e => e.ChannelValue).FirstOrDefault(),
                                 // Speed = grp1.Where(d => d.Time == grp1.Key && d.LiveDataChannelId == engSpeedChanId).Select(e => e.ChannelValue).FirstOrDefault()
                             });

            var cols = (from a in response1
                        select a.TimeKey).Distinct();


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
    }
}
