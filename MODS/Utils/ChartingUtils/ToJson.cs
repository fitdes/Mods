using Newtonsoft.Json;
using MODS.Pages.Services.Charting;
using System.IO;
using System.Collections.Generic;

namespace MODS.Tools
{
    public static class ToJson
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

            foreach (EngLinkedResidencySqlResult item in results)
            {

                foreach (ResidencySqlResult TorqueCat in item.ResidencySqlResult)
                {
                    string _torque = TorqueCat.Torque;



                    foreach (Speeds speeds in TorqueCat.Speeds)
                    {

                    }
                }
            }

            results.Add(summed);

            return results;
        }
    }
}
