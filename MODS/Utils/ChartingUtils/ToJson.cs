using Newtonsoft.Json;
using MODS.Pages.Services.Charting;
using System.IO;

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
    }
}
