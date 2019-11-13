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

            // Main SQL query
            response = (from a in context.LiveData
                        where a.EngSpeed > 50
                        && a.Time > start
                        && a.Time < end
                        join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                        join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                        //where a.EngSpeed > 50
                        where c.EngId == engId
                        && c.EngUpdated < a.Time
                        //&& a.Time > start
                        //&& a.Time < end
                        group a by (Convert.ToInt16(a.EngTorqueObs / 100)) into torqueGroup
                        orderby torqueGroup.Key
                        select new ResidencySqlResult
                        {
                            TorqueBracket = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                            TorqueMin = 100 * torqueGroup.Key,
                            TorqueMax = 100 + (100 * torqueGroup.Key),
                            Speeds = from d in torqueGroup
                                     group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speedGroup
                                     orderby speedGroup.Key
                                     select new Speeds
                                     {
                                         SpeedBracket = $"{500 * speedGroup.Key} <> {500 + (500 * speedGroup.Key)}",
                                         SpeedMin = 500 * (int)speedGroup.Key,
                                         SpeedMax = 500 + (500 * (int)speedGroup.Key),
                                         Minutes = speedGroup.Count()
                                     }
                        }).ToList();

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
