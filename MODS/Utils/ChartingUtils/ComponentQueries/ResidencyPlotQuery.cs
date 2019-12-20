using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using MODS.Utils.TestEngDb;
using MODS.Pages.Services.Charting;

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

            // !! Caution: Odd bug. Removing LocationTypeId severely hinders performance, as does adding LiveDataChannelId !!

            var speedRows = context.LiveData1
            .Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50))
            .Select(a => new
            {
                a.Time,
                value = a.ChannelValue,
                a.LocationTypeId
            });

            //var torqueRows = context.LiveData1
            //.Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            //.Select(a => new
            //{
            //    Id = a.Time,
            //    Value = a.ChannelValue,
            //    LocId = a.LocationTypeId
            //});

            var torqueRows = context.LiveData1
            .Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            .Select(a => new
            {
                a.Time,
                value = a.ChannelValue,
                a.LocationTypeId
            });

            //var speedRows = context.LiveData1
            //.Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50))
            //.GroupBy(b => new { b.Time, b.ChannelValue })
            //.Select(c => new
            //{
            //    c.Key.Time,
            //    value = c.Key.ChannelValue
            //});

            //var torqueRows = context.LiveData1
            //    .Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            //.GroupBy(b => new { b.Time, b.ChannelValue })
            //.Select(c => new
            //{
            //    c.Key.Time,
            //    value = c.Key.ChannelValue
            //});

            //var speedRows = context.LiveData1
            //.Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50))
            //.GroupBy(b => new { b.Time, b.ChannelValue })
            //.Select(c => new
            //{
            //    c.Key.Time,
            //    c.Key.ChannelValue
            //    //a.LocationTypeId
            //});

            //var torqueRows = context.LiveData1
            //.Where(a => a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
            //.GroupBy(b => new { b.Time, b.ChannelValue })
            //.Select(c => new
            //{
            //    c.Key.Time,
            //    c.Key.ChannelValue
            //    //a.LocationTypeId
            //});

            //// https://imar.spaanjaars.com/546/using-grouping-instead-of-distinct-in-entity-framework-to-optimize-performance
            //var speedRows = from a in context.LiveData1
            //                where a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 50)
            //                group a by a.Time into rows
            //                select rows;

            //var torqueRows = from a in context.LiveData1
            //                 where a.Time >= start && a.Time < end && a.LocationTypeId == location && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100)
            //                 group a by a.Time into rows
            //                 select rows;

            //var joinedRows = from a in
            //                     (from a in speedRows
            //                      group a by a.Time into b
            //                      select b.First())
            //                 join c in torqueRows on a.Time equals c.Time
            //                 select new ResRow
            //                 {
            //                     Speed = a.value,
            //                     Torque = c.value
            //                 };

            var rows1 = speedRows.Join(torqueRows, arg => arg.Time, arg => arg.Time,
            (speed, torque) => new { Id = speed.Time, Speed = speed.value, Torque = torque.value });

            //var rows1 = speedRows.Join(torqueRows, arg => arg.Id, arg => arg.Id,
            //(speed, torque) => new { Id = speed.Id, Speed = speed.Value, Torque = torque.Value });



            //https://github.com/aspnet/EntityFrameworkCore/issues/13204
            response = (from a in rows1
                        group a by (Convert.ToInt16(a.Torque) / 100) into torqueGroup
                        //  group a by new { a.Id, (Convert.ToInt16(a.Torque) / 100) } into torqueGroup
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
