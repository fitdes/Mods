using MODS.TestEngDbModels;
using MODS.Tools;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFCompare
	{
		public static (bool, Eng) CompareEng(Eng oldEng, Eng newEng, string newProject, LocationType newLocation, 
			EngType newType, TestEngContext context)
		{
			//add relevant parts to form (new) eng
			string[] projectCode = newProject.Split(" ");
			newEng.ProjectId = context.Project
				.Where(x => x.ProjectCode == projectCode[0].Trim() && x.EngineType == projectCode[1].Trim())
				.Select(x => x.ProjectId)
				.Single();
			newEng.LocationTypeId = context.LocationType.Where(x => x.LocationType1 == newLocation.LocationType1).Select(x => x.LocationTypeId).Single();
			newEng.EngTypeId = context.EngType.Where(x => x.EngType1 == newType.EngType1).Select(x => x.EngTypeId).Single();
			//now compare and return result
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "EngUpdated", "Oil",
				"Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			return (TypeComparison.Compare(oldEng, newEng, ignoreList), newEng);
		}
		public static (bool, Oil) CompareOil(Oil oldOil, Oil newOil, OilType newOilType, TestEngContext context)
		{
			newOil.OilTypeId = context.OilType.Where(x => x.OilManufacturer == newOilType.OilManufacturer &&
				x.OilRange == newOilType.OilRange && x.OilGrade == newOilType.OilGrade).Select(x => x.OilTypeId).Single();
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilAdded" };
			return (TypeComparison.Compare(oldOil, newOil, ignoreList), newOil);
		}
		public static (bool, Coolant) CompareCoolant(Coolant oldCoolant, Coolant newCoolant, CoolantType newCoolantType, TestEngContext context)
		{
			newCoolant.CoolantTypeId = context.CoolantType.Where(x => x.CoolantType1 == newCoolantType.CoolantType1 &&
				x.CoolantRatio == newCoolantType.CoolantRatio).Select(x => x.CoolantTypeId).Single();
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantAdded" };
			return (TypeComparison.Compare(oldCoolant, newCoolant, ignoreList), newCoolant);
		}
		public static (bool, TurbConfig, List<Turbo>) CompareTurbo(TurbConfig oldTurbConfig, List<Turbo> oldTurbo, List<Turbo> newTurbo, 
			List<TurbType> newTurbType, List<BoostingType> newBoostingType, List<Manufacturer> newManufacturer, List<string> newLocation,
			TestEngContext context)
		{
			//initialise variables
			bool check = true;
			TurbConfig newTurbConfig = new TurbConfig();
			if (oldTurbo.Count != newTurbo.Count)
			{
				check = false;
			}
			for (int i = 0; i < newTurbo.Count; i++)
			{
				//assign values to each turbo for comparison
				newTurbo[i].TurbTypeId = context.TurbType.Where(x => x.BoostingType.BoostingType1 == newBoostingType[i].BoostingType1 &&
					x.Manufacturer.Manufacturer1 == newManufacturer[i].Manufacturer1 && x.CustomerPn == newTurbType[i].CustomerPn)
					.Select(x => x.TurbTypeId).Single();
				//compare turbo
				List<string> turbIgnoreList = new List<string> { "TurbId", "TurbAdded", "TurbType", "TurbConfigTurbId1Navigation",
					"TurbConfigTurbId2Navigation", "TurbConfigTurbId3Navigation", "TurbConfigTurbId4Navigation" };
				check = TypeComparison.Compare(oldTurbo[i], newTurbo[i], turbIgnoreList);
				//assign values to turbConfig for comparison (turbId and location)
				newTurbConfig.GetType().GetProperty("TurbId" + (i + 1)).SetValue(newTurbConfig,
					context.Turbo.Where(x => x.TurbSn == newTurbo[i].TurbSn && x.TurbTypeId == newTurbo[i].TurbTypeId)
					.Select(x => x.TurbId).Single());
				newTurbConfig.GetType().GetProperty("TurbLoc" + (i + 1)).SetValue(newTurbConfig, newLocation[i]);
			}
			//compare turbConfig
			List<string> turbConfigIgnoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
				"TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
			check = TypeComparison.Compare(oldTurbConfig, newTurbConfig, turbConfigIgnoreList);
			//return
			return (check, newTurbConfig, newTurbo);
		}
		public static (bool, CamConfig, List<Cam>) CompareCam(CamConfig oldCamConfig, List<Cam> oldCam, List<Cam> newCam, List<CamType> newCamType, 
			List<string> newLocation, List<MOP> newMop, TestEngContext context)
		{
			bool check = true;
			CamConfig newCamConfig = new CamConfig();
			if (oldCam.Count != newCam.Count)
			{
				check = false;
			}
			for (int i = 0; i < newCam.Count; i++)
			{
				newCam[i].CamTypeId = context.CamType.Where(x => x.CamType1 == newCamType[i].CamType1 && x.CamPartNo == newCamType[i].CamPartNo)
					.Select(x => x.CamTypeId).Single();
				List<string> camIgnoreList = new List<string> { "CamId", "CamAdded", "CamType", "CamConfigCamId1Navigation", "CamConfigCamId2Navigation",
					"CamConfigCamId3Navigation", "CamConfigCamId4Navigation" };
				check = TypeComparison.Compare(oldCam[i], newCam[i], camIgnoreList);
				newCamConfig.GetType().GetProperty("CamId" + (i + 1)).SetValue(newCamConfig,
					context.Cam.Where(x => x.CamSn == newCam[i].CamSn && x.CamTypeId == newCam[i].CamTypeId).Select(x => x.CamId).Single());
				newCamConfig.GetType().GetProperty("CamLoc" + (i + 1)).SetValue(newCamConfig, newLocation[i]);
				newCamConfig.GetType().GetProperty("Mop" + (i + 1)).SetValue(newCamConfig, newMop[i].Value);
			}
			List<string> camConfigIgnoreList = new List<string> { "CamConfigId", "CamConfigUpdated", "EngId", "Eng", "CamId1Navigation",
				"CamId2Navigation", "CamId3Navigation", "CamId4Navigation" };
			check = TypeComparison.Compare(oldCamConfig, newCamConfig, camConfigIgnoreList);
			return (check, newCamConfig, newCam);
		}
	}
}