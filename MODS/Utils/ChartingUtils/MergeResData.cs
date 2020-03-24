using Newtonsoft.Json;
using MODS.Pages.Services.Charting;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Tools
{
    public class SpeedLoadInfo
    {
        public int SpeedStep = 500;
        public int TorqueStep = 100;
        public int SpeedCount { get; set; }
        public int SpeedMin { get; set; }
        public int SpeedMax { get; set; }
        public int TorqueCount { get; set; }
        public int TorqueMin { get; set; }
        public int TorqueMax { get; set; }
    };
    public static class MergeResData
    {
        public static string HiWorld()
        {
            return "Hello World!";
        }

        public static List<ResFinToJson> CombineResJsonStrucs(List<EngLinkedResidencySqlResult> results)
        {
            const int global = 0;

            // Find max dimensions to generate equal-sized data tables
            SpeedLoadInfo speedLoadInfo = new SpeedLoadInfo();
            speedLoadInfo = OperatingBoundaries(results);

            List<ResFinToJson> summed = new List<ResFinToJson>
            {
                new ResFinToJson
                {
                    EngineId = 00,
                    ResSqlRes = new List<ResSqlRes>()
                }
            };

            summed[global].ResSqlRes = DataDivisions(speedLoadInfo);

            // Create empty organised entries for the additional engines
            for (int i = 0; i < results.Count; i++)
            {
                summed.Add(new ResFinToJson
                {
                    EngineId = results[i].EngineId,
                    EngineSerial = results[i].EngineSerial,
                    //ResSqlRes = new List<ResSqlRes>(ResResults(trqLo, trqStep, trqs, spdLo, spdHi, spds, spdStep))
                    ResSqlRes = new List<ResSqlRes>(DataDivisions(speedLoadInfo))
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

        private static SpeedLoadInfo OperatingBoundaries(List<EngLinkedResidencySqlResult> results)
        {
            SpeedLoadInfo speedLoadInfo = new SpeedLoadInfo();

            foreach (EngLinkedResidencySqlResult engItem in results)
            {
                foreach (ResidencySqlResult torqueGroup in engItem.ResidencySqlResult)
                {
                    // Update min and max torque values
                    if (torqueGroup.TorqueMin < speedLoadInfo.TorqueMin)
                        speedLoadInfo.TorqueMin = torqueGroup.TorqueMin;
                    if (torqueGroup.TorqueMax > speedLoadInfo.TorqueMax)
                        speedLoadInfo.TorqueMax = torqueGroup.TorqueMax;

                    // Update min and max speed values
                    foreach (Speeds speed in torqueGroup.Speeds.ToList())
                    {
                        if (speed.SpeedMin < speedLoadInfo.SpeedMin)
                            speedLoadInfo.SpeedMin = speed.SpeedMin;
                        if (speed.SpeedMax > speedLoadInfo.SpeedMax)
                            speedLoadInfo.SpeedMax = speed.SpeedMax;
                    }
                }
            }
            // Update speed and torque counts
            speedLoadInfo.SpeedCount = 1 + ((speedLoadInfo.SpeedMax - speedLoadInfo.SpeedMin) / speedLoadInfo.SpeedStep);
            speedLoadInfo.TorqueCount = 1 + ((speedLoadInfo.TorqueMax - speedLoadInfo.TorqueMin) / speedLoadInfo.TorqueStep);

            return speedLoadInfo;
        }

        private static List<ResSqlRes> DataDivisions(SpeedLoadInfo speedLoadInfo)
        {
            List<ResSqlRes> returnList = new List<ResSqlRes>();

            for (int i = 0; i < speedLoadInfo.TorqueCount; i++)
            {
                int Lo = speedLoadInfo.TorqueMin + (i * speedLoadInfo.TorqueStep);
                int Hi = speedLoadInfo.TorqueMin + ((i + 1) * (speedLoadInfo.TorqueStep));

                returnList.Add(new ResSqlRes
                {
                    TorqueMin = Lo,
                    TorqueMax = Hi,
                    TorqueBracket = $"{Lo} <> {Hi}",
                    Speeds = SpeedDivisions(speedLoadInfo)
                });
            }
            return returnList;
        }

        private static List<Speeds> SpeedDivisions(SpeedLoadInfo speedLoadInfo)
        {
            List<Speeds> returnSpeeds = new List<Speeds>();

            for (int i = 0; i < speedLoadInfo.SpeedCount; i++)
            {
                int Lo = speedLoadInfo.SpeedMin + (i * speedLoadInfo.SpeedStep);
                int Hi = speedLoadInfo.SpeedMin + ((i + 1) * (speedLoadInfo.SpeedStep));
                returnSpeeds.Add(new Speeds
                {
                    SpeedMin = Lo,
                    SpeedMax = Hi,
                    SpeedBracket = $"{Lo} <> {Hi}",
                    Minutes = null
                });
            }
            return returnSpeeds;
        }
    }
}