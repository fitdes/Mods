using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Cam
{
	public static class EngineConfig_SaveCam
	{
		public static void Insert(int engId, CamConfig camConfig, TestEngContext context)
		{
			camConfig.EngId = engId;
			context.CamConfig.Add(camConfig);
			context.SaveChanges();
		}
		public static void Update(int camConfigId, CamConfig newCamConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "CamConfigId", "CamConfigUpdated", "EngId", "Eng", "CamId1Navigation",
				"CamId2Navigation", "CamId3Navigation", "CamId4Navigation" };
			ContextCompareSet.CompareAndSet(camConfigId, newCamConfig, ignoreList, context);
		}
	}
}