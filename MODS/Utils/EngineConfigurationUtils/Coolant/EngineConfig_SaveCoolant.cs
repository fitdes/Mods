using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Coolant
{
	public static class EngineConfig_SaveCoolant
	{
		public static void Insert(int engId, TestEngDb.Coolant coolant, TestEngContext context)
		{
			coolant.EngId = engId;
			context.Coolant.Add(coolant);
			context.SaveChanges();
		}
		public static void Update(int coolantId, TestEngDb.Coolant newCoolant, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantUpdated" };
			ContextCompareSet.CompareAndSet(coolantId, newCoolant, ignoreList, context);
		}
	}
}