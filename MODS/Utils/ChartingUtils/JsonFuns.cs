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

            // {
            writer.WriteStartObject();

            // "name" : "Jerry"
            writer.WritePropertyName("Label");
            writer.WriteValue(d.Label);

            // "likes": ["Comedy", "Superman"]
            writer.WritePropertyName("Value");
            writer.WriteStartArray();
            foreach (char value in d.Value)
            {
                writer.WriteValue(value);
            }
            writer.WriteEndArray();

            // }
            writer.WriteEndObject();

            return sw.ToString();
        }

        public static List<ResFinToJson> CombineJsonStrucs(List<EngLinkedResidencySqlResult> results)
        {
            List<ResFinToJson> summed = new List<ResFinToJson>
            {
                new ResFinToJson
                {
                    EngineId = 00
                }
            };

            // Initiate summed entry
            summed[0].ResSqlRes = new List<ResSqlRes>();

            foreach (EngLinkedResidencySqlResult eng_item in results)
            {
                // Pull out data for each engine and add to summed structure
                foreach (ResidencySqlResult torque_group in eng_item.ResidencySqlResult)
                {
                    string _torque = torque_group.Torque;
                    // Check if torque cat exists, if not then add and find index
                    if (!summed[0].ResSqlRes.Any(a => a.Torque == _torque))
                    {
                        // Add missing torque value
                        summed[0].ResSqlRes.Add(new ResSqlRes
                        {
                            Torque = _torque
                        });
                    }
                    // Get location of torque to put values into
                    int n_t = summed[0].ResSqlRes.FindIndex(a => a.Torque == _torque);
                    foreach (Speeds speeds_group in torque_group.Speeds)
                    {
                        int n_s = -1;
                        if (summed[0].ResSqlRes[0].Speeds != null)
                        {
                            n_s = summed[0].ResSqlRes[0].Speeds.FindIndex(a => a.Speed == speeds_group.Speed);
                        }
                        else
                        {
                            
                        }

                        // Check if speed already exists
                        if (n_s > -1)
                        {
                            // Increment speed minutes value
                            //int n_s = summed[0].ResSqlRes[0].Speeds.FindIndex(a => a.Speed == speeds_group.Speed);
                            summed[0].ResSqlRes[0].Speeds[n_s].Minutes += speeds_group.Minutes;
                        }
                        else
                        {
                            summed[0].ResSqlRes[n_t].Speeds = new List<Speeds>();
                            // Add the missing speed value and first minute count
                            summed[0].ResSqlRes[n_t].Speeds.Add(new Speeds
                            {
                                Minutes = speeds_group.Minutes,
                                Speed = speeds_group.Speed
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
