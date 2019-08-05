using Microsoft.AspNetCore.Http;
using MODS.Utils.FuelDataUtils;

namespace MODS.Utils.SessionUtils
{
    public static class ClearSession
    {
		public static void Form(string formtype)  //clear variables --> no data loads into forms
        {
            HttpContextAccessor http = new HttpContextAccessor();
            switch (formtype)
            {
                case "engineConfig":
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engNumber);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engDescription);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engProject);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engLocation);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engType);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engCylNum);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engCapacity);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engBore);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engStroke);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engCrankOffset);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engRodLength);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engCR);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engCrankThrow);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.engPinOffset);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.oilManufacturer);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.oilRange);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.oilGrade);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.coolantType);
                    http.HttpContext.Session.Remove(EngineConfigSessionNames.coolantRatio);
                    for (int i = 1; i <= 4; i++)
                    {
                        http.HttpContext.Session.Remove(EngineConfigSessionNames.boostType + i);
                        http.HttpContext.Session.Remove(EngineConfigSessionNames.boostManufacturer + i);
                        http.HttpContext.Session.Remove(EngineConfigSessionNames.boostCustomerPn + i);
                        http.HttpContext.Session.Remove(EngineConfigSessionNames.boostSerialNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.boostLoc + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.headManufacturer + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.headPartNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.headSerialNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.headLoc + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.camType + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.camPartNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.camSerialNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.camMop + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.camLoc + i);
					}
					for (int i = 1; i <= 12; i++)
					{
						http.HttpContext.Session.Remove(EngineConfigSessionNames.pistonManufacturer + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.pistonPartNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.pistonSerialNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.pistonLoc + i);
					}
					http.HttpContext.Session.Remove(EngineConfigSessionNames.injType);
					for (int i = 1; i <= 24; i++)
					{
						http.HttpContext.Session.Remove(EngineConfigSessionNames.injManufacturer + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.injPartNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.injSerialNo + i);
						http.HttpContext.Session.Remove(EngineConfigSessionNames.injLoc + i);
					}
					http.HttpContext.Session.Remove(EngineConfigSessionNames.engId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.oilId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.coolantId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.turbConfigId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.camConfigId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.headConfigId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.injConfigId);
					http.HttpContext.Session.Remove(EngineConfigSessionNames.pistonConfigId);
					break;
				case "newBoost":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.boostType);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.boostManufacturer);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.boostCustomerPn);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.boostManufacturerPn);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.boostSerialNo);
					break;
				case "newCam":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camType);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camDescription);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camPartNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camSerialNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camDuration);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camMaxLift);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.camProfileName);
					break;
				case "newHead":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.headManufacturer);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.headDescription);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.headPartNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.headSerialNo);
					for (int i = 1; i <= 12; i++)
					{
						http.HttpContext.Session.Remove(EngineComponentsSessionNames.headChamberVol + i);
					}
					break;
				case "newPiston":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonManufacturer);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonDescription);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonPartNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonSerialNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonCreviceVol);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonButtGap);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonCylVol);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonRingGap);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.pistonCylNum);
					break;
				case "newInj":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injType);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injManufacturer);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injPartNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injSerialNo);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injNozzelCnt);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injQStatRefPress);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.injMaxPress);
					break;
				case "newOil":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.oilManufacturer);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.oilRange);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.oilGrade);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.oilDataSheetName);
					break;
				case "newCoolant":
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.coolantType);
					http.HttpContext.Session.Remove(EngineComponentsSessionNames.coolantProductCode);
					break;
				case "fuelData":
					http.HttpContext.Session.Remove(FuelGlobalNames.httpSessObj_FuelCert);
					break;
				default:
                    break;
            }
        }
    }
}