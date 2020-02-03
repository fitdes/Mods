using System;
using System.Collections.Generic;
using System.Linq;
//using System.Linq.Dynamic.Core;
using MODS.Utils.TestEngDb;
using MODS.Pages.Services.Charting;
using System.Data.Objects;

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public static class ResidencyPlotQuery
    {
        public static EngLinkedResidencySqlResult GenericSelect(TestEngContext context, int engId, DateTime start, DateTime? end, int? location = null)
        {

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


            var speedRows = context.LiveData1
            .Where(a => a.Time >= start
            && a.Time < end
            && a.LocationTypeId == location
            && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 20))
            .Select(s => new
            {
                s.Time,
                ChannelValue = (int)s.ChannelValue
            })
            .Distinct();

            var torqueRows = context.LiveData1
            .Where(a => a.LocationTypeId == location
            && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            .Select(s => new
            {
                s.Time,
                ChannelValue = (int)s.ChannelValue
            })
            .Distinct();

            //				.GroupBy(x=> Math.Floor((decimal)(x.ChannelValue / 100)));

            /// https://stackoverflow.com/questions/60004141/return-array-from-linq-sql-query-on-80-million-row-table-using-efcore?noredirect=1#comment106175792_60004141
            var joinedRows = speedRows.Join(torqueRows, arg => arg.Time, arg => arg.Time,
                (speed, torque) => new
                {
                    Id = speed.Time,
                    Speed = (double)speed.ChannelValue,
                    Torque = (short)torque.ChannelValue
                });

            var groupedData = joinedRows
                //.GroupBy(arg => new { TorqueGroupKey = arg.Torque / 100, SpeedGroupKey = Math.Floor((decimal)arg.Speed) / 500 })
                .GroupBy(arg => new { TorqueGroupKey = (arg.Torque / 100), SpeedGroupKey = Math.Floor((arg.Speed) / 500) })
                //.GroupBy(arg => (arg.Torque / 100), arg => Math.Floor((arg.Speed) / 500))
                .Select(g => new
                {
                    g.Key.TorqueGroupKey,
                    g.Key.SpeedGroupKey,
                    Minutes = g.Count()
                });

            response = (from a in groupedData.AsEnumerable()
                        group a by a.TorqueGroupKey into torqueGroup
                        orderby torqueGroup.Key
                        select new ResidencySqlResult
                        {
                            TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                            TorqueMin = 100 * torqueGroup.Key,
                            TorqueMax = 100 + (100 * torqueGroup.Key),
                            Speeds = (from d in torqueGroup
                                      orderby d.SpeedGroupKey
                                      select new Speeds
                                      {
                                          SpeedBracket = $"{500 * d.SpeedGroupKey} <> {500 + (500 * d.SpeedGroupKey)}",
                                          SpeedMin = 500 * (int)d.SpeedGroupKey,
                                          SpeedMax = 500 + (500 * (int)d.SpeedGroupKey),
                                          Minutes = d.Minutes
                                      })
                        }).ToList();

            //response = (from a in joinedRows
            //            group a by (a.Torque / 100) into torqueGroup
            //            //  group a by new { a.Id, (Convert.ToInt16(a.Torque) / 100) } into torqueGroup
            //            orderby torqueGroup.Key
            //            select new ResidencySqlResult
            //            {
            //                TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                TorqueMin = 100 * torqueGroup.Key,
            //                TorqueMax = 100 + (100 * torqueGroup.Key),
            //                Speeds = (from d in torqueGroup
            //                              //group d by (Math.Floor((Convert.ToDouble(d.Speed)) / 500)) into speedGroup
            //                          group d by (Math.Floor((d.Speed) / 500)) into speedGroup
            //                          orderby speedGroup.Key
            //                          //orderby (int)speedGroup.Key
            //                          select new Speeds
            //                          {
            //                              SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
            //                              //SpeedMin = 500 * (int)speedGroup.Key,
            //                              //SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                              SpeedMin = 500 * (int)speedGroup.Key,
            //                              SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                              Minutes = speedGroup.Count()
            //                          })
            //            }).ToList();

            //#########################################
            //#########################################
            //#########################################

            //var rows1 = speedRows.Join(torqueRows, arg => arg.Id, arg => arg.Id,
            //(speed, torque) => new { Id = speed.Id, Speed = speed.Value, Torque = torque.Value });

            //#########################################
            //#########################################
            //https://github.com/aspnet/EntityFrameworkCore/issues/13204
            //response = (from a in rows1
            //                //group a by (Convert.ToInt16(a.Torque) / 100) into torqueGroup
            //            group a by (a.Torque / 100) into torqueGroup
            //            //  group a by new { a.Id, (Convert.ToInt16(a.Torque) / 100) } into torqueGroup
            //            orderby torqueGroup.Key
            //            select new ResidencySqlResult
            //            {
            //                TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                TorqueMin = 100 * torqueGroup.Key,
            //                TorqueMax = 100 + (100 * torqueGroup.Key),
            //                Speeds = (from d in torqueGroup
            //                              //group d by (Math.Floor((Convert.ToDouble(d.Speed)) / 500)) into speedGroup
            //                          group d by (Math.Floor((d.Speed) / 500)) into speedGroup
            //                          orderby speedGroup.Key
            //                          //orderby (int)speedGroup.Key
            //                          select new Speeds
            //                          {
            //                              SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
            //                              //SpeedMin = 500 * (int)speedGroup.Key,
            //                              //SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                              SpeedMin = 500 * (int)speedGroup.Key,
            //                              SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                              Minutes = speedGroup.Count()
            //                          })
            //            }).ToList();
            //#########################################
            //#########################################
            //#########################################
            //#########################################
            //#########################################
            //#########################################



            // //// Combined to see if way to improve - not any obvious!
            // response = (from a in (context.LiveData1
            //.Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50))
            //.Select(a => new
            //{
            //    a.Time,
            //    value = a.ChannelValue,
            //    a.LocationTypeId
            //}).Join(context.LiveData1
            //.Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            //.Select(a => new
            //{
            //    a.Time,
            //    value = a.ChannelValue,
            //    a.LocationTypeId
            //}), arg => arg.Time, arg => arg.Time,
            //(speed, torque) => new { Id = speed.Time, Speed = speed.value, Torque = torque.value }))
            //             group a by (Convert.ToInt16(a.Torque) / 100) into torqueGroup
            //             //  group a by new { a.Id, (Convert.ToInt16(a.Torque) / 100) } into torqueGroup
            //             orderby torqueGroup.Key
            //             select new ResidencySqlResult
            //             {
            //                 TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                 TorqueMin = 100 * torqueGroup.Key,
            //                 TorqueMax = 100 + (100 * torqueGroup.Key),
            //                 Speeds = (from d in torqueGroup
            //                           group d by (Math.Floor((Convert.ToDouble(d.Speed)) / 500)) into speedGroup
            //                           orderby speedGroup.Key
            //                           select new Speeds
            //                           {
            //                               SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
            //                               SpeedMin = 500 * (int)speedGroup.Key,
            //                               SpeedMax = 500 + (500 * (int)speedGroup.Key),
            //                               Minutes = speedGroup.Count()
            //                           })
            //             }).ToList();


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
