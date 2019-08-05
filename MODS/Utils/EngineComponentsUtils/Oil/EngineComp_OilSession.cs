using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Oil
{
	public static class EngineComp_OilSession
	{
		public static void OilType(OilType oilType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.oilManufacturer, oilType.OilManufacturer);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.oilRange, oilType.OilRange);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.oilGrade, oilType.OilGrade);
		}
	}
}