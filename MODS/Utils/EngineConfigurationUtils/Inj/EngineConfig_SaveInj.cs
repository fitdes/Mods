using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Inj
{
	public static class EngineConfig_SaveInj
	{
		public static void Insert(int engId, InjConfig injConfig, TestEngContext context)
		{
			injConfig.EngId = engId;
			context.InjConfig.Add(injConfig);
			context.SaveChanges();
		}
		public static void Update(int injConfigId, InjConfig newInjConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "InjConfigId", "InjConfigUpdated", "EngId", "Eng", "InjId1Navigation",
				"InjId2Navigation", "InjId3Navigation", "InjId4Navigation", "InjId5Navigation", "InjId6Navigation", "InjId7Navigation",
				"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation", "InjId13Navigation",
				"InjId14Navigation", "InjId15Navigation", "InjId16Navigation", "InjId17Navigation", "InjId18Navigation", "InjId19Navigation",
				"InjId20Navigation", "InjId21Navigation", "InjId22Navigation", "InjId23Navigation", "InjId24Navigation" };
			ContextCompareSet.CompareAndSet(injConfigId, newInjConfig, ignoreList, context);
		}
	}
}