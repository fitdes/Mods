using Microsoft.AspNetCore.Http;
using MODS.TestEngDbModels;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFCoolantSession
	{
		public static void Coolant(Coolant coolant)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString("engineConfig_coolant_type", coolant.CoolantType.CoolantType1);
			httpAccess.HttpContext.Session.SetString("engineConfig_coolant_ratio", coolant.CoolantType.CoolantRatio);
			httpAccess.HttpContext.Session.SetInt32("engineConfig_coolantId", coolant.CoolantId);
		}
	}
}
