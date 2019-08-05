using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Utils.EngineConfigurationUtils.Oil
{
	public static class EngineConfig_LoadOil
	{
		public static void Load(TestEngDb.Oil oil)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.oilManufacturer, oil.OilType.OilManufacturer);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.oilRange, oil.OilType.OilRange);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.oilGrade, oil.OilType.OilGrade);
			httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.oilId, oil.OilId);
		}
	}
}