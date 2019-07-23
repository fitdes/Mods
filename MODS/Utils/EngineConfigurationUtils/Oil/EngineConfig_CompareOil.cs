using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Oil
{
	public static class EngineConfig_CompareOil
	{
		public static (bool, TestEngDb.Oil) Compare(int oilLoadId, EngineConfig_Oil data, TestEngContext context)
		{
			TestEngDb.Oil oil = new TestEngDb.Oil
			{
				OilTypeId = context.OilType
					.Where(x => x.OilManufacturer == data.Manufacturer
						&& x.OilRange == data.Range
						&& x.OilGrade == data.Grade)
					.Select(x => x.OilTypeId)
					.Single()
			};
			var oilLoad = oilLoadId != 0 ? context.Oil
				.Where(x => x.OilId == oilLoadId)
				.Include(x => x.OilType)
				.Single()
				: new TestEngDb.Oil();
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilUpdated", "EmployeeId", "Employee",
				"OilAdded", "OilRemoved", "OilTestNo", "OilCellHours", "TestRecordId", "TestRecord" };
			return (TypeComparison.Compare(oilLoad, oil, ignoreList), oil);
		}
	}
}