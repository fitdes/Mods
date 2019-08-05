using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Turbo
{
	public static class EngineConfig_SaveTurbo
	{
		public static void Insert(int engId, TurbConfig turbConfig, TestEngContext context)
		{
			if (turbConfig != null)
			{
				turbConfig.EngId = engId;
				context.TurbConfig.Add(turbConfig);
				context.SaveChanges();
			}
		}
		public static void Update(int turbConfigId, TurbConfig newTurbConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
				"TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
			ContextCompareSet.CompareAndSet(turbConfigId, newTurbConfig, ignoreList, context);
		}
	}
}