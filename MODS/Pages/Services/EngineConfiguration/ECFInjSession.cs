using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.TestEngDbModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFInjSession
	{
		public static (int, List<Inj>) Inj(InjConfig config)
		{
			int count = 0;
			List<Inj> list = new List<Inj>();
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
						list.Add(inj);
						//manufacturer
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_manufacturer" + i, inj.InjType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_partNo" + i, inj.InjType.InjPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_serialNo" + i, inj.InjSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_location" + i,
							config.GetType().GetProperty("InjLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_injConfigId", config.InjConfigId);
			}
			return (count, list);
		}
	}
}