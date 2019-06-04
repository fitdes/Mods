using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class ECFCompare
	{
		//
		// eng
		//
		public static (bool, Eng) CompareEng(int engId, Eng newEng, string newProject, LocationType newLocation, 
			EngType newType, TestEngContext context)
		{
			//get old engine
			var oldEng = engId != 0 ? context.Eng.Where(x => x.EngId == engId).Single() : new Eng();
			//add relevant parts to form (new) eng
			string[] projectCode = newProject.Split(new[] { ' ' }, 2);
			newEng.ProjectId = context.Project
				.Where(x => x.ProjectCode == projectCode[0].Trim() && x.EngineType == projectCode[1].Trim())
				.Select(x => x.ProjectId)
				.Single();
			newEng.LocationTypeId = context.LocationType.Where(x => x.LocationType1 == newLocation.LocationType1).Select(x => x.LocationTypeId).Single();
			newEng.EngTypeId = context.EngType.Where(x => x.EngType1 == newType.EngType1).Select(x => x.EngTypeId).Single();
			HttpContextAccessor http = new HttpContextAccessor();
			string employeeUserName = http.HttpContext.Session.GetString(LoginSessionNames.userName);
			newEng.EmployeeId = context.Employees.Where(x => x.UserName == employeeUserName).Select(x => x.EmployeeId).Single();
			//now compare and return result
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "Employee", "EngUpdated", "Oil",
				"Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			return (TypeComparison.Compare(oldEng, newEng, ignoreList), newEng);
		}
		//
		// oil
		//
		public static (bool, Oil) CompareOil(int oilId, Oil newOil, OilType newOilType, TestEngContext context)
		{
			var oldOil = oilId != 0 ? context.Oil.Where(x => x.OilId == oilId).Include(x => x.OilType).Single() : new Oil();
			newOil.OilTypeId = context.OilType.Where(x => x.OilManufacturer == newOilType.OilManufacturer &&
				x.OilRange == newOilType.OilRange && x.OilGrade == newOilType.OilGrade).Select(x => x.OilTypeId).Single();
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilAdded" };
			return (TypeComparison.Compare(oldOil, newOil, ignoreList), newOil);
		}
		//
		// coolant
		//
		public static (bool, Coolant) CompareCoolant(int coolantId, Coolant newCoolant, CoolantType newCoolantType, TestEngContext context)
		{
			var oldCoolant = coolantId != 0 ? context.Coolant.Where(x => x.CoolantId == coolantId).Include(x => x.CoolantType).Single() : new Coolant();
			newCoolant.CoolantTypeId = context.CoolantType.Where(x => x.CoolantType1 == newCoolantType.CoolantType1 &&
				x.CoolantRatio == newCoolantType.CoolantRatio).Select(x => x.CoolantTypeId).Single();
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantAdded" };
			return (TypeComparison.Compare(oldCoolant, newCoolant, ignoreList), newCoolant);
		}
		//
		// turbo
		//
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
		//
		// cam
		//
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
		//
		// head
		//
		public static (bool, HeadConfig, List<Head>) CompareHead(HeadConfig oldHeadConfig, List<Head> oldHead, List<Head> newHead, 
			List<HeadType> newHeadType, List<Manufacturer> newManufacturer, List<string> newLocation, TestEngContext context)
		{
			bool check = true;
			HeadConfig newHeadConfig = new HeadConfig();
			if (oldHead.Count != newHead.Count)
			{
				check = false;
			}
			for (int i = 0; i < newHead.Count; i++)
			{
				newHead[i].HeadTypeId = context.HeadType.Where(x => x.HeadPartNo == newHeadType[i].HeadPartNo).Select(x => x.HeadTypeId).Single();
				List<string> headIgnoreList = new List<string> { "HeadId", "HeadAdded", "HeadType", "HeadConfigHeadId1Navigation",
					"HeadConfigHeadId2Navigation", "HeadConfigHeadId3Navigation", "HeadConfigHeadId4Navigation", "HeadMeas" };
				check = TypeComparison.Compare(oldHead[i], newHead[i], headIgnoreList);
				newHeadConfig.GetType().GetProperty("HeadId" + (i + 1)).SetValue(newHeadConfig,
					context.Head.Where(x => x.HeadSn == newHead[i].HeadSn && x.HeadTypeId == newHead[i].HeadTypeId).Select(x => x.HeadId).Single());
				newHeadConfig.GetType().GetProperty("HeadLoc" + (i + 1)).SetValue(newHeadConfig, newLocation[i]);
			}
			List<string> headConfigIgnoreList = new List<string> { "HeadConfigId", "HeadConfigUpdated", "EngId", "Eng", "HeadId1Navigation",
				"HeadId2Navigation", "HeadId3Navigation", "HeadId4Navigation" };
			check = TypeComparison.Compare(oldHeadConfig, newHeadConfig, headConfigIgnoreList);
			return (check, newHeadConfig, newHead);
		}
		//
		// inj
		//
		public static (bool, InjConfig, List<Inj>) CompareInj(InjConfig oldInjConfig, List<Inj> oldInj, List<Inj> newInj, List<InjType> newInjType,
			List<Manufacturer> newManufacturer, List<string> newLocation, TestEngContext context)
		{
			bool check = true;
			InjConfig newInjConfig = new InjConfig();
			if (oldInj.Count != newInj.Count)
			{
				check = false;
			}
			for (int i = 0; i < newInj.Count; i++)
			{
				newInj[i].InjTypeId = context.InjType.Where(x => x.InjType1 == newInjType[i].InjType1 &&
					x.InjPartNo == newInjType[i].InjPartNo).Select(x => x.InjTypeId).Single();
				List<string> injIgnoreList = new List<string> { "InjId", "InjAdded", "InjType", "InjConfigInjId1Navigation",
					"InjConfigInjId2Navigation", "InjConfigInjId3Navigation", "InjConfigInjId4Navigation", "InjConfigInjId4Navigation",
					"InjConfigInjId5Navigation", "InjConfigInjId6Navigation", "InjConfigInjId7Navigation", "InjConfigInjId8Navigation",
					"InjConfigInjId9Navigation", "InjConfigInjId10Navigation", "InjConfigInjId11Navigation", "InjConfigInjId12Navigation" };
				check = TypeComparison.Compare(oldInj[i], newInj[i], injIgnoreList);
				newInjConfig.GetType().GetProperty("InjId" + (i + 1)).SetValue(newInjConfig,
					context.Inj.Where(x => x.InjSn == newInj[i].InjSn && x.InjTypeId == newInj[i].InjTypeId).Select(x => x.InjId).Single());
				newInjConfig.GetType().GetProperty("InjLoc" + (i + 1)).SetValue(newInjConfig, newLocation[i]);
			}
			List<string> injConfigIgnoreList = new List<string> { "InjConfigId", "InjConfigUpdated", "EngId", "Eng", "InjId1Navigation",
				"InjId2Navigation", "InjId3Navigation", "InjId4Navigation", "InjId5Navigation", "InjId6Navigation", "InjId7Navigation",
				"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation" };
			check = TypeComparison.Compare(oldInjConfig, newInjConfig, injConfigIgnoreList);
			return (check, newInjConfig, newInj);
		}
		//
		// piston
		//
		public static (bool, PistonConfig, List<Piston>) ComparePiston(PistonConfig oldPistonConfig, List<Piston> oldPiston, List<Piston> newPiston,
			List<PistonType> newPistonType, List<Manufacturer> newManufacturer, List<string> newLocation, TestEngContext context)
		{
			bool check = true;
			PistonConfig newPistonConfig = new PistonConfig();
			if (oldPiston.Count != newPiston.Count)
			{
				check = false;
			}
			for (int i = 0; i < newPiston.Count; i++)
			{
				newPiston[i].PistonTypeId = context.PistonType.Where(x => x.PistonPartNo == newPistonType[i].PistonPartNo)
					.Select(x => x.PistonTypeId).Single();
				List<string> pistonIgnoreList = new List<string> { "PistonId", "PistonAdded", "PistonType", "PistonConfigPistonId1Navigation",
					"PistonConfigPistonId2Navigation", "PistonConfigPistonId3Navigation", "PistonConfigPistonId4Navigation", "PistonConfigPistonId4Navigation",
					"PistonConfigPistonId5Navigation", "PistonConfigPistonId6Navigation", "PistonConfigPistonId7Navigation", "PistonConfigPistonId8Navigation",
					"PistonConfigPistonId9Navigation", "PistonConfigPistonId10Navigation", "PistonConfigPistonId11Navigation", "PistonConfigPistonId12Navigation" };
				check = TypeComparison.Compare(oldPiston[i], newPiston[i], pistonIgnoreList);
				newPistonConfig.GetType().GetProperty("PistonId" + (i + 1)).SetValue(newPistonConfig,
					context.Piston.Where(x => x.PistonSn == newPiston[i].PistonSn && x.PistonTypeId == newPiston[i].PistonTypeId).Select(x => x.PistonId).Single());
				newPistonConfig.GetType().GetProperty("PistonLoc" + (i + 1)).SetValue(newPistonConfig, newLocation[i]);
			}
			List<string> pistonConfigIgnoreList = new List<string> { "PistonConfigId", "PistonConfigUpdated", "EngId", "Eng", "PistonId1Navigation",
				"PistonId2Navigation", "PistonId3Navigation", "PistonId4Navigation", "PistonId5Navigation", "PistonId6Navigation", "PistonId7Navigation",
				"PistonId8Navigation", "PistonId9Navigation", "PistonId10Navigation", "PistonId11Navigation", "PistonId12Navigation" };
			check = TypeComparison.Compare(oldPistonConfig, newPistonConfig, pistonConfigIgnoreList);
			return (check, newPistonConfig, newPiston);
		}
	}
}