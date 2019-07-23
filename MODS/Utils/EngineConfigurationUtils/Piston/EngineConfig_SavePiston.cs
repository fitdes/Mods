using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Piston
{
	public static class EngineConfig_SavePiston
	{
		public static void Insert(int engId, PistonConfig pistonConfig, TestEngContext context)
		{
			pistonConfig.EngId = engId;
			context.PistonConfig.Add(pistonConfig);
			context.SaveChanges();
		}
		public static void Update(int pistonConfigId, PistonConfig newPistonConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "PistonConfigId", "PistonConfigUpdated", "EngId", "Eng", "PistonId1Navigation",
				"PistonId2Navigation", "PistonId3Navigation", "PistonId4Navigation", "PistonId5Navigation", "PistonId6Navigation", "PistonId7Navigation",
				"PistonId8Navigation", "PistonId9Navigation", "PistonId10Navigation", "PistonId11Navigation", "PistonId12Navigation" };
			ContextCompareSet.CompareAndSet(pistonConfigId, newPistonConfig, ignoreList, context);
		}
	}
}