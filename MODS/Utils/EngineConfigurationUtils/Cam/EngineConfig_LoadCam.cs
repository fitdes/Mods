using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Linq;

namespace MODS.Utils.EngineConfigurationUtils.Cam
{
	public static class EngineConfig_LoadCam
	{
		public static int Load(CamConfig config)
		{
			int count = 0;
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 4; i++)
				{
					int camId = Convert.ToInt32(config.GetType().GetProperty("CamId" + i).GetValue(config, null));
					if (camId != 0)
					{
						count++;
						var cam = context.Cam.Where(x => x.CamId == camId)
							.Include(x => x.CamType)
							.Single();
						//cam type
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camType + i, cam.CamType.CamType1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camPartNo + i, cam.CamType.CamPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camSerialNo + i, cam.CamSn);
						//mop
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camMop + i,
							config.GetType().GetProperty("Mop" + i).GetValue(config, null).ToString());
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camLoc + i,
							config.GetType().GetProperty("CamLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.camConfigId, config.CamConfigId);
			}
			return count;
		}
	}
}