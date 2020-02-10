using Newtonsoft.Json;
using MODS.Pages.Services.Charting;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Tools
{
    public static class MergeResData
    {
        public static List<ResFinToJson> CombineResJsonStrucs(List<EngLinkedResidencySqlResult> results)
        {
            const int global = 0;

            const int trqStep = 100;
            const int spdStep = 500;

            // Find max dimensions to generate equal-sized data tables
            int spds, spdLo, spdHi, trqs, trqLo, trqHi;
            (spds, spdLo, spdHi, trqs, trqLo, trqHi) = ArraySizing(results);

            List<ResFinToJson> summed = new List<ResFinToJson>
            {
                new ResFinToJson
                {
                    EngineId = 00,
                    ResSqlRes = new List<ResSqlRes>()
                }
            };

            summed[global].ResSqlRes = ResResults(trqLo, trqStep, trqs, spdLo, spdHi, spds, spdStep);

            // Create empty organised entries for the additional engines
            for (int i = 0; i < results.Count; i++)
            {
                summed.Add(new ResFinToJson
                {
                    EngineId = results[i].EngineId,
                    EngineSerial = results[i].EngineSerial,
                    ResSqlRes = new List<ResSqlRes>(ResResults(trqLo, trqStep, trqs, spdLo, spdHi, spds, spdStep))
                });
            }

            int mergeCounter = 0;
            // Pull out data for each engine and add to summed structure
            foreach (EngLinkedResidencySqlResult eng_item in results)
            {
                mergeCounter += 1;
                // Each torque grouping
                foreach (ResidencySqlResult torque_group in eng_item.ResidencySqlResult)
                {
                    string _torque = torque_group.TorqueBracket;
                    int _torqMin = torque_group.TorqueMin;
                    int _torqMax = torque_group.TorqueMax;

                    // Get location of torque to put values into
                    int n_t = summed[global].ResSqlRes.FindIndex(a => a.TorqueBracket == _torque);

                    List<Speeds> speedsList = torque_group.Speeds.ToList();

                    foreach (Speeds speed in speedsList)
                    {
                        int n_s = summed[global].ResSqlRes[n_t].Speeds.FindIndex(a => a.SpeedBracket == speed.SpeedBracket);

                        // Increment speed minutes value
                        summed[global].ResSqlRes[n_t].Speeds[n_s].Minutes = summed[global].ResSqlRes[n_t].Speeds[n_s].Minutes > 0 ? summed[global].ResSqlRes[n_t].Speeds[n_s].Minutes += speed.Minutes : speed.Minutes;
                        summed[global].Sum += (int)speed.Minutes;
                        summed[global + mergeCounter].ResSqlRes[n_t].Speeds[n_s].Minutes = speed.Minutes;
                        summed[global + mergeCounter].Sum += (int)speed.Minutes;
                    }
                }
            }
            return summed; // https://stackoverflow.com/questions/35619073/why-change-in-one-list-affect-other-list
        }

        private static (int spds, int spdLo, int spdHi, int trqs, int trqLo, int trqHi) ArraySizing(List<EngLinkedResidencySqlResult> results)
        {
            int spds = 0;
            int spdLo = 0;
            int spdHi = 0;
            int trqs = 0;
            int trqLo = 0;
            int trqHi = 0;

            foreach (EngLinkedResidencySqlResult eng_item in results)
            {
                // Count and compare number of torque entries
                int _trqs = eng_item.ResidencySqlResult.Count();
                trqs = trqs < _trqs ? _trqs : trqs;

                // Each torque grouping
                foreach (ResidencySqlResult torque_group in eng_item.ResidencySqlResult)
                {
                    int buffer = 5; // used to capture all speed steps
                    int _spdCnt = torque_group.Speeds.Count() + buffer;
                    spds = spds < _spdCnt ? _spdCnt : spds;

                    trqLo = trqLo > torque_group.TorqueMin ? torque_group.TorqueMin : trqLo;
                    trqHi = trqHi < torque_group.TorqueMax ? torque_group.TorqueMax : trqHi;

                    List<Speeds> speedsList = torque_group.Speeds.ToList();
                    foreach (Speeds speed in speedsList)
                    {
                        spdLo = spdLo > (int)speed.SpeedMin ? (int)speed.SpeedMin : spdLo;
                        spdHi = spdHi < (int)speed.SpeedMax ? (int)speed.SpeedMax : spdHi;
                    }
                }
            }
            return (spds, spdLo, spdHi, trqs, trqLo, trqHi);
        }

        private static List<Speeds> SpeedPlaceholder(int spdLo, int spdHi, int spds, int spdStep)
        {
            List<Speeds> defSpeed = new List<Speeds>();
            for (int i = 0; i < spds + 1; i++)
            {
                int _min = spdLo + (i * spdStep);
                int _max = spdLo + ((i + 1) * (spdStep));
                defSpeed.Add(new Speeds()
                {
                    SpeedMin = _min,
                    SpeedMax = _max,
                    SpeedBracket = $"{_min} <> {_max}",
                    Minutes = null
                });
            };
            return defSpeed;
        }

        private static List<ResSqlRes> ResResults(int trqLo, int trqStep, int trqs, int spdLo, int spdHi, int spds, int spdStep)
        {
            List<ResSqlRes> _returnList = new List<ResSqlRes>();

            for (int i = 0; i < trqs + 1; i++)
            {
                int _min = trqLo + (i * trqStep);
                int _max = trqLo + ((i + 1) * (trqStep));

                _returnList.Add(new ResSqlRes
                {
                    TorqueMin = _min,
                    TorqueMax = _max,
                    TorqueBracket = $"{_min} <> {_max}",
                    Speeds = SpeedPlaceholder(spdLo, spdHi, spds, spdStep)
                });
            }
            return _returnList;
        }
    }
}