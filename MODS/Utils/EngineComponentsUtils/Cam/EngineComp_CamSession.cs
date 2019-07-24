using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Cam
{
	public static class EngineComp_CamSession
	{
		public static void CamType(CamType camType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camType, camType.CamType1);
			if (camType.CamTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.camDescription, camType.CamTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camPartNo, camType.CamPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camDuration, camType.CamDuration.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camMaxLift, camType.CamMaxLift.ToString());
		}
		public static void Cam(TestEngDb.Cam cam)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camType, cam.CamType.CamType1);
			if (cam.CamType.CamTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.camDescription, cam.CamType.CamTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camPartNo, cam.CamType.CamPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camSerialNo, cam.CamSn);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camDuration, cam.CamType.CamDuration.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camMaxLift, cam.CamType.CamMaxLift.ToString());
		}
	}
}