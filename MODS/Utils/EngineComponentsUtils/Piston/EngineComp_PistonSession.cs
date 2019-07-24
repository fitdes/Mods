using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Piston
{
	public static class EngineComp_PistonSession
	{
		public static void PistonType(PistonType pistonType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonManufacturer, pistonType.Manufacturer.Manufacturer1);
			if (pistonType.PistonTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonDescription, pistonType.PistonTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonPartNo, pistonType.PistonPartNo);
		}
		public static void Piston(TestEngDb.Piston piston)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonManufacturer, piston.PistonType.Manufacturer.Manufacturer1);
			if (piston.PistonType.PistonTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonDescription, piston.PistonType.PistonTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonPartNo, piston.PistonType.PistonPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonSerialNo, piston.PistonSn);
		}
		public static void PistonMeas(PistonMeas pistonMeas)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonCreviceVol, pistonMeas.CreviceVol.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonButtGap, pistonMeas.ButtGap.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonCylVol, pistonMeas.CylVol.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonRingGap, pistonMeas.RingGap.ToString());
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.pistonCylNum, pistonMeas.CylNum.ToString());
		}
	}
}