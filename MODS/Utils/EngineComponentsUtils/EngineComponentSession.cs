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
			/*http.HttpContext.Session.SetString("newCam_duration", cam.CamType.CamDuration.ToString());
			http.HttpContext.Session.SetString("newCam_maxLift", cam.CamType.CamMaxLift.ToString());
			http.HttpContext.Session.SetObject("newCam_profile", cam.CamType.CamProfile);*/
		}
		public static void HeadType (HeadType headType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newHead_manufacturer", headType.Manufacturer.Manufacturer1);
			if (headType.HeadTypeDesc != null)
				http.HttpContext.Session.SetString("newHead_description", headType.HeadTypeDesc);
			http.HttpContext.Session.SetString("newHead_partNo", headType.HeadPartNo);
		}
		public static void Head (Head head)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newHead_manufacturer", head.HeadType.Manufacturer.Manufacturer1);
			if (head.HeadType.HeadTypeDesc != null)
				http.HttpContext.Session.SetString("newHead_description", head.HeadType.HeadTypeDesc);
			http.HttpContext.Session.SetString("newHead_partNo", head.HeadType.HeadPartNo);
			http.HttpContext.Session.SetString("newHead_serialNo", head.HeadSn);
		}
		public static int HeadMeas (HeadMeas headMeas)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			int cylNo = 0;
			for (int i = 1; i <= 12; i++)
			{
				var chamberVol = headMeas.GetType().GetProperty("ChamberVol" + i).GetValue(headMeas, null);
				if (chamberVol != null)
				{
					http.HttpContext.Session.SetString("newHead_chamberVol" + i, chamberVol.ToString());
					cylNo++;
				}
			}
			return cylNo;
		}
		public static void PistonType (PistonType pistonType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newPiston_manufacturer", pistonType.Manufacturer.Manufacturer1);
			if (pistonType.PistonTypeDesc != null)
				http.HttpContext.Session.SetString("newPiston_description", pistonType.PistonTypeDesc);
			http.HttpContext.Session.SetString("newPiston_partNo", pistonType.PistonPartNo);
		}
		public static void Piston (Piston piston)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newPiston_manufacturer", piston.PistonType.Manufacturer.Manufacturer1);
			if (piston.PistonType.PistonTypeDesc != null)
				http.HttpContext.Session.SetString("newPiston_description", piston.PistonType.PistonTypeDesc);
			http.HttpContext.Session.SetString("newPiston_partNo", piston.PistonType.PistonPartNo);
			http.HttpContext.Session.SetString("newPiston_serialNo", piston.PistonSn);
		}
		public static void PistonMeas (PistonMeas pistonMeas)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newPiston_creviceVol", pistonMeas.CreviceVol.ToString());
			http.HttpContext.Session.SetString("newPiston_buttGap", pistonMeas.ButtGap.ToString());
			http.HttpContext.Session.SetString("newPiston_cylVol", pistonMeas.CylVol.ToString());
			http.HttpContext.Session.SetString("newPiston_ringGap", pistonMeas.RingGap.ToString());
			http.HttpContext.Session.SetString("newPiston_cylNum", pistonMeas.CylNum.ToString());
		}
		public static void InjType (InjType injType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newInj_injType", injType.InjType1);
			http.HttpContext.Session.SetString("newInj_manufacturer", injType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString("newInj_partNo", injType.InjPartNo);
			if (injType.NozzelCnt != null)
				http.HttpContext.Session.SetString("newInj_nozzelCnt", injType.NozzelCnt.ToString());
			if (injType.QStatRefPress != null)
				http.HttpContext.Session.SetString("newInj_qStatRefPress", injType.QStatRefPress.ToString());
			if (injType.MaxPress != null)
				http.HttpContext.Session.SetString("newInj_maxPress", injType.MaxPress.ToString());
		}
		public static void Inj (Inj inj)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newInj_injType", inj.InjType.InjType1);
			http.HttpContext.Session.SetString("newInj_manufacturer", inj.InjType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString("newInj_partNo", inj.InjType.InjPartNo);
			http.HttpContext.Session.SetString("newInj_serialNo", inj.InjSn);
			if (inj.InjType.NozzelCnt != null)
				http.HttpContext.Session.SetString("newInj_nozzelCnt", inj.InjType.NozzelCnt.ToString());
			if (inj.InjType.QStatRefPress != null)
				http.HttpContext.Session.SetString("newInj_qStatRefPress", inj.InjType.QStatRefPress.ToString());
			if (inj.InjType.MaxPress != null)
				http.HttpContext.Session.SetString("newInj_maxPress", inj.InjType.MaxPress.ToString());
		}
		public static void OilType (OilType oilType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newOil_manufacturer", oilType.OilManufacturer);
			http.HttpContext.Session.SetString("newOil_range", oilType.OilRange);
			http.HttpContext.Session.SetString("newOil_grade", oilType.OilGrade);
		}
		public static void CoolantType (CoolantType coolantType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString("newCoolant_type", coolantType.CoolantType1);
			http.HttpContext.Session.SetString("newCoolant_productCode", coolantType.ProductCode);
		}
	}
}
