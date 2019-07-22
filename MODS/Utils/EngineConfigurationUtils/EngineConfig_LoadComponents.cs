using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class EngineConfig_LoadComponents
	{
		public static (List<Turbo>, TurbConfig) GetTurbos(int turbConfigId, TestEngContext context)
		{
			//get turbConfig
			var turbConfig = turbConfigId != 0 ? context.TurbConfig.Where(x => x.TurbConfigId == turbConfigId).Single() : new TurbConfig();
			//get turbos and assign to list
			List<Turbo> turbList = new List<Turbo>();
			for (int i = 1; i <= 4; i++)
			{
				int turbId = Convert.ToInt32(turbConfig.GetType().GetProperty("TurbId" + i).GetValue(turbConfig, null));
				var turb = turbId != 0 ? context.Turbo
					.Where(x => x.TurbId == turbId)
					.Include(x => x.TurbType)
					.Include(x => x.TurbType.BoostingType)
					.Include(x => x.TurbType.Manufacturer)
					.Single() : new Turbo();
				turbList.Add(turb);
			}
			//return
			return (turbList, turbConfig);
		}
		public static (List<Cam>, CamConfig) GetCams(int camConfigId, TestEngContext context)
		{
			var camConfig = camConfigId != 0 ? context.CamConfig.Where(x => x.CamConfigId == camConfigId).Single() : new CamConfig();
			List<Cam> camList = new List<Cam>();
			for (int i = 1; i <= 4; i++)
			{
				int camId = Convert.ToInt32(camConfig.GetType().GetProperty("CamId" + i).GetValue(camConfig, null));
				var cam = camId != 0 ? context.Cam
					.Where(x => x.CamId == camId)
					.Include(x => x.CamType)
					.Single() : new Cam();
				camList.Add(cam);
			}
			return (camList, camConfig);
		}
		public static (List<Head>, HeadConfig) GetHeads(int headConfigId, TestEngContext context)
		{
			var headConfig = headConfigId != 0 ? context.HeadConfig.Where(x => x.HeadConfigId == headConfigId).Single() : new HeadConfig();
			List<Head> headList = new List<Head>();
			for (int i = 1; i <= 4; i++)
			{
				int headId = Convert.ToInt32(headConfig.GetType().GetProperty("HeadId" + i).GetValue(headConfig, null));
				var head = headId != 0 ? context.Head
					.Where(x => x.HeadId == headId)
					.Include(x => x.HeadType)
					.Include(x => x.HeadType.Manufacturer)
					.Single() : new Head();
				headList.Add(head);
			}
			return (headList, headConfig);
		}
		public static (List<Inj>, InjConfig) GetInjs(int injConfigId, TestEngContext context)
		{
			var injConfig = injConfigId != 0 ? context.InjConfig.Where(x => x.InjConfigId == injConfigId).Single() : new InjConfig();
			List<Inj> injList = new List<Inj>();
			for (int i = 1; i <= 12; i++)
			{
				int injId = Convert.ToInt32(injConfig.GetType().GetProperty("InjId" + i).GetValue(injConfig, null));
				var inj = injId != 0 ? context.Inj
					.Where(x => x.InjId == injId)
					.Include(x => x.InjType)
					.Include(x => x.InjType.Manufacturer)
					.Single() : new Inj();
				injList.Add(inj);
			}
			return (injList, injConfig);
		}
		public static (List<Piston>, PistonConfig) GetPistons(int pistonConfigId, TestEngContext context)
		{
			var pistonConfig = pistonConfigId != 0 ? context.PistonConfig.Where(x => x.PistonConfigId == pistonConfigId).Single() : new PistonConfig();
			List<Piston> pistonList = new List<Piston>();
			for (int i = 1; i <= 12; i++)
			{
				int pistonId = Convert.ToInt32(pistonConfig.GetType().GetProperty("PistonId" + i).GetValue(pistonConfig, null));
				var piston = pistonId != 0 ? context.Piston
					.Where(x => x.PistonId == pistonId)
					.Include(x => x.PistonType)
					.Include(x => x.PistonType.Manufacturer)
					.Single() : new Piston();
				pistonList.Add(piston);
			}
			return (pistonList, pistonConfig);
		}
	}
}