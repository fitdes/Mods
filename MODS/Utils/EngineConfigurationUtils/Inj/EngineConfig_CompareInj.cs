using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Inj
{
	public static class EngineConfig_CompareInj
	{
		public static (bool, InjConfig) Compare(int injConfigIdLoad, List<EngineConfig_Inj> data, string injType, TestEngContext context)
		{
			bool changed = false;

			InjConfig injConfig = new InjConfig();
			List<TestEngDb.Inj> injList = new List<TestEngDb.Inj>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var inj = context.Inj
						.Where(x => x.InjType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.InjType.InjType1 == injType
							&& x.InjType.InjPartNo == data[i - 1].PartNo
							&& x.InjSn == data[i - 1].SerialNo)
						.Include(x => x.InjType)
						.Include(x => x.InjType.Manufacturer)
						.SingleOrDefault();
					if (inj != null)
					{
						injList.Add(inj);
						injConfig.GetType().GetProperty("InjId" + i).SetValue(injConfig, inj.InjId);
						injConfig.GetType().GetProperty("InjLoc" + i).SetValue(injConfig, data[i - 1].Location);
					}
				}
			}

			var injConfigLoad = injConfigIdLoad != 0 ? context.InjConfig.Where(x => x.InjConfigId == injConfigIdLoad).Single() : new InjConfig();
			List<TestEngDb.Inj> injListLoad = new List<TestEngDb.Inj>();
			for (int i = 1; i <= 24; i++)
			{
				int injId = Convert.ToInt32(injConfigLoad.GetType().GetProperty("InjId" + i).GetValue(injConfigLoad, null));
				if (injId != 0)
				{
					var inj = context.Inj
					.Where(x => x.InjId == injId)
					.Include(x => x.InjType)
					.Include(x => x.InjType.Manufacturer)
					.SingleOrDefault();
					if (inj != null)
					{
						injListLoad.Add(inj);
					}
				}
			}

			if (injList.Count != injListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < injList.Count; i++)
				{
					List<string> injIgnoreList = new List<string> { "InjId", "InjAdded", "InjType", "InjConfigInjId1Navigation",
						"InjConfigInjId2Navigation", "InjConfigInjId3Navigation", "InjConfigInjId4Navigation", "InjConfigInjId5Navigation",
						"InjConfigInjId6Navigation", "InjConfigInjId7Navigation", "InjConfigInjId8Navigation", "InjConfigInjId9Navigation",
						"InjConfigInjId10Navigation", "InjConfigInjId11Navigation", "InjConfigInjId12Navigation", "InjConfigInjId13Navigation",
						"InjConfigInjId14Navigation", "InjConfigInjId15Navigation", "InjConfigInjId16Navigation", "InjConfigInjId17Navigation",
						"InjConfigInjId18Navigation", "InjConfigInjId19Navigation", "InjConfigInjId20Navigation", "InjConfigInjId21Navigation",
						"InjConfigInjId22Navigation", "InjConfigInjId23Navigation", "InjConfigInjId24Navigation" };
					changed = TypeComparison.Compare(injList[i], injListLoad[i], injIgnoreList);
				}
				List<string> injConfigIgnoreList = new List<string> { "InjConfigId", "InjConfigUpdated", "EngId", "Eng", "InjId1Navigation",
					"InjId2Navigation", "InjId3Navigation", "InjId4Navigation", "InjId5Navigation", "InjId6Navigation", "InjId7Navigation",
					"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation", "InjId13Navigation",
					"InjId14Navigation", "InjId15Navigation", "InjId16Navigation", "InjId17Navigation", "InjId18Navigation", "InjId19Navigation",
					"InjId20Navigation", "InjId21Navigation", "InjId22Navigation", "InjId23Navigation", "InjId24Navigation" };
				changed = TypeComparison.Compare(injConfig, injConfigLoad, injConfigIgnoreList);
			}
			return (changed, injConfig);
		}
	}
}