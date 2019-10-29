using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using MODS.Utils.TestEngDb;
using static MODS.Pages.Services.Charting.DashModel;

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public class InjectorQuery
    {
        public static List<dynamic> InjSelect(TestEngContext context, int locId, int itemId)
        {
            int _engId = context.InjConfig.Where(a => a.InjId1 == itemId || a.InjId2 == itemId || a.InjId3 == itemId ||
            a.InjId4 == itemId || a.InjId5 == itemId || a.InjId6 == itemId || a.InjId7 == itemId || a.InjId8 == itemId ||
            a.InjId9 == itemId || a.InjId10 == itemId || a.InjId11 == itemId || a.InjId12 == itemId || a.InjId13 == itemId ||
            a.InjId14 == itemId || a.InjId15 == itemId || a.InjId16 == itemId || a.InjId17 == itemId || a.InjId18 == itemId ||
            a.InjId19 == itemId || a.InjId20 == itemId || a.InjId21 == itemId || a.InjId22 == itemId || a.InjId23 == itemId || a.InjId24 == itemId)
                .Select(a => a.InjConfigId)
                .FirstOrDefault();

            var query = (from a in context.LiveData
                         join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                         join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                         where a.EngSpeed > 50
                         && c.EngId == _engId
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
    }
}
