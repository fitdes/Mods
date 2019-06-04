using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils
{
	public static class EngineComponentSession
	{
		public static void TurbType (TurbType turbType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostType, turbType.BoostingType.BoostingType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturer, turbType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostCustomerPn, turbType.CustomerPn);
			if (turbType.ManufacturerPn != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturerPn, turbType.ManufacturerPn);
		}
		public static void Turbo (Turbo turbo)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostType, turbo.TurbType.BoostingType.BoostingType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturer, turbo.TurbType.Manufacturer.Manufacturer1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostCustomerPn, turbo.TurbType.CustomerPn);
			if (turbo.TurbType.ManufacturerPn != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostManufacturerPn, turbo.TurbType.ManufacturerPn);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.boostSerialNo, turbo.TurbSn);
		}
		public static void CamType (CamType camType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camType, camType.CamType1);
			if (camType.CamTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.camDescription, camType.CamTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camPartNo, camType.CamPartNo);
			/*http.HttpContext.Session.SetString("newCam_duration", camType.CamDuration.ToString());
			http.HttpContext.Session.SetString("newCam_maxLift", camType.CamMaxLift.ToString());
			http.HttpContext.Session.SetObject("newCam_profile", camType.CamProfile);*/
		}
		public static void Cam (Cam cam)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camType, cam.CamType.CamType1);
			if (cam.CamType.CamTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.camDescription, cam.CamType.CamTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camPartNo, cam.CamType.CamPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.camSerialNo, cam.CamSn);
			/*http.HttpContext.Session.SetString("newCam_duration", cam.CamType.CamDuration.ToString());
			http.HttpContext.Session.SetString("newCam_maxLift", cam.CamType.CamMaxLift.ToString());
			http.HttpContext.Session.SetObject("newCam_profile", cam.CamType.CamProfile);*/
		}
		public static void HeadType (HeadType headType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headManufacturer, headType.Manufacturer.Manufacturer1);
			if (headType.HeadTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.headDescription, headType.HeadTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headPartNo, headType.HeadPartNo);
		}
		public static void Head (Head head)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headManufacturer, head.HeadType.Manufacturer.Manufacturer1);
			if (head.HeadType.HeadTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.headDescription, head.HeadType.HeadTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headPartNo, head.HeadType.HeadPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headSerialNo, head.HeadSn);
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
					http.HttpContext.Session.SetString(EngineComponentsSessionNames.headChamberVol + i, chamberVol.ToString());
					cylNo++;
				}
			}
			return cylNo;
		}
		public static void PistonType (PistonType pistonType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonManufacturer, pistonType.Manufacturer.Manufacturer1);
			if (pistonType.PistonTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonDescription, pistonType.PistonTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonPartNo, pistonType.PistonPartNo);
		}
		public static void Piston (Piston piston)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonManufacturer, piston.PistonType.Manufacturer.Manufacturer1);
			if (piston.PistonType.PistonTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonDescription, piston.PistonType.PistonTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonPartNo, piston.PistonType.PistonPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonSerialNo, piston.PistonSn);
		}
		public static void PistonMeas (PistonMeas pistonMeas)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonCreviceVol, pistonMeas.CreviceVol.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonButtGap, pistonMeas.ButtGap.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonCylVol, pistonMeas.CylVol.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonRingGap, pistonMeas.RingGap.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonCylNum, pistonMeas.CylNum.ToString());
		}
		public static void InjType (InjType injType)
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
		public static void Inj (Inj inj)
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
		public static void OilType (OilType oilType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.oilManufacturer, oilType.OilManufacturer);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.oilRange, oilType.OilRange);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.oilGrade, oilType.OilGrade);
		}
		public static void CoolantType (CoolantType coolantType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.coolantType, coolantType.CoolantType1);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.coolantProductCode, coolantType.ProductCode);
		}
	}
}
