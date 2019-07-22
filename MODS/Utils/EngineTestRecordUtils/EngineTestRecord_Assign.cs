using MODS.Pages.Services.EngineTestRecord;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.EngineTestRecordUtils
{
	public static class EngineTestRecord_Assign
	{
		public static TestRecord TestRecordEmployee(TestRecord testRecord, string employeeName, TestEngContext context)
		{
			string[] name = employeeName.Split(new[] { ' ' }, 2);
			testRecord.EmployeeId = context.Employees.Where(x => x.FirstName == name[0] && x.LastName == name[1]).Single().EmployeeId;
			return testRecord;
		}
		public static List<OilMeas> OilMeasEmployee(List<OilMeas> oilMeasList, string employeeName, TestEngContext context)
		{
			string[] name = employeeName.Split(new[] { ' ' }, 2);
			foreach(OilMeas o in oilMeasList)
			{
				o.EmployeeId = context.Employees.Where(x => x.FirstName == name[0] && x.LastName == name[1]).Single().EmployeeId;
			}
			return oilMeasList;
		}
		public static void OilService(Oil newOil, int oilId, string employeeName, TestEngContext context)
		{
			//get exisiting oil from db
			var oil = context.Oil.Where(x => x.OilId == oilId).SingleOrDefault();
			if (oil != null)
			{
				//assign values
				string[] name = employeeName.Split(new[] { ' ' }, 2);
				oil.EmployeeId = context.Employees.Where(x => x.FirstName == name[0] && x.LastName == name[1]).Single().EmployeeId;
				oil.OilAdded = newOil.OilAdded;
				oil.OilRemoved = newOil.OilRemoved;
				oil.OilTestNo = newOil.OilTestNo;
				oil.OilCellHours = newOil.OilCellHours;
				oil.TestRecordId = newOil.TestRecordId;
				//changes saved in next level
			}
		}
		public static EngHealth HealthCheckCylinderData(EngHealth healthCheck, List<CylData> cylDataList, TestEngContext context)
		{
			for(int i = 1; i <= cylDataList.Count; i++)
			{
				healthCheck.GetType().GetProperty("PlugCond" + i).SetValue(healthCheck, cylDataList[i - 1].PlugCond);
				healthCheck.GetType().GetProperty("CompressCyl" + i).SetValue(healthCheck, cylDataList[i - 1].CompPress);
				healthCheck.GetType().GetProperty("LeakCyl" + i).SetValue(healthCheck, cylDataList[i - 1].Leakage);
				healthCheck.GetType().GetProperty("PlugGap" + i).SetValue(healthCheck, cylDataList[i - 1].PlugGap);
				healthCheck.GetType().GetProperty("PlugTorque" + i).SetValue(healthCheck, cylDataList[i - 1].PlugFitTorque);
			}
			return healthCheck;
		}
	}
}