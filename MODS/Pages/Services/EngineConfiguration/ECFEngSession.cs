using Microsoft.AspNetCore.Http;
using MODS.TestEngDbModels;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFEngSession
	{
		public static void Eng(Eng eng)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString("engineConfig_project", eng.Project.ProjectCode + " " + eng.Project.EngineType);
			httpAccess.HttpContext.Session.SetString("engineConfig_engineNumber", eng.EngNumb);
			httpAccess.HttpContext.Session.SetString("engineConfig_description", eng.EngDesc);
			httpAccess.HttpContext.Session.SetString("engineConfig_cylinders", eng.CylNo.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_engineType", eng.EngType.EngType1);
			httpAccess.HttpContext.Session.SetString("engineConfig_location", eng.LocationType.LocationType1);
			httpAccess.HttpContext.Session.SetString("engineConfig_bore", eng.Bore.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_stroke", eng.Stroke.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_rodLength", eng.RodLength.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_crankThrow", eng.CrankThrow.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_compressionRatio", eng.Cr.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_crankOffset", eng.CrankOffset.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_pinOffset", eng.PinOffset.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_capacity", eng.Capacity.ToString());
			//id for comparison
			httpAccess.HttpContext.Session.SetInt32("engineConfig_engineId", eng.EngId);
		}
	}
}
