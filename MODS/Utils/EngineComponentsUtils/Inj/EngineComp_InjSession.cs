using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Inj
{
	public class EngineComp_InjSession
	{
		public static void InjType(InjType injType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injType, injType.InjType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injManufacturer, injType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injPartNo, injType.InjPartNo);
			if (injType.NozzelCnt != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.injNozzelCnt, injType.NozzelCnt.ToString());
			if (injType.QStatRefPress != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.injQStatRefPress, injType.QStatRefPress.ToString());
			if (injType.MaxPress != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.injMaxPress, injType.MaxPress.ToString());
		}
		public static void Inj(TestEngDb.Inj inj)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injType, inj.InjType.InjType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injManufacturer, inj.InjType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injPartNo, inj.InjType.InjPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.injSerialNo, inj.InjSn);
			if (inj.InjType.NozzelCnt != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.injNozzelCnt, inj.InjType.NozzelCnt.ToString());
			if (inj.InjType.QStatRefPress != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.injQStatRefPress, inj.InjType.QStatRefPress.ToString());
			if (inj.InjType.MaxPress != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.injMaxPress, inj.InjType.MaxPress.ToString());
		}
	}
}