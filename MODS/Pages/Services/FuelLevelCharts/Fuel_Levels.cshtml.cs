using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

namespace MODS.Pages.Services.FuelLevelCharts
{
    [BindProperties]
    public class Fuel_LevelsModel : PageModel
    {
        public string tankNo { get; set; }
        public string channelName { get; set; }
        public JsonResult OnPostGetFuelLevelData()
        {
            List<List<decimal>> result = new List<List<decimal>>();
            using (TestEngContext context = new TestEngContext())
            {
                int volumeId = context.FuelTankChannels.Where(x => x.FuelTankChannelsName == "VOLUME").Select(x => x.FuelTankChannelsId).FirstOrDefault();
                int ullageId = context.FuelTankChannels.Where(x => x.FuelTankChannelsName == "ULLAGE").Select(x => x.FuelTankChannelsId).FirstOrDefault();
                var lastDate = context.FuelTankLevels.OrderByDescending(x => x.FuelTankLevelsId).Select(x => x.FuelTankDate).FirstOrDefault();
                var volumes = context.FuelTankLevels.Where(x => x.FuelTankDate == lastDate && x.FuelTankChannelsId == volumeId).Select(x => (decimal)x.FuelTankValue).ToList();
                var ullages = context.FuelTankLevels.Where(x => x.FuelTankDate == lastDate && x.FuelTankChannelsId == ullageId).Select(x => (decimal)x.FuelTankValue).ToList();
                //for (int i = 0; i < volumes.Count(); i++)
                //{
                //    result.Add(new fuelLevelsSnapshot
                //    {
                //        tankNo = (int)volumes[i].TankTypeId,
                //        volume = (decimal)volumes[i].FuelTankValue,
                //        ullage = (decimal)ullages[i].FuelTankValue
                //    });
                //}
                result.Add(volumes);
                result.Add(ullages);
            }
            return new JsonResult(JsonConvert.SerializeObject(result));
        }
    }

    class fuelLevelsSnapshot
    {
        public int tankNo;
        public decimal volume;
        public decimal ullage;
    }
}