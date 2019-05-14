using Microsoft.AspNetCore.Http;
using MODS.TestEngDbModels;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFOilSession
	{
		public static void Oil(Oil oil)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString("engineConfig_oil_manufacturer", oil.OilType.OilManufacturer);
			httpAccess.HttpContext.Session.SetString("engineConfig_oil_range", oil.OilType.OilRange);
			httpAccess.HttpContext.Session.SetString("engineConfig_oil_grade", oil.OilType.OilGrade);
			httpAccess.HttpContext.Session.SetInt32("engineConfig_oilId", oil.OilId);
		}
	}
}
