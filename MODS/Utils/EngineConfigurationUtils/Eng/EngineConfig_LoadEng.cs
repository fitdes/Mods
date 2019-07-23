using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;

namespace MODS.Utils.EngineConfigurationUtils.Eng
{
	public static class EngineConfig_LoadEng
	{
		public static void Load(TestEngDb.Eng eng)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			//store values in session so they can be displayed on the form
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engProject, eng.Project.ProjectCode + " " + eng.Project.EngineType);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engNumber, eng.EngNumb);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engDescription, eng.EngDesc);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engCylNum, eng.CylNo.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engType, eng.EngType.EngType1);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engLocation, eng.LocationType.LocationType1);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engBore, eng.Bore.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engStroke, eng.Stroke.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engRodLength, eng.RodLength.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engCrankThrow, eng.CrankThrow.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engCR, eng.Cr.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engCrankOffset, eng.CrankOffset.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engPinOffset, eng.PinOffset.ToString());
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.engCapacity, eng.Capacity.ToString());
			//id for comparison
			httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.engId, eng.EngId);
		}
	}
}