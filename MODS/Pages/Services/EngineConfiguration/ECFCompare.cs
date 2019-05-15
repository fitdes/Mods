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
		public static (bool, TurbConfig, List<Turbo>) CompareTurbo(TurbConfig oldTurbConfig, TurbConfig newTurbConfig, List<Turbo> oldTurboList, 
			List<Turbo> newTurboList, List<TurbType> newTurbTypeList, List<BoostingType> newBoostingTypeList, List<Manufacturer> newManufacturerList, 
			TestEngContext context)
		{
			bool check = true;
			//check individual turbo
			for (int i = 0; i < 4; i++)
			{
				newTurboList[i].TurbTypeId = context.TurbType.Where(x => x.BoostingType.BoostingType1 == newBoostingTypeList[i].BoostingType1 &&
					x.Manufacturer.Manufacturer1 == newManufacturerList[i].Manufacturer1 && x.CustomerPn == newTurbTypeList[i].CustomerPn)
					.Select(x => x.TurbTypeId).Single();
				newTurbConfig.GetType().GetProperty("TurbId" + (i + 1)).SetValue(newTurbConfig,
					context.Turbo.Where(x => x.TurbSn == newTurboList[i].TurbSn && x.TurbTypeId == newTurboList[i].TurbTypeId)
					.Select(x => x.TurbId).Single());
				List<string> turbIgnoreList = new List<string> {  };
				check = TypeComparison.Compare(oldTurboList[i], newTurboList[i], turbIgnoreList);
			}
			List<string> configIgnoreList = new List<string> { };
			check = TypeComparison.Compare(oldTurbConfig, newTurbConfig, configIgnoreList);
			//return
			return (check, newTurbConfig, newTurboList);
		}
	}
}