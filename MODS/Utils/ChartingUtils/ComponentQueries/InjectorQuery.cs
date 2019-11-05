using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using MODS.Pages.Services.Charting;
using MODS.Tools;
using MODS.Utils.TestEngDb;
using static MODS.Pages.Services.Charting.DashModel;

namespace MODS.Utils.ChartingUtils.ComponentQueries
{
    public class ComponentQueries
    {
        public static List<EngLinkedResidencySqlResult> InjSelect(TestEngContext context, int locId, int itemId)
        {
            // Find injector assemblies which have used the component, save Id, engId and updatedDate
            List<CompIdEngIdDates> _compConfigIds = context.InjConfig
                .Where(a => a.InjId1 == itemId || a.InjId2 == itemId || a.InjId3 == itemId || a.InjId4 == itemId ||
                a.InjId5 == itemId || a.InjId6 == itemId || a.InjId7 == itemId || a.InjId8 == itemId || a.InjId9 == itemId ||
                a.InjId10 == itemId || a.InjId11 == itemId || a.InjId12 == itemId || a.InjId13 == itemId || a.InjId14 == itemId ||
                a.InjId15 == itemId || a.InjId16 == itemId || a.InjId17 == itemId || a.InjId18 == itemId || a.InjId19 == itemId ||
                a.InjId20 == itemId || a.InjId21 == itemId || a.InjId22 == itemId || a.InjId23 == itemId || a.InjId24 == itemId)
                .Select(a => new CompIdEngIdDates
                {
                    CompConfId = a.InjConfigId,
                    EngId = a.EngId,
                    Start = a.InjConfigUpdated,
                    End = null
                })
                .ToList();

            // Find other injector configs that used same engine - this is used to prevent counting a period if the engine used a different assembly
            foreach (CompIdEngIdDates result in _compConfigIds)
            {
                int _i = 0;
                List<DateTime> _newCompConfig = context.InjConfig
                    .Where(a => a.EngId == result.EngId)
                    .Select(a => a.InjConfigUpdated)
                    .ToList();

                foreach (DateTime _altDate in _newCompConfig)
                {
                    if (_altDate > result.Start)
                    {
                        if (result.End != null)
                        {
                            result.End = _altDate;
                        }
                        else
                        {
                            // If there's an earlier date when component got changed replace end date
                            if (_altDate < result.End)
                            {
                                result.End = _altDate;
                            }
                        }
                    }
                }
            }

            List<EngLinkedResidencySqlResult> sqlResults = new List<EngLinkedResidencySqlResult>();

            foreach (CompIdEngIdDates result in _compConfigIds)
            {
                sqlResults.Add(ResidencyPlotQuery.GenericSelect(context, result.EngId, result.Start, result.End));

                // ### debugging
                sqlResults.Add(ResidencyPlotQuery.GenericSelect(context, 36, result.Start, result.End));
                sqlResults.Add(ResidencyPlotQuery.GenericSelect(context, result.EngId, result.Start, result.End));
                // ### debugging
            }



            //var query = (from a in context.LiveData
            //             join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //             join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //             where a.EngSpeed > 50
            //             && c.EngId == _engId
            //             && c.EngUpdated < a.Time
            //             group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //             orderby torqueGroup.Key
            //             select new
            //             {
            //                 Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                 Speeds = from d in torqueGroup
            //                          group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
            //                          orderby speed.Key
            //                          select new
            //                          {
            //                              Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
            //                              Minutes = speed.Count()
            //                          }
            //             }).ToDynamicList();

            return sqlResults;
        }

        public static List<EngLinkedResidencySqlResult> HeaSelect(TestEngContext context, int locId, int itemId)
        {
            List<CompIdEngIdDates> _compConfigIds = context.HeadConfig
                .Where(a => a.HeadId1 == itemId || a.HeadId2 == itemId || a.HeadId3 == itemId || a.HeadId4 == itemId)
                .Select(a => new CompIdEngIdDates
                {
                    CompConfId = a.HeadConfigId,
                    EngId = a.EngId,
                    Start = a.HeadConfigUpdated,
                    End = null
                })
                .ToList();

            foreach (CompIdEngIdDates result in _compConfigIds)
            {
                List<DateTime> _newCompConfig = context.HeadConfig
                    .Where(a => a.EngId == result.EngId)
                    .Select(a => a.HeadConfigUpdated)
                    .ToList();

                foreach (DateTime _altDate in _newCompConfig)
                {
                    if (_altDate > result.Start)
                    {
                        if (result.End != null)
                        {
                            result.End = _altDate;
                        }
                        else
                        {
                            // If there's an earlier date when component got changed replace end date
                            if (_altDate < result.End)
                            {
                                result.End = _altDate;
                            }
                        }
                    }
                }
            }

            List<EngLinkedResidencySqlResult> sqlResults = new List<EngLinkedResidencySqlResult>();

            foreach (CompIdEngIdDates result in _compConfigIds)
            {
                sqlResults.Add(ResidencyPlotQuery.GenericSelect(context, result.EngId, result.Start, result.End));
            }

            return sqlResults;
        }
    }

    //private static List<CompIdEngIdDates> IsNewDate(List<DateTime> _newCompConfig, CompIdEngIdDates result)
    //{
    //    foreach (DateTime _altDate in _newCompConfig)
    //    {
    //        if (_altDate > result.Start)
    //        {
    //            if (result.End != null)
    //            {
    //                result.End = _altDate;
    //            }
    //            else
    //            {
    //                // If there's an earlier date when component got changed replace end date
    //                if (_altDate < result.End)
    //                {
    //                    result.End = _altDate;
    //                }
    //            }
    //        }
    //    }
    //}
}
