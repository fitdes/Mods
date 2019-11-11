using Newtonsoft.Json;
using MODS.Pages.Services.Charting;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Tools
{
    public static class JsonFuns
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

            //List<Speeds> defSpeed = new List<Speeds>();
            //for (int i = 0; i < spds + 1; i++)
            //{
            //    int _min = spdLo + (i * spdStep);
            //    int _max = spdLo + ((i + 1) * (spdStep));
            //    defSpeed.Add(new Speeds()
            //    {
            //        SpeedMin = _min,
            //        SpeedMax = _max,
            //        SpeedBracket = $"{_min} <> {_max}",
            //        Minutes = 0
            //    });
            //};

            for (int i = 0; i < trqs + 1; i++)
            {
                int _min = trqLo + (i * trqStep);
                int _max = trqLo + ((i + 1) * (trqStep));

                summed[global].ResSqlRes.Add(new ResSqlRes
                {
                    TorqueMin = _min,
                    TorqueMax = _max,
                    TorqueBracket = $"{_min} <> {_max}",
                    //Speeds = new List<Speeds>(defSpeed)
                    //Speeds = defSpeed.ToArray().ToList()
                    Speeds = SpeedPlaceholder(spdLo, spdHi, spds, spdStep)
                });
            }

            // Create empty organised entries for the additional engines
            for (int i = 0; i < results.Count; i++)
            {
                summed.Add(new ResFinToJson
                {
                    EngineId = results[i].EngineId,
                    //ResSqlRes = summed[0].ResSqlRes.ToList()
                    ResSqlRes = new List<ResSqlRes>(summed[0].ResSqlRes)
                });
            }

            // Initiate summed entry
            //  summed[global].ResSqlRes = new List<ResSqlRes>();

            int mergeCounter = 0;
            // Pull out data for each engine and add to summed structure
            foreach (EngLinkedResidencySqlResult eng_item in results)
            {
                mergeCounter += 1;
                // Create blank entry for converting input data to standard
                //List<ResSqlRes> resSqlRes = new List<ResSqlRes>();

                // Each torque grouping
                foreach (ResidencySqlResult torque_group in eng_item.ResidencySqlResult)
                {
                    //// Convert SQL results to standard
                    //resSqlRes.Add(new ResSqlRes
                    //{
                    //    TorqueBracket = torque_group.TorqueBracket,
                    //    TorqueMin = torque_group.TorqueMin,
                    //    TorqueMax = torque_group.TorqueMax,
                    //    Speeds = torque_group.Speeds.ToList()
                    //});

                    //// Append result
                    //summed.Add(new ResFinToJson
                    //{
                    //    ResSqlRes = resSqlRes,
                    //    EngineId = eng_item.EngineId
                    //});

                    string _torque = torque_group.TorqueBracket;
                    int _torqMin = torque_group.TorqueMin;
                    int _torqMax = torque_group.TorqueMax;

                    // Check if torque cat exists, if not then add and find index
                    //if (!summed[global].ResSqlRes.Any(a => a.TorqueBracket == _torque))
                    //{
                    //    // Add missing torque value
                    //    summed[global].ResSqlRes.Add(new ResSqlRes
                    //    {
                    //        TorqueBracket = _torque,
                    //        TorqueMin = _torqMin,
                    //        TorqueMax = _torqMax
                    //    });
                    //}

                    // Get location of torque to put values into
                    int n_t = summed[global].ResSqlRes.FindIndex(a => a.TorqueBracket == _torque);

                    List<Speeds> speedsList = torque_group.Speeds.ToList();

                    foreach (Speeds speed in speedsList)
                    {
                        //int n_s = -1;

                        //// Make a new Speed list if empty or find if exists
                        //if (summed[global].ResSqlRes[n_t].Speeds == null)
                        //{
                        //    summed[global].ResSqlRes[n_t].Speeds = new List<Speeds>();
                        //}
                        //else
                        //{
                        int n_s = summed[global].ResSqlRes[n_t].Speeds.FindIndex(a => a.SpeedBracket == speed.SpeedBracket);
                        //}

                        // Check if speed already exists
                        //if (n_s > -1)
                        //{
                        // Increment speed minutes value
                        summed[global].ResSqlRes[n_t].Speeds[n_s].Minutes += speed.Minutes;
                        summed[global + mergeCounter].ResSqlRes[n_t].Speeds[n_s].Minutes = speed.Minutes;
                        //}
                        //else
                        //{
                        //    // Add the missing speed value and first minute count
                        //    summed[global].ResSqlRes[n_t].Speeds.Add(new Speeds
                        //    {
                        //        Minutes = speed.Minutes,
                        //        SpeedBracket = speed.SpeedBracket,
                        //        SpeedMin = speed.SpeedMin,
                        //        SpeedMax = speed.SpeedMax
                        //    });
                        //}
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
                    int _spdCnt = torque_group.Speeds.Count();
                    spds = spds < _spdCnt ? _spdCnt : spds;

                    trqLo = trqLo > torque_group.TorqueMin ? torque_group.TorqueMin : trqLo;
                    trqHi = trqHi < torque_group.TorqueMax ? torque_group.TorqueMax : trqHi;

                    List<Speeds> speedsList = torque_group.Speeds.ToList();
                    foreach (Speeds speed in speedsList)
                    {
                        spdLo = spdLo > speed.SpeedMin ? speed.SpeedMin : spdLo;
                        spdHi = spdHi < speed.SpeedMax ? speed.SpeedMax : spdHi;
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
    }
}