using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Turbo
{
    public static class EngineConfig_CompareTurbo
    {
        public static (bool, TurbConfig) Compare(int turbConfigIdLoad, List<EngineConfig_Turbo> data, TestEngContext context)
        {
            //initialise variables
            bool changed = false;

            //new config and components
            //init
            TurbConfig turbConfig = new TurbConfig();
            List<TestEngDb.Turbo> turbList = new List<TestEngDb.Turbo>();
            for (int i = 1; i <= data.Count; i++)
            {
                //load turbos based on form data and assign to new turbConfig entity
                if (data[i - 1] != null)
                {
                    //get turbo --> make sure to include all (relevant) child components
                    var turb = context.Turbo
                        .Where(x => x.TurbType.BoostingType.BoostingType1 == data[i - 1].BoostingType
                            && x.TurbType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
                            && x.TurbType.CustomerPn == data[i - 1].CustomerPartNo
                            && x.TurbSn == data[i - 1].SerialNo)
                        .Include(x => x.TurbType)
                        .Include(x => x.TurbType.BoostingType)
                        .Include(x => x.TurbType.Manufacturer)
                        .SingleOrDefault();
                    if (turb != null)
                    {
                        //add to list for comparison 
                        turbList.Add(turb);
                        //assign turbo id and location to config (reflection)
                        turbConfig.GetType().GetProperty("TurbId" + i).SetValue(turbConfig, turb.TurbId);
                        turbConfig.GetType().GetProperty("TurbLoc" + i).SetValue(turbConfig, data[i - 1].Location);
                    }
                }
            }

            //old config and components
            //init --> get turbconfig from id parameter
            var turbConfigLoad = turbConfigIdLoad != 0 ? context.TurbConfig.Where(x => x.TurbConfigId == turbConfigIdLoad).Single() : new TurbConfig();
            List<TestEngDb.Turbo> turbListLoad = new List<TestEngDb.Turbo>();
            for (int i = 1; i <= 4; i++)
            {
                //get turbos and assign to list
                int turbId = Convert.ToInt32(turbConfigLoad.GetType().GetProperty("TurbId" + i).GetValue(turbConfigLoad, null));
                if (turbId != 0)
                {
                    var turb = context.Turbo
                    .Where(x => x.TurbId == turbId)
                    .Include(x => x.TurbType)
                    .Include(x => x.TurbType.BoostingType)
                    .Include(x => x.TurbType.Manufacturer)
                    .Single();
                    //add to list for comparison
                    if (turb != null)
                    {
                        turbListLoad.Add(turb);
                    }
                }
            }

            //compare turbo count
            if (turbList.Count != turbListLoad.Count)
            {
                changed = true;
            }
            else
            {
                //compare turbos individually
                for (int i = 0; i < turbList.Count; i++)
                {
                    //compare turbo
                    List<string> turbIgnoreList = new List<string> { "TurbId", "TurbAdded", "TurbType", "TurbConfigTurbId1Navigation",
                    "TurbConfigTurbId2Navigation", "TurbConfigTurbId3Navigation", "TurbConfigTurbId4Navigation" };
                    changed = TypeComparison.Compare(turbList[i], turbListLoad[i], turbIgnoreList);
                }
                //compare config
                List<string> turbConfigIgnoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
                "TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
                changed = TypeComparison.Compare(turbConfig, turbConfigLoad, turbConfigIgnoreList);
            }
            //return
            return (changed, turbConfig);
        }
    }
}