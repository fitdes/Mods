using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Linq;

namespace MODS.Utils.EngineConfigurationUtils.Inj
{
	public static class EngineConfig_LoadInj
	{
		public static int Load(InjConfig config)
		{
			int count = 0;
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 12; i++)
				{
					int injId = Convert.ToInt32(config.GetType().GetProperty("InjId" + i).GetValue(config, null));
					if (injId != 0)
					{
						count++;
						var inj = context.Inj.Where(x => x.InjId == injId)
							.Include(x => x.InjType)
							.Include(x => x.InjType.Manufacturer)
							.Single();
						//type
						if (i == 1)
							httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injType, inj.InjType.InjType1);
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injManufacturer + i, inj.InjType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injPartNo + i, inj.InjType.InjPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injSerialNo + i, inj.InjSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injLoc + i,
							config.GetType().GetProperty("InjLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.injConfigId, config.InjConfigId);
			}
			return count;
		}
	}
}