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
    public class NextDates
    {
        public int LocationId { get; set; }
        public DateTime DateTime { get; set; }
    }

    public class ResidencyLinqQueries
    {
        public static List<EngLinkedResidencySqlResult> InjSelect(int itemId)
        {
            List<CompIdEngIdDates> _compConfigIds;
            using (TestEngContext context = new TestEngContext())
            {
                // Find injector assemblies which have used the component, save Id, engId and updatedDate
                _compConfigIds = context.InjConfig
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
                    List<DateTime> _newCompConfig = context.InjConfig
                    .Where(a => a.EngId == result.EngId)
                    .Select(a => a.InjConfigUpdated)
                    .ToList();

                    result.End = EndDateCheck(result, _newCompConfig);
                }
            }
            return SharedGetCode(_compConfigIds);
        }

        public static List<EngLinkedResidencySqlResult> HeaSelect(int itemId)
        {
            List<CompIdEngIdDates> _compConfigIds;
            using (TestEngContext context = new TestEngContext())
            {
                _compConfigIds = context.HeadConfig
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
                    result.End = EndDateCheck(result, _newCompConfig);
                }
            }
            return SharedGetCode(_compConfigIds);
        }

        public static List<EngLinkedResidencySqlResult> DynSelect(int itemId)
        {

            DynoDetailsExtended dynoDetails;
            List<NextDates> nextDates;
            List<ComponentIdTimespan> _compConfigIds;

            using (TestEngContext context = new TestEngContext())
            {
                // earliest date and location to search
                dynoDetails = context.Dyno
                .Where(a => a.DynoId == itemId)
                .Select(a => new DynoDetailsExtended
                {
                    LocationTypeId = a.LocationTypeId,
                    StartDate = a.DynoUpdated,
                    EndDate = DateTime.Now
                })
                .FirstOrDefault();

                // find other dynos with equal location and newer date
                nextDates = context.Dyno
                .Where(a => a.LocationTypeId == dynoDetails.LocationTypeId && a.DynoUpdated > dynoDetails.StartDate)
                .Select(a => new NextDates
                {
                    LocationId = a.LocationTypeId,
                    DateTime = Convert.ToDateTime(a.DynoUpdated)
                })
                .ToList();

                // find closest end date if one exists
                for (int i = 0; i < nextDates.Count; i++)
                {
                    if (nextDates[i].DateTime < dynoDetails.EndDate)
                    {
                        dynoDetails.EndDate = nextDates[i].DateTime;
                    }
                }

                // Find engines operating on same location with updated date after start date
                _compConfigIds = context.Eng
                .Where(a => a.LocationTypeId == dynoDetails.LocationTypeId && a.EngUpdated < dynoDetails.EndDate)
                .Select(a => new ComponentIdTimespan
                {
                    ComponentId = a.EngId,
                    StartDate = a.EngUpdated
                })
                .ToList();

                // End dates for engines
                for (int i = 0; i < _compConfigIds.Count; i++)
                {
                    // Avoids having data before component was active
                    if (_compConfigIds[i].StartDate < dynoDetails.StartDate)
                    {
                        _compConfigIds[i].StartDate = dynoDetails.StartDate;
                    }

                    if (i < _compConfigIds.Count - 1)
                    {
                        _compConfigIds[i].EndDate = _compConfigIds[i + 1].StartDate;
                    }
                    else
                    {
                        _compConfigIds[i].EndDate = dynoDetails.EndDate;
                    }
                }
            }

            List<EngLinkedResidencySqlResult> sqlResults = new List<EngLinkedResidencySqlResult>();

            for (int i = 0; i < _compConfigIds.Count; i++)
            {
                sqlResults.Add(ResidencyPlotQuery.GenericSelect(_compConfigIds[i].ComponentId, _compConfigIds[i].StartDate, _compConfigIds[i].EndDate, dynoDetails.LocationTypeId));
            }

            return sqlResults;
        }

        public static List<EngLinkedResidencySqlResult> CamSelect(int itemId)
        {
            List<CompIdEngIdDates> _compConfigIds;
            using (TestEngContext context = new TestEngContext())
            {
                // Find cam assemblies which have used the component, save Id, engId and updatedDate
                _compConfigIds = context.CamConfig
                .Where(a => a.CamId1 == itemId || a.CamId2 == itemId || a.CamId3 == itemId || a.CamId4 == itemId)
                .Select(a => new CompIdEngIdDates
                {
                    CompConfId = a.CamConfigId,
                    EngId = a.EngId,
                    Start = a.CamConfigUpdated,
                    End = null
                })
                .ToList();

                // Find other cam configs that used same engine - this is used to prevent counting a period if the engine used a different assembly
                foreach (CompIdEngIdDates result in _compConfigIds)
                {
                    List<DateTime> _newCompConfig = context.CamConfig
                    .Where(a => a.EngId == result.EngId)
                    .Select(a => a.CamConfigUpdated)
                    .ToList();

                    result.End = EndDateCheck(result, _newCompConfig);
                }
            }
            return SharedGetCode(_compConfigIds);
        }

        public static List<EngLinkedResidencySqlResult> EngSelect(int itemId)
        {
            Eng eng;
            DateTime start;
            DateTime end;

            using (TestEngContext context = new TestEngContext())
            {
                // Get engine
                eng = context.Eng.Where(a => a.EngId == itemId).Select(a => a).FirstOrDefault();
                start = eng.EngUpdated;

                // Find end by date of next closest engine on test cell
                end = context.Eng.Where(a => a.LocationTypeId == eng.LocationTypeId && a.EngUpdated > eng.EngUpdated).Select(a => a.EngUpdated).FirstOrDefault();

                end = end < start ? DateTime.Now : end;
            }

            List<EngLinkedResidencySqlResult> sqlResults = new List<EngLinkedResidencySqlResult>
            {
                ResidencyPlotQuery.GenericSelect(itemId, start, end, eng.LocationTypeId)
            };

            return sqlResults;
        }

        public static List<EngLinkedResidencySqlResult> GenSelect(int itemId)
        {
            DateTime start;

            using (TestEngContext context = new TestEngContext())
            {
                start = context.Eng.Where(a => a.EngId == itemId).Select(a => a.EngUpdated).FirstOrDefault();
            }

            List<EngLinkedResidencySqlResult> sqlResults = new List<EngLinkedResidencySqlResult>
            {
                ResidencyPlotQuery.GenericSelect(itemId, start, null)
            };

            return sqlResults;
        }

        public static List<EngLinkedResidencySqlResult> TurSelect(int itemId)
        {
            List<CompIdEngIdDates> _compConfigIds;
            using (TestEngContext context = new TestEngContext())
            {
                // Find cam assemblies which have used the component, save Id, engId and updatedDate
                _compConfigIds = context.TurbConfig
                .Where(a => a.TurbId1 == itemId || a.TurbId2 == itemId || a.TurbId3 == itemId || a.TurbId4 == itemId)
                .Select(a => new CompIdEngIdDates
                {
                    CompConfId = a.TurbConfigId,
                    EngId = a.EngId,
                    Start = a.TurbConfigUpdated,
                    End = null
                })
                .ToList();

                // Find other turbo configs that used same engine - this is used to prevent counting a period if the engine used a different assembly
                foreach (CompIdEngIdDates result in _compConfigIds)
                {
                    List<DateTime> _newCompConfig = context.TurbConfig
                    .Where(a => a.EngId == result.EngId)
                    .Select(a => a.TurbConfigUpdated)
                    .ToList();

                    result.End = EndDateCheck(result, _newCompConfig);
                }
            }
            return SharedGetCode(_compConfigIds);
        }

        public static List<EngLinkedResidencySqlResult> PisSelect(int itemId)
        {
            List<CompIdEngIdDates> _compConfigIds;
            using (TestEngContext context = new TestEngContext())
            {
                // Find cam assemblies which have used the component, save Id, engId and updatedDate
                _compConfigIds = context.PistonConfig
                .Where(a => a.PistonId1 == itemId || a.PistonId2 == itemId || a.PistonId3 == itemId || a.PistonId4 == itemId ||
                a.PistonId5 == itemId || a.PistonId6 == itemId || a.PistonId7 == itemId || a.PistonId8 == itemId || a.PistonId9 == itemId ||
                a.PistonId10 == itemId || a.PistonId11 == itemId || a.PistonId12 == itemId)
                .Select(a => new CompIdEngIdDates
                {
                    CompConfId = a.PistonConfigId,
                    EngId = a.EngId,
                    Start = a.PistonConfigUpdated,
                    End = null
                })
                .ToList();

                // Find other cam configs that used same engine - this is used to prevent counting a period if the engine used a different assembly
                foreach (CompIdEngIdDates result in _compConfigIds)
                {
                    List<DateTime> _newCompConfig = context.PistonConfig
                    .Where(a => a.EngId == result.EngId)
                    .Select(a => a.PistonConfigUpdated)
                    .ToList();

                    result.End = EndDateCheck(result, _newCompConfig);
                }
            }
            return SharedGetCode(_compConfigIds);
        }

        private static List<EngLinkedResidencySqlResult> SharedGetCode(List<CompIdEngIdDates> _compConfigIds)
        {
            List<EngLinkedResidencySqlResult> sqlResults = new List<EngLinkedResidencySqlResult>();
            using (TestEngContext context = new TestEngContext())
            {
                foreach (CompIdEngIdDates result in _compConfigIds)
                {
                    // Get engine
                    int _location = context.Eng.Where(a => a.EngId == result.EngId).Select(a => a.LocationTypeId).FirstOrDefault();

                    sqlResults.Add(ResidencyPlotQuery.GenericSelect(result.EngId, result.Start, result.End, _location));
                }
            }
            return sqlResults;
        }

        private static DateTime EndDateCheck(CompIdEngIdDates result, List<DateTime> altDates)
        {
            DateTime updated = DateTime.Now;
            foreach (DateTime _altDate in altDates)
            {
                if (_altDate > result.Start)
                {
                    if (result.End != null)
                    {
                        updated = _altDate;
                    }
                    else
                    {
                        // If there's an earlier date when component got changed replace end date
                        if (_altDate < result.End)
                        {
                            updated = _altDate;
                        }
                    }
                }
            }
            return updated;
        }
    }
}
