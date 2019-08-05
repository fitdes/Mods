using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Utils.EngineConfigurationUtils.Coolant
{
	public static class EngineConfig_LoadCoolant
	{
		public static void Load(TestEngDb.Coolant coolant)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.coolantType, coolant.CoolantType.CoolantType1);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.coolantRatio, coolant.CoolantType.CoolantRatio);
			httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.coolantId, coolant.CoolantId);
		}
	}
}