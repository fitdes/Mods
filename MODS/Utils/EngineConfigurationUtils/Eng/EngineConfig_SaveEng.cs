using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Eng
{
	public static class EngineConfig_SaveEng
	{
		public static int Insert(TestEngDb.Eng eng, TestEngContext context)
		{
			context.Eng.Add(eng);
			context.SaveChanges();
			return eng.EngId;
		}
		public static void Update(int engId, TestEngDb.Eng newEng, TestEngContext context)
		{
			newEng.EngEdited = DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss");
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "Employee", "EngUpdated", "Oil",
				"Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			ContextCompareSet.CompareAndSet(engId, newEng, ignoreList, context);
		}
	}
}