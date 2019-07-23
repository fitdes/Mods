using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Linq;

namespace MODS.Utils.EngineConfigurationUtils.Turbo
{
	public static class EngineConfig_LoadTurbo
	{
		public static int Load(TurbConfig config)
		{
			int count = 0;
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				//loop through all components in configuration
				for (int i = 1; i <= 4; i++)
				{
					//get component id
					int turbId = Convert.ToInt32(config.GetType().GetProperty("TurbId" + i).GetValue(config, null));
					if (turbId != 0)
					{
						count++;
						//get component data
						var turbo = context.Turbo.Where(x => x.TurbId == turbId)
							.Include(x => x.TurbType)
							.Include(x => x.TurbType.BoostingType)
							.Include(x => x.TurbType.Manufacturer)
							.Single();
						//store in session
						//boosting type
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostType + i, turbo.TurbType.BoostingType.BoostingType1);
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostManufacturer + i, turbo.TurbType.Manufacturer.Manufacturer1);
						//customer pn
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostCustomerPn + i, turbo.TurbType.CustomerPn);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostSerialNo + i, turbo.TurbSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostLoc + i,
							config.GetType().GetProperty("TurbLoc" + i).GetValue(config, null).ToString());
					}
				}
				//add config id to session for comparison later
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.turbConfigId, config.TurbConfigId);
			}
			return count;
		}
	}
}