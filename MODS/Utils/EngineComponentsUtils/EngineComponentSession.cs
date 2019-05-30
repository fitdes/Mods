using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Extensions;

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
		public static void CamType (CamType camType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newCam_camType", camType.CamType1);
			if (camType.CamTypeDesc != null)
				http.HttpContext.Session.SetString("newCam_description", camType.CamTypeDesc);
			http.HttpContext.Session.SetString("newCam_partNo", camType.CamPartNo);
			http.HttpContext.Session.SetString("newCam_duration", camType.CamDuration.ToString());
			http.HttpContext.Session.SetString("newCam_maxLift", camType.CamMaxLift.ToString());
			http.HttpContext.Session.SetObject("newCam_profile", camType.CamProfile);
		}
		public static void Cam (Cam cam)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newCam_camType", cam.CamType.CamType1);
			if (cam.CamType.CamTypeDesc != null)
				http.HttpContext.Session.SetString("newCam_description", cam.CamType.CamTypeDesc);
			http.HttpContext.Session.SetString("newCam_partNo", cam.CamType.CamPartNo);
			http.HttpContext.Session.SetString("newCam_serialNo", cam.CamSn);
			http.HttpContext.Session.SetString("newCam_duration", cam.CamType.CamDuration.ToString());
			http.HttpContext.Session.SetString("newCam_maxLift", cam.CamType.CamMaxLift.ToString());
			http.HttpContext.Session.SetObject("newCam_profile", cam.CamType.CamProfile);
		}
	}
}
