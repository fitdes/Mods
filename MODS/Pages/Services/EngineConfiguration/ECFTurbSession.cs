using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.TestEngDbModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFTurbSession
	{
		public static (int, List<Turbo>) Turbo(TurbConfig config)
		{
			int count = 0;
			List<Turbo> list = new List<Turbo>();
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 4; i++)
				{
					int turbId = Convert.ToInt32(config.GetType().GetProperty("TurbId" + i).GetValue(config, null));
					if (turbId != 0)
					{
						if (config.TurbLoc1 == "Null Placeholder")
						{
							continue;
						}
						count++;
						var turbo = context.Turbo.Where(x => x.TurbId == turbId)
							.Include(x => x.TurbType)
							.Include(x => x.TurbType.BoostingType)
							.Include(x => x.TurbType.Manufacturer)
							.Single();
						list.Add(turbo);
						//boosting type
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_type" + i, turbo.TurbType.BoostingType.BoostingType1);
						//manufacturer
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_manufacturer" + i, turbo.TurbType.Manufacturer.Manufacturer1);
						//customer pn
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_customerPartNo" + i, turbo.TurbType.CustomerPn);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_serialNo" + i, turbo.TurbSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_location" + i,
							config.GetType().GetProperty("TurbLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_turbConfigId", config.TurbConfigId);
			}
			return (count, list);
		}
	}
}