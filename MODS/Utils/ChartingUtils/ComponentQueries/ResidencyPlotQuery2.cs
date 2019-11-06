using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using MODS.Utils.TestEngDb;
using System.Data.EntityClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using MODS.Utils.ChartingUtils;
using static MODS.Pages.Services.Charting.DashModel;
using MODS.Pages.Services.Charting;

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public class ResidencyPlotQuery2
    {
        public static EngLinkedResidencySqlResult GenericSelect(TestEngContext context, int engId, DateTime start, DateTime? end)
        {
            if (end == null)
            {
                end = DateTime.Now;
            }

            int torque_chan_id = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == "Eng_TorqueObs")
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault();

            int speed_chan_id = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == "Eng_Speed")
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault();

            // https://stackoverflow.com/questions/49245160/sql-to-linq-with-multiple-join-count-and-left-join
            var subrq = (from d in context.LiveData1
                         join e in context.Eng on d.LocationTypeId equals e.LocationTypeId
                         where e.EngId == engId && e.EngUpdated < d.Time

                         // ensure unique times... cannot count rows anymore!!


                         join c in context.LiveDataChannelNames on d.LiveDataChannelId equals torque_chan_id
                         group d by Math.Floor(Convert.ToDouble(d.ChannelValue / 100)) into trq
                         select new
                         {
                             TrqLo = 100 * trq.Key,
                             TrqHi = 100 + (100 * trq.Key),
                             //Count = trq.Count()
                             Speeds = from sp in trq
                                      where sp.LiveDataChannelId == speed_chan_id
                                      group sp by Math.Floor(Convert.ToDouble(sp.ChannelValue)) into speeds
                                      orderby speeds.Key
                                      select new Speedy
                                      {
                                          SqdLo = 500 * speeds.Key,
                                          SqlHi = 500 + (500 * speeds.Key),
                                          Minutes = speeds.Distinct().Count()
                                      }
                         }).ToList();

            // https://stackoverflow.com/questions/2453823/linq-to-sql-how-to-perform-a-count-on-a-sub-select
            //var subrq2 = (from a in context.LiveData1
            //              join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //              join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //              //join d in context.LiveDataChannelNames on a.LiveDataChannelId equals torque_chan_id
            //              where c.EngId == engId
            //              && c.EngUpdated < a.Time
            //              && start < a.Time
            //              && a.Time < end
            //              //&& a.LiveDataChannelId == speed_chan_id || a.LiveDataChannelId == torque_chan_id
            //              && a.LiveDataChannelId == torque_chan_id
            //              group a by Math.Floor(Convert.ToDouble(a.ChannelValue / 100)) into trq
            //              select new ResidencySqlResult
            //              {
            //                  Torque = $"{100 * trq.Key} <> {100 + (100 * trq.Key)}",
            //                  Speeds = from e in trq
            //                           where e.LiveDataChannelId == speed_chan_id
            //                           group e by Math.Floor(Convert.ToDouble(e.ChannelValue / 100)) into speeds
            //                           select new Speeds
            //                           {
            //                               Speed = $"{500 * speeds.Key} <> {500 + (500 * speeds.Key)}",
            //                               Minutes = speeds.Count()
            //                           }
            //              }).ToList();


            //List<ResidencySqlResult> q2 = from data in context.LiveData1
            //                              join location in context.LocationType on data.LocationTypeId equals location.LocationTypeId
            //                              join eng in context.Eng on location.LocationTypeId equals eng.LocationTypeId
            //                              where data.LiveDataChannelId == speed_chan_id && data.ChannelValue > 50 && start < data.Time && data.Time < end
            //                              && eng.EngId == engId
            //                              && eng.EngUpdated < data.Time
            //                              && data.LiveDataChannelId == torque_chan_id
            //                              && data.LiveDataChannelId == speed_chan_id
            //                              group data by Math.Floor(Convert.ToDouble(data.ChannelValue / 100)) into torqueGroup
            //                              orderby torqueGroup.Key
            //                              select new
            //                              {
            //                                  Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                                  Speeds = from torq in torqueGroup
            //                                           group torq by (Math.Floor(Convert.ToDouble(torq.ChannelValue))
            //                                    }


            EngLinkedResidencySqlResult result = new EngLinkedResidencySqlResult
            {
                //    ResidencySqlResult = query,
                //   EngineId = engId
            };

            return result;
        }

        //List<ResidencySqlResult> query = (from a in context.LiveData
        //                                  join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
        //                                  join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
        //                                  where a.EngSpeed > 50
        //                                  && c.EngId == engId
        //                                  && c.EngUpdated < a.Time
        //                                  && a.Time > start
        //                                  && a.Time < end
        //                                  group a by (Convert.ToInt16(a.EngTorqueObs / 100)) into torqueGroup
        //                                  orderby torqueGroup.Key
        //                                  select new ResidencySqlResult
        //                                  {
        //                                      Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",

        //                                      //Speeds = from d in torqueGroup
        //                                      //         group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
        //                                      //         orderby speed.Key
        //                                      //         select new Speeds
        //                                      //         {
        //                                      //             Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
        //                                      //             Minutes = speed.Count()
        //                                      //         }
        //                                  }).ToList();



        public class ViewModel : TestEngContext // https://stackoverflow.com/questions/33525372/linq-to-sql-multiple-left-join-group-by-left-join-on-same-table-count
        {
            public int engId { get; set; }
            public int loc { get; set; }
            public int speed { get; set; }
            public DateTime start { get; set; }
            public DateTime? end { get; set; }

            public ViewModel(TestEngContext testEng)
            {
                this.LiveData1 = testEng.LiveData1;
                this.LocationType = testEng.LocationType;
                this.Eng = testEng.Eng;

                this.engId = testEng.Eng.Where(e => e.EngId == 38).Count();
                this.loc = testEng.LocationType.Where(l => l.LocationTypeId == 3).Count();
                this.speed = testEng.LiveData1.Where(d => d.LocationTypeId == loc).Count();

            }
        }
    }
}
