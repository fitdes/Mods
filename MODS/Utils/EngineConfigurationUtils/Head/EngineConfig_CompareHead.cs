using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Head
{
	public static class EngineConfig_CompareHead
	{
		public static (bool, HeadConfig) Compare(int headConfigIdLoad, List<EngineConfig_Head> data, TestEngContext context)
		{
			bool changed = false;

			HeadConfig headConfig = new HeadConfig();
			List<TestEngDb.Head> headList = new List<TestEngDb.Head>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var head = context.Head
						.Where(x => x.HeadType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.HeadType.HeadPartNo == data[i - 1].PartNo
							&& x.HeadSn == data[i - 1].SerialNo)
						.Include(x => x.HeadType)
						.Include(x => x.HeadType.Manufacturer)
						.SingleOrDefault();
					if (head != null)
					{
						headList.Add(head);
						headConfig.GetType().GetProperty("HeadId" + i).SetValue(headConfig, head.HeadId);
						headConfig.GetType().GetProperty("HeadLoc" + i).SetValue(headConfig, data[i - 1].Location);
					}
				}
			}

			var headConfigLoad = headConfigIdLoad != 0 ? context.HeadConfig.Where(x => x.HeadConfigId == headConfigIdLoad).Single() : new HeadConfig();
			List<TestEngDb.Head> headListLoad = new List<TestEngDb.Head>();
			for (int i = 1; i <= 4; i++)
			{
				int headId = Convert.ToInt32(headConfigLoad.GetType().GetProperty("HeadId" + i).GetValue(headConfigLoad, null));
				if (headId != 0)
				{
					var head = context.Head
					.Where(x => x.HeadId == headId)
					.Include(x => x.HeadType)
					.Include(x => x.HeadType.Manufacturer)
					.SingleOrDefault();
					if (head != null)
					{
						headListLoad.Add(head);
					}
				}
			}

			if (headList.Count != headListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < headList.Count; i++)
				{
					List<string> headIgnoreList = new List<string> { "HeadId", "HeadAdded", "HeadType", "HeadConfigHeadId1Navigation",
					"HeadConfigHeadId2Navigation", "HeadConfigHeadId3Navigation", "HeadConfigHeadId4Navigation", "HeadMeas" };
					changed = TypeComparison.Compare(headList[i], headListLoad[i], headIgnoreList);
				}
				List<string> headConfigIgnoreList = new List<string> { "HeadConfigId", "HeadConfigUpdated", "EngId", "Eng", "HeadId1Navigation",
				"HeadId2Navigation", "HeadId3Navigation", "HeadId4Navigation" };
				changed = TypeComparison.Compare(headConfig, headConfigLoad, headConfigIgnoreList);
			}
			return (changed, headConfig);
		}
	}
}