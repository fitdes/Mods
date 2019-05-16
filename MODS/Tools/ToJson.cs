using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using MODS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Rewrite.Internal.UrlMatches;
using Newtonsoft.Json;
using MODS.Pages.Services.Graphing;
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
