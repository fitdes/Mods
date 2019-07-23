using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Piston
{
	public static class EngineConfig_ComparePiston
	{
		public static (bool, PistonConfig) Compare(int pistonConfigIdLoad, List<EngineConfig_Piston> data, TestEngContext context)
		{
			bool changed = false;

			PistonConfig pistonConfig = new PistonConfig();
			List<TestEngDb.Piston> pistonList = new List<TestEngDb.Piston>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var piston = context.Piston
						.Where(x => x.PistonType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.PistonType.PistonPartNo == data[i - 1].PartNo
							&& x.PistonSn == data[i - 1].SerialNo)
						.Include(x => x.PistonType)
						.Include(x => x.PistonType.Manufacturer)
						.SingleOrDefault();
					if (piston != null)
					{
						pistonList.Add(piston);
						pistonConfig.GetType().GetProperty("PistonId" + i).SetValue(pistonConfig, piston.PistonId);
						pistonConfig.GetType().GetProperty("PistonLoc" + i).SetValue(pistonConfig, data[i - 1].Location);
					}
				}
			}

			var pistonConfigLoad = pistonConfigIdLoad != 0 ? context.PistonConfig.Where(x => x.PistonConfigId == pistonConfigIdLoad).Single() : new PistonConfig();
			List<TestEngDb.Piston> pistonListLoad = new List<TestEngDb.Piston>();
			for (int i = 1; i <= 12; i++)
			{
				int pistonId = Convert.ToInt32(pistonConfigLoad.GetType().GetProperty("PistonId" + i).GetValue(pistonConfigLoad, null));
				if (pistonId != 0)
				{
					var piston = context.Piston
					.Where(x => x.PistonId == pistonId)
					.Include(x => x.PistonType)
					.Include(x => x.PistonType.Manufacturer)
					.SingleOrDefault();
					if (piston != null)
					{
						pistonListLoad.Add(piston);
					}
				}
			}

			if (pistonList.Count != pistonListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < pistonList.Count; i++)
				{
					List<string> pistonIgnoreList = new List<string> { "PistonId", "PistonAdded", "PistonType", "PistonConfigPistonId1Navigation",
					"PistonConfigPistonId2Navigation", "PistonConfigPistonId3Navigation", "PistonConfigPistonId4Navigation", "PistonConfigPistonId4Navigation",
					"PistonConfigPistonId5Navigation", "PistonConfigPistonId6Navigation", "PistonConfigPistonId7Navigation", "PistonConfigPistonId8Navigation",
					"PistonConfigPistonId9Navigation", "PistonConfigPistonId10Navigation", "PistonConfigPistonId11Navigation", "PistonConfigPistonId12Navigation" };
					changed = TypeComparison.Compare(pistonList[i], pistonListLoad[i], pistonIgnoreList);
				}
				List<string> pistonConfigIgnoreList = new List<string> { "PistonConfigId", "PistonConfigUpdated", "EngId", "Eng", "PistonId1Navigation",
					"PistonId2Navigation", "PistonId3Navigation", "PistonId4Navigation", "PistonId5Navigation", "PistonId6Navigation", "PistonId7Navigation",
					"PistonId8Navigation", "PistonId9Navigation", "PistonId10Navigation", "PistonId11Navigation", "PistonId12Navigation" };
				changed = TypeComparison.Compare(pistonConfig, pistonConfigLoad, pistonConfigIgnoreList);
			}
			return (changed, pistonConfig);
		}
	}
}