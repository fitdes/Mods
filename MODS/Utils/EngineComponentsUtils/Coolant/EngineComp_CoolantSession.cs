using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Coolant
{
	public class EngineComp_CoolantSession
	{
		public static void CoolantType(CoolantType coolantType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.coolantType, coolantType.CoolantType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.coolantProductCode, coolantType.ProductCode);
		}
	}
}