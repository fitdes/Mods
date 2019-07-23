using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils.Oil
{
	public static class EngineConfig_SaveOil
	{
		public static void Insert(int engId, TestEngDb.Oil oil, TestEngContext context)
		{
			oil.EngId = engId;
			context.Oil.Add(oil);
			context.SaveChanges();
		}
		public static void Update(int oilId, TestEngDb.Oil newOil, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilUpdated", "EmployeeId", "Employee",
				"OilAdded", "OilRemoved", "OilTestNo", "OilCellHours", "TestRecordId", "TestRecord" };
			ContextCompareSet.CompareAndSet(oilId, newOil, ignoreList, context);
		}
	}
}