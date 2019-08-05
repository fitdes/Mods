using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Coolant
{
	public static class EngineConfig_CompareCoolant
	{
		public static (bool, TestEngDb.Coolant) Compare(int coolantId, EngineConfig_Coolant data, TestEngContext context)
		{
			TestEngDb.Coolant coolant = new TestEngDb.Coolant
			{
				CoolantTypeId = context.CoolantType
				.Where(x => x.CoolantType1 == data.Type
					&& x.CoolantRatio == data.Ratio)
					.Select(x => x.CoolantTypeId)
					.Single()
			};
			var oldCoolant = coolantId != 0 ? context.Coolant
				.Where(x => x.CoolantId == coolantId)
				.Include(x => x.CoolantType)
				.Single()
				: new TestEngDb.Coolant();
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantUpdated" };
			return (TypeComparison.Compare(oldCoolant, coolant, ignoreList), coolant);
		}
	}
}