using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils
{
	public static class EngineComponentSession
	{
		public static void TurbType (TurbType turbType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newBoost_boostingType", turbType.BoostingType.BoostingType1);
			http.HttpContext.Session.SetString("newBoost_manufacturer", turbType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString("newBoost_customerPn", turbType.CustomerPn);
			if (turbType.ManufacturerPn != null)
				http.HttpContext.Session.SetString("newBoost_manufacturerPn", turbType.ManufacturerPn);
		}
		public static void Turbo (Turbo turbo)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newBoost_boostingType", turbo.TurbType.BoostingType.BoostingType1);
			http.HttpContext.Session.SetString("newBoost_manufacturer", turbo.TurbType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString("newBoost_customerPn", turbo.TurbType.CustomerPn);
			if (turbo.TurbType.ManufacturerPn != null)
				http.HttpContext.Session.SetString("newBoost_manufacturerPn", turbo.TurbType.ManufacturerPn);
			http.HttpContext.Session.SetString("newBoost_serialNo", turbo.TurbSn);
		}
	}
}
