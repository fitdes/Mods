using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Cam
{
	public static class EngineConfig_CompareCam
	{
		public static (bool, CamConfig) Compare(int camConfigIdLoad, List<EngineConfig_Cam> data, TestEngContext context)
		{
			bool changed = false;

			CamConfig camConfig = new CamConfig();
			List<TestEngDb.Cam> camList = new List<TestEngDb.Cam>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var cam = context.Cam
						.Where(x => x.CamType.CamType1 == data[i - 1].Type
							&& x.CamType.CamPartNo == data[i - 1].PartNo
							&& x.CamSn == data[i - 1].SerialNo)
						.Include(x => x.CamType)
						.SingleOrDefault();
					if (cam != null)
					{
						camList.Add(cam);
						camConfig.GetType().GetProperty("CamId" + i).SetValue(camConfig, cam.CamId);
						camConfig.GetType().GetProperty("CamLoc" + i).SetValue(camConfig, data[i - 1].Location);
						camConfig.GetType().GetProperty("Mop" + i).SetValue(camConfig, data[i - 1].MOP);
					}
				}
			}

			var camConfigLoad = camConfigIdLoad != 0 ? context.CamConfig.Where(x => x.CamConfigId == camConfigIdLoad).Single() : new CamConfig();
			List<TestEngDb.Cam> camListLoad = new List<TestEngDb.Cam>();
			for (int i = 1; i <= 4; i++)
			{
				int camId = Convert.ToInt32(camConfigLoad.GetType().GetProperty("CamId" + i).GetValue(camConfigLoad, null));
				if (camId != 0)
				{
					var cam = context.Cam
					.Where(x => x.CamId == camId)
					.Include(x => x.CamType)
					.Single();
					if (cam != null)
					{
						camListLoad.Add(cam);
					}
				}
			}

			if (camList.Count != camListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < camList.Count; i++)
				{
					List<string> camIgnoreList = new List<string> { "CamId", "CamAdded", "CamType", "CamConfigCamId1Navigation", "CamConfigCamId2Navigation",
					"CamConfigCamId3Navigation", "CamConfigCamId4Navigation" };
					changed = TypeComparison.Compare(camList[i], camListLoad[i], camIgnoreList);
				}
				List<string> camConfigIgnoreList = new List<string> { "CamConfigId", "CamConfigUpdated", "EngId", "Eng", "CamId1Navigation",
				"CamId2Navigation", "CamId3Navigation", "CamId4Navigation" };
				changed = TypeComparison.Compare(camConfig, camConfigLoad, camConfigIgnoreList);
			}
			return (changed, camConfig);
		}
	}
}