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

        public static List<ResidencyData> GetResidencyData(TestEngContext context, int locID, int engID)
        {
            List<ResidencyData> resData = new List<ResidencyData>();

            int _locId = Convert.ToInt16(locID);
            int _engId = Convert.ToInt16(engID);

            // SQL query - semi-optimised...
            var query = (from a in context.LiveData
                         join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                         join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                         where a.LocationTypeId == _locId
                         && a.EngSpeed > 50
                         && c.EngId == _engId
                         && c.EngUpdated < a.Time
                         group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                         orderby torqueGroup.Key
                         select new
                         {
                             Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                             //Torque = $"{100 * torqueGroup.Key}",
                             Speeds = from d in torqueGroup
                                      group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                      orderby speed.Key
                                      select new
                                      {
                                          Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                          //Speed = $"{500 * speed.Key}",
                                          Minutes = speed.Count()
                                      }
                         }).ToList();

            // Parse SQL result
            foreach (var _torqueGroup in query)
            {
                List<SpeedGroupData> _speeds = new List<SpeedGroupData>();
                foreach (var SpeedRes in _torqueGroup.Speeds)
                {
                    _speeds.Add(
                        new SpeedGroupData
                        {
                            Speeds = SpeedRes.Speed.ToString(),
                            Value = SpeedRes.Minutes.ToString()
                        }
                    );
                }

                ResidencyData torqueBracket = new ResidencyData
                {
                    TorqueBand = _torqueGroup.Torque.ToString(),
                    Entry = _speeds
                };

                // Add to output
                resData.Add(
                    torqueBracket
                    );
            }

            return resData;
        }
    }
}
