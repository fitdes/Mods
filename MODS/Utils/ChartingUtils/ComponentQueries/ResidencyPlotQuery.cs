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


            var testList = (from a in context.LiveData1
                            where (a.LiveDataChannelId == 8 || a.LiveDataChannelId == 7)
                            && a.LocationTypeId == 10
                            select a.ChannelValue).Count();


            // Main SQL query
            var response1 = (from a in context.LiveData1
                             join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                             join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                             join d in context.LiveDataChannelNames on a.LiveDataChannelId equals d.LiveDataChannelId
                             where (d.LiveDataChannelName == "Eng_Speed" && a.ChannelValue > 50) || d.LiveDataChannelName == "Eng_TorqueObs"
                             && a.Time > start && a.Time < end
                             group new { a, d } by new
                             {
                                 a.ChannelValue,
                                 d.LiveDataChannelName
                             } into gr1
                             group gr1 by (Math.Floor(Convert.ToDouble(gr1.Key.ChannelValue))) into gr2
                             orderby gr2.Key
                             select new
                             {
                                 Count = gr2.Count(),
                             }).ToList();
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
