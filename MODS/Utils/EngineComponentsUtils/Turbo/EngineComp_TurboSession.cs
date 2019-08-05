using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Turbo
{
	public static class EngineComp_TurboSession
	{
		public static void TurbType(TurbType turbType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostType, turbType.BoostingType.BoostingType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturer, turbType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostCustomerPn, turbType.CustomerPn);
			if (turbType.ManufacturerPn != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturerPn, turbType.ManufacturerPn);
		}
		public static void Turbo(TestEngDb.Turbo turbo)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostType, turbo.TurbType.BoostingType.BoostingType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturer, turbo.TurbType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostCustomerPn, turbo.TurbType.CustomerPn);
			if (turbo.TurbType.ManufacturerPn != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturerPn, turbo.TurbType.ManufacturerPn);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostSerialNo, turbo.TurbSn);
		}
	}
}