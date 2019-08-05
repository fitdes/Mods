using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils.Eng
{
	public static class EngineConfig_CompareEng
	{
		public static (bool, TestEngDb.Eng) Compare(int engLoadId, EngineConfig_Eng data, TestEngContext context)
		{
			//http context accessor to allow access to session values
			HttpContextAccessor http = new HttpContextAccessor();

			//init new engine and assign values --> id values use linq queries
			var eng = new TestEngDb.Eng
			{
				ProjectId = context.Project
					.Where(x => x.ProjectCode == data.ProjectCode.Split(new[] { ' ' }, 2)[0].Trim()
						&& x.EngineType == data.ProjectCode.Split(new[] { ' ' }, 2)[1].Trim())
					.Select(x => x.ProjectId)
					.Single(),
				EngNumb = data.EngNumb,
				EngDesc = data.EngDesc,
				CylNo = data.CylNo,
				EngTypeId = context.EngType
					.Where(x => x.EngType1 == data.Type)
					.Select(x => x.EngTypeId)
					.Single(),
				LocationTypeId = context.LocationType
					.Where(x => x.LocationType1 == data.Location)
					.Select(x => x.LocationTypeId)
					.Single(),
				EmployeeId = context.Employees.Where(x => x.UserName
						== http.HttpContext.Session.GetString(LoginSessionNames.userName))
					.Select(x => x.EmployeeId)
					.Single(),
				Bore = data.Bore,
				Stroke = data.Stroke,
				RodLength = data.RodLength,
				CrankOffset = data.CrankOffset,
				Cr = data.CompressionRatio,
				Capacity = data.Capacity,
				CrankThrow = data.CrankThrow,
				PinOffset = data.PinOffset
			};
			//get old engine
			var engLoad = engLoadId != 0 ? context.Eng
				.Where(x => x.EngId == engLoadId)
				.Single()
				: new TestEngDb.Eng();
			//compare old and new 
			//	--> properties in ignoreList are not compared, as they are not relevant to this form (mostly linked entity id's --> not important)
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "Employee",
				"EngUpdated", "Oil", "Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			//note that type comparison method returns TRUE if objects are DIFFERENT (i.e. TRUE if eng has changed)
			return (TypeComparison.Compare(engLoad, eng, ignoreList), eng);
		}
	}
}