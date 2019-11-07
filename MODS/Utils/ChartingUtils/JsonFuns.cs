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
        public static string ToJsonFast(this DashModel.ChartData d)
        {
            StringWriter sw = new StringWriter();
            JsonTextWriter writer = new JsonTextWriter(sw);

            writer.WriteStartObject();

            writer.WritePropertyName("Label");
            writer.WriteValue(d.Label);

            writer.WritePropertyName("Value");
            writer.WriteStartArray();
            foreach (char value in d.Value)
            {
                writer.WriteValue(value);
            }
            writer.WriteEndArray();

            writer.WriteEndObject();

            return sw.ToString();
        }

        public static List<ResFinToJson> CombineResJsonStrucs(List<EngLinkedResidencySqlResult> results)
        {
            const int global = 0;

            List<ResFinToJson> summed = new List<ResFinToJson>
            {
                new ResFinToJson
                {
                    EngineId = 00
                }
            };

            // Initiate summed entry
            summed[global].ResSqlRes = new List<ResSqlRes>();

            foreach (EngLinkedResidencySqlResult eng_item in results)
            {
                // Pull out data for each engine and add to summed structure
                foreach (ResidencySqlResult torque_group in eng_item.ResidencySqlResult)
                {
                    string _torque = torque_group.Torque;
                    // Check if torque cat exists, if not then add and find index
                    if (!summed[global].ResSqlRes.Any(a => a.Torque == _torque))
                    {
                        // Add missing torque value
                        summed[global].ResSqlRes.Add(new ResSqlRes
                        {
                            Torque = _torque
                        });
                    }
                    // Get location of torque to put values into
                    int n_t = summed[global].ResSqlRes.FindIndex(a => a.Torque == _torque);

                    List<Speeds> speedsList = torque_group.Speeds.ToList();

                    foreach (Speeds speed in speedsList)
                    {
                        int n_s = -1;

                        // Make a new Speed list if empty or find if exists
                        if (summed[global].ResSqlRes[n_t].Speeds == null)
                        {
                            summed[global].ResSqlRes[n_t].Speeds = new List<Speeds>();
                        }
                        else
                        {
                            n_s = summed[global].ResSqlRes[n_t].Speeds.FindIndex(a => a.Speed == speed.Speed);
                        }

                        // Check if speed already exists
                        if (n_s > -1)
                        {
                            // Increment speed minutes value
                            summed[global].ResSqlRes[n_t].Speeds[n_s].Minutes += speed.Minutes;
                        }
                        else
                        {
                            // Add the missing speed value and first minute count
                            summed[global].ResSqlRes[n_t].Speeds.Add(new Speeds
                            {
                                Minutes = speed.Minutes,
                                Speed = speed.Speed
                            });
                        }
                    }
                }

                List<ResSqlRes> resSqlRes = new List<ResSqlRes>();

                foreach (ResidencySqlResult res in eng_item.ResidencySqlResult)
                {
                    resSqlRes.Add(new ResSqlRes
                    {
                        Torque = res.Torque,
                        Speeds = res.Speeds.ToList()
                    });
                };

                // Append result
                summed.Add(new ResFinToJson
                {
                    ResSqlRes = resSqlRes,
                    EngineId = eng_item.EngineId
                });
            }
            return summed;
        }
    }
}
