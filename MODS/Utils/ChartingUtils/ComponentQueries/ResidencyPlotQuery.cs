using System;
using System.Collections.Generic;
using System.Linq;
//using System.Linq.Dynamic.Core;
using MODS.Utils.TestEngDb;
using MODS.Pages.Services.Charting;
//using System.Data.Objects;

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public static class ResidencyPlotQuery
    {
        public class SpeedVal
        {
            public DateTime? Time { get; set; }
            public double Value { get; set; }
        }

        public class TorqueVal
        {
            public DateTime? Time { get; set; }
            public short Value { get; set; }
        }

        public static EngLinkedResidencySqlResult GenericSelect(int engId, DateTime start, DateTime? end, int? location = null)
        {
            EngLinkedResidencySqlResult result;
            List<ResidencySqlResult> response;
            string engineSerial;
            int? engSpeedChanId;
            int? engTorqueChanId;
            List<SpeedVal> speedVals;
            List<TorqueVal> torqueVals;
            // Added a try-catch block for timeouts when they occur
            try
            {
                using (TestEngContext context = new TestEngContext())
                {
                    // Fill in Time as now if blank
                    end = end == null ? DateTime.Now : end;

                    response = new List<ResidencySqlResult>();

                    engineSerial = context.Eng
                    .Where(a => a.EngId == engId)
                    .Select(a => a.EngNumb)
                    .FirstOrDefault();

                    engSpeedChanId = context.LiveDataChannelNames
                    .Where(a => a.LiveDataChannelName == "Eng_Speed")
                    .Select(a => a.LiveDataChannelId)
                    .FirstOrDefault(); // 7

                    engTorqueChanId = context.LiveDataChannelNames
                    .Where(a => a.LiveDataChannelName == "Eng_TorqueObs")
                    .Select(a => a.LiveDataChannelId)
                    .FirstOrDefault(); // 8

                    speedVals = context.LiveData1
                    .Where(a => a.Time >= start
                    && a.Time < end
                    && a.LocationTypeId == location
                    && (a.LiveDataChannelId == engSpeedChanId && a.ChannelValue >= 20))
                    .Select(s => new SpeedVal
                    {
                        Time = s.Time,
                        Value = (double)s.ChannelValue
                    })
                    .Distinct().ToList();
                }

                using (TestEngContext context = new TestEngContext())
                {
                    torqueVals = context.LiveData1
                    .Where(a => a.LocationTypeId == location
                    && (a.LiveDataChannelId == engTorqueChanId && a.ChannelValue >= -100))
                    .Select(s => new TorqueVal
                    {
                        Time = s.Time,
                        Value = (short)s.ChannelValue
                    })
                    .Distinct().ToList();
                }

                /// https://stackoverflow.com/questions/60004141/return-array-from-linq-sql-query-on-80-million-row-table-using-efcore?noredirect=1#comment106175792_60004141
                var joinedRows = speedVals.Join(torqueVals, arg => arg.Time, arg => arg.Time,
                    (speed, torque) => new
                    {
                        Id = speed.Time,
                        Speed = speed.Value,
                        Torque = torque.Value
                    });

                var groupedData = joinedRows
                    .GroupBy(arg => new { TorqueGroupKey = (arg.Torque / 100), SpeedGroupKey = Math.Floor((arg.Speed) / 500) })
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

            }
            catch (Exception)
            {

                throw;
            }

            // Put into final structure
            result = new EngLinkedResidencySqlResult
            {
                ResidencySqlResult = response,
                EngineId = engId,
                EngineSerial = engineSerial
            };

            return result;
        }
    }
}
