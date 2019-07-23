using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Linq;

namespace MODS.Utils.EngineConfigurationUtils.Piston
{
	public static class EngineConfig_LoadPiston
	{
		public static int Load(PistonConfig config)
		{
			int count = 0;
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 12; i++)
				{
					int pistonId = Convert.ToInt32(config.GetType().GetProperty("PistonId" + i).GetValue(config, null));
					if (pistonId != 0)
					{
						count++;
						var piston = context.Piston.Where(x => x.PistonId == pistonId)
							.Include(x => x.PistonType)
							.Include(x => x.PistonType.Manufacturer)
							.Single();
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonManufacturer + i, piston.PistonType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonPartNo + i, piston.PistonType.PistonPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonSerialNo + i, piston.PistonSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonLoc + i,
							config.GetType().GetProperty("PistonLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.pistonConfigId, config.PistonConfigId);
			}
			return count;
		}
	}
}