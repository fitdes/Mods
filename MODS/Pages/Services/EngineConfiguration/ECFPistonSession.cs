using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.TestEngDbModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFPistonSession
	{
		public static (int, List<Piston>) Piston(PistonConfig config)
		{
			int count = 0;
			List<Piston> list = new List<Piston>();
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
						list.Add(piston);
						//manufacturer
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_manufacturer" + i, piston.PistonType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_partNo" + i, piston.PistonType.PistonPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_serialNo" + i, piston.PistonSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_location" + i,
							config.GetType().GetProperty("PistonLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_pistonConfigId", config.PistonConfigId);
			}
			return (count, list);
		}
	}
}