using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.TestEngDbModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFHeadSession
	{
		public static (int, List<Head>) Head(HeadConfig config)
		{
			int count = 0;
			List<Head> list = new List<Head>();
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
						list.Add(head);
						//manufacturer
						httpAccess.HttpContext.Session.SetString("engineConfig_head_manufacturer" + i, head.HeadType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_head_partNo" + i, head.HeadType.HeadPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_head_serialNo" + i, head.HeadSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_head_location" + i,
							config.GetType().GetProperty("HeadLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_headConfigId", config.HeadConfigId);
			}
			return (count, list);
		}
	}
}