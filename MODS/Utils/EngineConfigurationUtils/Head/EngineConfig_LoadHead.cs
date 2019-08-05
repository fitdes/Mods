using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Linq;

namespace MODS.Utils.EngineConfigurationUtils.Head
{
	public static class EngineConfig_LoadHead
	{
		public static int Load(HeadConfig config)
		{
			int count = 0;
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 4; i++)
				{
					int headId = Convert.ToInt32(config.GetType().GetProperty("HeadId" + i).GetValue(config, null));
					if (headId != 0)
					{
						count++;
						var head = context.Head.Where(x => x.HeadId == headId)
							.Include(x => x.HeadType)
							.Include(x => x.HeadType.Manufacturer)
							.Single();
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headManufacturer + i, head.HeadType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headPartNo + i, head.HeadType.HeadPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headSerialNo + i, head.HeadSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headLoc + i,
							config.GetType().GetProperty("HeadLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.headConfigId, config.HeadConfigId);
			}
			return count;
		}
	}
}