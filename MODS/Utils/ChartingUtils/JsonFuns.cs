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

        public static List<EngLinkedResidencySqlResult> CombineJsonStrucs(List<EngLinkedResidencySqlResult> results)
        {
            EngLinkedResidencySqlResult summed = new EngLinkedResidencySqlResult();
            summed.EngineId = 00;

            summed.ResidencySqlResult = new List<ResidencySqlResult>();

            foreach (EngLinkedResidencySqlResult eng_item in results)
            {
                // Pull out data for each engine and add to summed structure

                foreach (ResidencySqlResult torque_group in eng_item.ResidencySqlResult)
                {
                    string _torque = torque_group.Torque;
                    // Check if torque cat exists, if not then add and find index
                    if (!summed.ResidencySqlResult.Any(a => a.Torque == _torque))
                    {
                        // Add missing torque value
                        //summed.ResidencySqlResult.ToList().Add(new ResidencySqlResult
                        //{
                        //    Torque = _torque
                        //});

                        summed.ResidencySqlResult.Add(new ResidencySqlResult
                        {
                            Torque = _torque
                        });
                    }

                    // Get location of torque to put values into
                    //                    int n_t = summed.ResidencySqlResult.ToList().FindIndex(a => a.Torque == _torque);
                    int n_t = summed.ResidencySqlResult.FindIndex(a => a.Torque == _torque);
                    foreach (Speeds speeds_group in torque_group.Speeds)
                    {
                        // Check if speed already exists
                        if (summed.ResidencySqlResult[0].Speeds.Any(a => a.Speed == speeds_group.Speed))
                        {
                            // Increment speed minutes value
                            int n_s = summed.ResidencySqlResult[0].Speeds.ToList().FindIndex(a => a.Speed == speeds_group.Speed);
                            summed.ResidencySqlResult.ToList()[0].Speeds.ToList()[n_s].Minutes += speeds_group.Minutes;
                        }
                        else
                        {
                            // Add the missing speed value and first minute count
                            summed.ResidencySqlResult[n_t].Speeds.Add(new Speeds
                            {
                                Minutes = speeds_group.Minutes,
                                Speed = speeds_group.Speed
                            });
                        }
                    }
                }
            }

            results.Insert(0, summed);

            return results;
        }
    }
}
