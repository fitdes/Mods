using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Head
{
	public class EngineConfig_SaveHead
	{
		public static void Insert(int engId, HeadConfig headConfig, TestEngContext context)
		{
			headConfig.EngId = engId;
			context.HeadConfig.Add(headConfig);
			context.SaveChanges();
		}
		public static void Update(int headConfigId, HeadConfig newHeadConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "HeadConfigId", "HeadConfigUpdated", "EngId", "Eng", "HeadId1Navigation",
				"HeadId2Navigation", "HeadId3Navigation", "HeadId4Navigation" };
			ContextCompareSet.CompareAndSet(headConfigId, newHeadConfig, ignoreList, context);
		}
	}
}