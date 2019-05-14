using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.TestEngDbModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFCamSession
	{
		public static (int, List<Cam>) Cam(CamConfig config)
		{
			int count = 0;
			List<Cam> list = new List<Cam>();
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
						list.Add(cam);
						//cam type
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_type" + i, cam.CamType.CamType1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_partNo" + i, cam.CamType.CamPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_serialNo" + i, cam.CamSn);
						//mop
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_mop" + i,
							config.GetType().GetProperty("Mop" + i).GetValue(config, null).ToString());
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_location" + i,
							config.GetType().GetProperty("CamLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_camConfigId", config.CamConfigId);
			}
			return (count, list);
		}
	}
}