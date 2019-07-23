using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;
using MODS.Utils.EngineConfigurationUtils.DataTypes;
using System;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class EngineConfig_Compare
	{
		//
		// eng
		//
		public static (bool, Eng) CompareEng(int engLoadId, EngineConfig_Eng data, TestEngContext context)
		{
			//http context accessor to allow access to session values
			HttpContextAccessor http = new HttpContextAccessor();

			//init new engine and assign values --> id values use linq queries
			var eng = new Eng
			{
				ProjectId = context.Project
					.Where(x => x.ProjectCode == data.ProjectCode.Split(new[] { ' ' }, 2)[0].Trim()
						&& x.EngineType == data.ProjectCode.Split(new[] { ' ' }, 2)[1].Trim())
					.Select(x => x.ProjectId)
					.Single(),
				EngNumb = data.EngNumb,
				EngDesc = data.EngDesc,
				CylNo = data.CylNo,
				EngTypeId = context.EngType
					.Where(x => x.EngType1 == data.Type)
					.Select(x => x.EngTypeId)
					.Single(),
				LocationTypeId = context.LocationType
					.Where(x => x.LocationType1 == data.Location)
					.Select(x => x.LocationTypeId)
					.Single(),
				EmployeeId = context.Employees.Where(x => x.UserName 
						== http.HttpContext.Session.GetString(LoginSessionNames.userName))
					.Select(x => x.EmployeeId)
					.Single(),
				Bore = data.Bore,
				Stroke = data.Stroke,
				RodLength = data.RodLength,
				CrankOffset = data.CrankOffset,
				Cr = data.CompressionRatio,
				Capacity = data.Capacity,
				CrankThrow = data.CrankThrow,
				PinOffset = data.PinOffset
			};
			//get old engine
			var engLoad = engLoadId != 0 ? context.Eng
				.Where(x => x.EngId == engLoadId)
				.Single() 
				: new Eng();
			//compare old and new 
			//	--> properties in ignoreList are not compared, as they are not relevant to this form (mostly linked entity id's --> not important)
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "Employee",
				"EngUpdated", "Oil", "Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			//note that type comparison method returns TRUE if objects are DIFFERENT (i.e. TRUE if eng has changed)
			return (TypeComparison.Compare(engLoad, eng, ignoreList), eng);
		}
		//
		// oil
		//
		public static (bool, Oil) CompareOil(int oilLoadId, EngineConfig_Oil data, TestEngContext context)
		{
			Oil oil = new Oil
			{
				OilTypeId = context.OilType
					.Where(x => x.OilManufacturer == data.Manufacturer 
						&& x.OilRange == data.Range 
						&& x.OilGrade == data.Grade)
					.Select(x => x.OilTypeId)
					.Single()
			};
			var oilLoad = oilLoadId != 0 ? context.Oil
				.Where(x => x.OilId == oilLoadId)
				.Include(x => x.OilType)
				.Single() 
				: new Oil();
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilUpdated", "EmployeeId", "Employee",
				"OilAdded", "OilRemoved", "OilTestNo", "OilCellHours", "TestRecordId", "TestRecord" };
			return (TypeComparison.Compare(oilLoad, oil, ignoreList), oil);
		}
		//
		// coolant
		//
		public static (bool, Coolant) CompareCoolant(int coolantId, EngineConfig_Coolant data, TestEngContext context)
		{
			Coolant coolant = new Coolant
			{
				CoolantTypeId = context.CoolantType
				.Where(x => x.CoolantType1 == data.Type
					&& x.CoolantRatio == data.Ratio)
					.Select(x => x.CoolantTypeId)
					.Single()
			};
			var oldCoolant = coolantId != 0 ? context.Coolant
				.Where(x => x.CoolantId == coolantId)
				.Include(x => x.CoolantType)
				.Single() 
				: new Coolant();
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantUpdated" };
			return (TypeComparison.Compare(oldCoolant, coolant, ignoreList), coolant);
		}
		//
		// turbo
		//
		public static (bool, TurbConfig) CompareTurbo(int turbConfigIdLoad, List<EngineConfig_Turbo> data, TestEngContext context)
		{
			//initialise variables
			bool changed = false;

			//new config and components
			//init
			TurbConfig turbConfig = new TurbConfig();
			List<Turbo> turbList = new List<Turbo>();
			for (int i = 1; i <= data.Count; i++)
			{
				//load turbos based on form data and assign to new turbConfig entity
				if (data[i - 1] != null)
				{
					//get turbo --> make sure to include all (relevant) child components
					var turb = context.Turbo
						.Where(x => x.TurbType.BoostingType.BoostingType1 == data[i - 1].BoostingType
							&& x.TurbType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.TurbType.CustomerPn == data[i - 1].CustomerPartNo
							&& x.TurbSn == data[i - 1].SerialNo)
						.Include(x => x.TurbType)
						.Include(x => x.TurbType.BoostingType)
						.Include(x => x.TurbType.Manufacturer)
						.SingleOrDefault();
					if (turb != null)
					{
						//add to list for comparison 
						turbList.Add(turb);
						//assign turbo id and location to config (reflection)
						turbConfig.GetType().GetProperty("TurbId" + i).SetValue(turbConfig, turb.TurbId);
						turbConfig.GetType().GetProperty("TurbLoc" + i).SetValue(turbConfig, data[i - 1].Location);
					}
				}
			}

			//old config and components
			//init --> get turbconfig from id parameter
			var turbConfigLoad = turbConfigIdLoad != 0 ? context.TurbConfig.Where(x => x.TurbConfigId == turbConfigIdLoad).Single() : new TurbConfig();
			List<Turbo> turbListLoad = new List<Turbo>();
			for (int i = 1; i <= 4; i++)
			{
				//get turbos and assign to list
				int turbId = Convert.ToInt32(turbConfigLoad.GetType().GetProperty("TurbId" + i).GetValue(turbConfigLoad, null));
				if (turbId != 0)
				{
					var turb = context.Turbo
					.Where(x => x.TurbId == turbId)
					.Include(x => x.TurbType)
					.Include(x => x.TurbType.BoostingType)
					.Include(x => x.TurbType.Manufacturer)
					.Single();
					//add to list for comparison
					if (turb != null)
					{
						turbListLoad.Add(turb);
					}
				}
			}

			//compare turbo count
			if (turbList.Count != turbListLoad.Count)
			{
				changed = true;
			}
			else
			{
				//compare turbos individually
				for (int i = 0; i < turbList.Count; i++)
				{
					//compare turbo
					List<string> turbIgnoreList = new List<string> { "TurbId", "TurbAdded", "TurbType", "TurbConfigTurbId1Navigation",
					"TurbConfigTurbId2Navigation", "TurbConfigTurbId3Navigation", "TurbConfigTurbId4Navigation" };
					changed = TypeComparison.Compare(turbList[i], turbListLoad[i], turbIgnoreList);
				}
				//compare config
				List<string> turbConfigIgnoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
				"TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
				changed = TypeComparison.Compare(turbConfig, turbConfigLoad, turbConfigIgnoreList);
			}
			//return
			return (changed, turbConfig);
		}
		//
		// cam
		//
		public static (bool, CamConfig) CompareCam(int camConfigIdLoad, List<EngineConfig_Cam> data, TestEngContext context)
		{
			bool changed = false;

			CamConfig camConfig = new CamConfig();
			List<Cam> camList = new List<Cam>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var cam = context.Cam
						.Where(x => x.CamType.CamType1 == data[i - 1].Type
							&& x.CamType.CamPartNo == data[i - 1].PartNo
							&& x.CamSn == data[i - 1].SerialNo)
						.Include(x => x.CamType)
						.SingleOrDefault();
					if (cam != null)
					{
						camList.Add(cam);
						camConfig.GetType().GetProperty("CamId" + i).SetValue(camConfig, cam.CamId);
						camConfig.GetType().GetProperty("CamLoc" + i).SetValue(camConfig, data[i - 1].Location);
						camConfig.GetType().GetProperty("Mop" + i).SetValue(camConfig, data[i - 1].MOP);
					}
				}
			}

			var camConfigLoad = camConfigIdLoad != 0 ? context.CamConfig.Where(x => x.CamConfigId == camConfigIdLoad).Single() : new CamConfig();
			List<Cam> camListLoad = new List<Cam>();
			for (int i = 1; i <= 4; i++)
			{
				int camId = Convert.ToInt32(camConfigLoad.GetType().GetProperty("CamId" + i).GetValue(camConfigLoad, null));
				if (camId != 0)
				{
					var cam = context.Cam
					.Where(x => x.CamId == camId)
					.Include(x => x.CamType)
					.Single();
					if (cam != null)
					{
						camListLoad.Add(cam);
					}
				}
			}

			if (camList.Count != camListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < camList.Count; i++)
				{
					List<string> camIgnoreList = new List<string> { "CamId", "CamAdded", "CamType", "CamConfigCamId1Navigation", "CamConfigCamId2Navigation",
					"CamConfigCamId3Navigation", "CamConfigCamId4Navigation" };
					changed = TypeComparison.Compare(camList[i], camListLoad[i], camIgnoreList);
				}
				List<string> camConfigIgnoreList = new List<string> { "CamConfigId", "CamConfigUpdated", "EngId", "Eng", "CamId1Navigation",
				"CamId2Navigation", "CamId3Navigation", "CamId4Navigation" };
				changed = TypeComparison.Compare(camConfig, camConfigLoad, camConfigIgnoreList);
			}
			return (changed, camConfig);
		}
		//
		// head
		//
		public static (bool, HeadConfig) CompareHead(int headConfigIdLoad, List<EngineConfig_Head> data, TestEngContext context)
		{
			bool changed = false;

			HeadConfig headConfig = new HeadConfig();
			List<Head> headList = new List<Head>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var head = context.Head
						.Where(x => x.HeadType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.HeadType.HeadPartNo == data[i - 1].PartNo
							&& x.HeadSn == data[i - 1].SerialNo)
						.Include(x => x.HeadType)
						.Include(x => x.HeadType.Manufacturer)
						.SingleOrDefault();
					if (head != null)
					{
						headList.Add(head);
						headConfig.GetType().GetProperty("HeadId" + i).SetValue(headConfig, head.HeadId);
						headConfig.GetType().GetProperty("HeadLoc" + i).SetValue(headConfig, data[i - 1].Location);
					}
				}
			}

			var headConfigLoad = headConfigIdLoad != 0 ? context.HeadConfig.Where(x => x.HeadConfigId == headConfigIdLoad).Single() : new HeadConfig();
			List<Head> headListLoad = new List<Head>();
			for (int i = 1; i <= 4; i++)
			{
				int headId = Convert.ToInt32(headConfigLoad.GetType().GetProperty("HeadId" + i).GetValue(headConfigLoad, null));
				if (headId != 0)
				{
					var head = context.Head
					.Where(x => x.HeadId == headId)
					.Include(x => x.HeadType)
					.Include(x => x.HeadType.Manufacturer)
					.SingleOrDefault();
					if (head != null)
					{
						headListLoad.Add(head);
					}
				}
			}

			if (headList.Count != headListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < headList.Count; i++)
				{
					List<string> headIgnoreList = new List<string> { "HeadId", "HeadAdded", "HeadType", "HeadConfigHeadId1Navigation",
					"HeadConfigHeadId2Navigation", "HeadConfigHeadId3Navigation", "HeadConfigHeadId4Navigation", "HeadMeas" };
					changed = TypeComparison.Compare(headList[i], headListLoad[i], headIgnoreList);
				}
				List<string> headConfigIgnoreList = new List<string> { "HeadConfigId", "HeadConfigUpdated", "EngId", "Eng", "HeadId1Navigation",
				"HeadId2Navigation", "HeadId3Navigation", "HeadId4Navigation" };
				changed = TypeComparison.Compare(headConfig, headConfigLoad, headConfigIgnoreList);
			}
			return (changed, headConfig);
		}
		//
		// inj
		//
		public static (bool, InjConfig) CompareInj(int injConfigIdLoad, List<EngineConfig_Inj> data, string injType, TestEngContext context)
		{
			bool changed = false;

			InjConfig injConfig = new InjConfig();
			List<Inj> injList = new List<Inj>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var inj = context.Inj
						.Where(x => x.InjType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.InjType.InjType1 == injType
							&& x.InjType.InjPartNo == data[i - 1].PartNo
							&& x.InjSn == data[i - 1].SerialNo)
						.Include(x => x.InjType)
						.Include(x => x.InjType.Manufacturer)
						.SingleOrDefault();
					if (inj != null)
					{
						injList.Add(inj);
						injConfig.GetType().GetProperty("InjId" + i).SetValue(injConfig, inj.InjId);
						injConfig.GetType().GetProperty("InjLoc" + i).SetValue(injConfig, data[i - 1].Location);
					}
				}
			}

			var injConfigLoad = injConfigIdLoad != 0 ? context.InjConfig.Where(x => x.InjConfigId == injConfigIdLoad).Single() : new InjConfig();
			List<Inj> injListLoad = new List<Inj>();
			for (int i = 1; i <= 24; i++)
			{
				int injId = Convert.ToInt32(injConfigLoad.GetType().GetProperty("InjId" + i).GetValue(injConfigLoad, null));
				if (injId != 0)
				{
					var inj = context.Inj
					.Where(x => x.InjId == injId)
					.Include(x => x.InjType)
					.Include(x => x.InjType.Manufacturer)
					.SingleOrDefault();
					if (inj != null)
					{
						injListLoad.Add(inj);
					}
				}
			}

			if (injList.Count != injListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < injList.Count; i++)
				{
					List<string> injIgnoreList = new List<string> { "InjId", "InjAdded", "InjType", "InjConfigInjId1Navigation",
						"InjConfigInjId2Navigation", "InjConfigInjId3Navigation", "InjConfigInjId4Navigation", "InjConfigInjId5Navigation",
						"InjConfigInjId6Navigation", "InjConfigInjId7Navigation", "InjConfigInjId8Navigation", "InjConfigInjId9Navigation",
						"InjConfigInjId10Navigation", "InjConfigInjId11Navigation", "InjConfigInjId12Navigation", "InjConfigInjId13Navigation",
						"InjConfigInjId14Navigation", "InjConfigInjId15Navigation", "InjConfigInjId16Navigation", "InjConfigInjId17Navigation",
						"InjConfigInjId18Navigation", "InjConfigInjId19Navigation", "InjConfigInjId20Navigation", "InjConfigInjId21Navigation",
						"InjConfigInjId22Navigation", "InjConfigInjId23Navigation", "InjConfigInjId24Navigation" };
					changed = TypeComparison.Compare(injList[i], injListLoad[i], injIgnoreList);
				}
				List<string> injConfigIgnoreList = new List<string> { "InjConfigId", "InjConfigUpdated", "EngId", "Eng", "InjId1Navigation",
					"InjId2Navigation", "InjId3Navigation", "InjId4Navigation", "InjId5Navigation",	"InjId6Navigation", "InjId7Navigation",
					"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation", "InjId13Navigation",
					"InjId14Navigation", "InjId15Navigation", "InjId16Navigation", "InjId17Navigation",	"InjId18Navigation", "InjId19Navigation",
					"InjId20Navigation", "InjId21Navigation", "InjId22Navigation", "InjId23Navigation", "InjId24Navigation" };
				changed = TypeComparison.Compare(injConfig, injConfigLoad, injConfigIgnoreList);
			}
			return (changed, injConfig);
		}
		//
		// piston
		//
		public static (bool, PistonConfig) ComparePiston(int pistonConfigIdLoad, List<EngineConfig_Piston> data, TestEngContext context)
		{
			bool changed = false;

			PistonConfig pistonConfig = new PistonConfig();
			List<Piston> pistonList = new List<Piston>();
			for (int i = 1; i <= data.Count; i++)
			{
				if (data[i - 1] != null)
				{
					var piston = context.Piston
						.Where(x => x.PistonType.Manufacturer.Manufacturer1 == data[i - 1].Manufacturer
							&& x.PistonType.PistonPartNo == data[i - 1].PartNo
							&& x.PistonSn == data[i - 1].SerialNo)
						.Include(x => x.PistonType)
						.Include(x => x.PistonType.Manufacturer)
						.SingleOrDefault();
					if (piston != null)
					{
						pistonList.Add(piston);
						pistonConfig.GetType().GetProperty("PistonId" + i).SetValue(pistonConfig, piston.PistonId);
						pistonConfig.GetType().GetProperty("PistonLoc" + i).SetValue(pistonConfig, data[i - 1].Location);
					}
				}
			}

			var pistonConfigLoad = pistonConfigIdLoad != 0 ? context.PistonConfig.Where(x => x.PistonConfigId == pistonConfigIdLoad).Single() : new PistonConfig();
			List<Piston> pistonListLoad = new List<Piston>();
			for (int i = 1; i <= 12; i++)
			{
				int pistonId = Convert.ToInt32(pistonConfigLoad.GetType().GetProperty("PistonId" + i).GetValue(pistonConfigLoad, null));
				if (pistonId != 0)
				{
					var piston = context.Piston
					.Where(x => x.PistonId == pistonId)
					.Include(x => x.PistonType)
					.Include(x => x.PistonType.Manufacturer)
					.SingleOrDefault();
					if (piston != null)
					{
						pistonListLoad.Add(piston);
					}
				}
			}

			if (pistonList.Count != pistonListLoad.Count)
			{
				changed = true;
			}
			else
			{
				for (int i = 0; i < pistonList.Count; i++)
				{
					List<string> pistonIgnoreList = new List<string> { "PistonId", "PistonAdded", "PistonType", "PistonConfigPistonId1Navigation",
					"PistonConfigPistonId2Navigation", "PistonConfigPistonId3Navigation", "PistonConfigPistonId4Navigation", "PistonConfigPistonId4Navigation",
					"PistonConfigPistonId5Navigation", "PistonConfigPistonId6Navigation", "PistonConfigPistonId7Navigation", "PistonConfigPistonId8Navigation",
					"PistonConfigPistonId9Navigation", "PistonConfigPistonId10Navigation", "PistonConfigPistonId11Navigation", "PistonConfigPistonId12Navigation" };
					changed = TypeComparison.Compare(pistonList[i], pistonListLoad[i], pistonIgnoreList);
				}
				List<string> pistonConfigIgnoreList = new List<string> { "PistonConfigId", "PistonConfigUpdated", "EngId", "Eng", "PistonId1Navigation",
					"PistonId2Navigation", "PistonId3Navigation", "PistonId4Navigation", "PistonId5Navigation", "PistonId6Navigation", "PistonId7Navigation",
					"PistonId8Navigation", "PistonId9Navigation", "PistonId10Navigation", "PistonId11Navigation", "PistonId12Navigation" };
				changed = TypeComparison.Compare(pistonConfig, pistonConfigLoad, pistonConfigIgnoreList);
			}
			return (changed, pistonConfig);
		}
	}
}