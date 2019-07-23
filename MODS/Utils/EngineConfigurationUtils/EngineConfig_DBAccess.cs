using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class EngineConfig_DBAccess
	{
		//
		// insert queries
		//
		public static int InsertEng(Eng eng, TestEngContext context)
		{
			context.Eng.Add(eng);
			context.SaveChanges();
			return eng.EngId;
		}
		public static void InsertOil(int engId, Oil oil, TestEngContext context)
		{
			oil.EngId = engId;
			context.Oil.Add(oil);
			context.SaveChanges();
		}
		public static void InsertCoolant(int engId, Coolant coolant, TestEngContext context)
		{
			coolant.EngId = engId;
			context.Coolant.Add(coolant);
			context.SaveChanges();
		}
		public static void InsertTurbo(int engId, TurbConfig turbConfig, TestEngContext context)
		{
			if (turbConfig != null)
			{
				turbConfig.EngId = engId;
				context.TurbConfig.Add(turbConfig);
				context.SaveChanges();
			}
		}
		public static void InsertCam(int engId, CamConfig camConfig, TestEngContext context)
		{
			camConfig.EngId = engId;
			context.CamConfig.Add(camConfig);
			context.SaveChanges();
		}
		public static void InsertHead(int engId, HeadConfig headConfig, TestEngContext context)
		{
			headConfig.EngId = engId;
			context.HeadConfig.Add(headConfig);
			context.SaveChanges();
		}
		public static void InsertInj(int engId, InjConfig injConfig, TestEngContext context)
		{
			injConfig.EngId = engId;
			context.InjConfig.Add(injConfig);
			context.SaveChanges();
		}
		public static void InsertPiston(int engId, PistonConfig pistonConfig, TestEngContext context)
		{
			pistonConfig.EngId = engId;
			context.PistonConfig.Add(pistonConfig);
			context.SaveChanges();
		}
		//
		// update queries
		//
		public static void UpdateEng(int engId, Eng newEng, TestEngContext context)
		{
			newEng.EngEdited = DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss");
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "Employee", "EngUpdated", "Oil",
				"Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			ContextCompareSet.CompareAndSet(engId, newEng, ignoreList, context);
		}
		public static void UpdateOil(int oilId, Oil newOil, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilUpdated", "EmployeeId", "Employee",
				"OilAdded", "OilRemoved", "OilTestNo", "OilCellHours", "TestRecordId", "TestRecord" };
			ContextCompareSet.CompareAndSet(oilId, newOil, ignoreList, context);
		}
		public static void UpdateCoolant(int coolantId, Coolant newCoolant, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantUpdated" };
			ContextCompareSet.CompareAndSet(coolantId, newCoolant, ignoreList, context);
		}
		public static void UpdateTurbo(int turbConfigId, TurbConfig newTurbConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
				"TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
			ContextCompareSet.CompareAndSet(turbConfigId, newTurbConfig, ignoreList, context);
		}
		public static void UpdateCam(int camConfigId, CamConfig newCamConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "CamConfigId", "CamConfigUpdated", "EngId", "Eng", "CamId1Navigation",
				"CamId2Navigation", "CamId3Navigation", "CamId4Navigation" };
			ContextCompareSet.CompareAndSet(camConfigId, newCamConfig, ignoreList, context);
		}
		public static void UpdateHead(int headConfigId, HeadConfig newHeadConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "HeadConfigId", "HeadConfigUpdated", "EngId", "Eng", "HeadId1Navigation",
				"HeadId2Navigation", "HeadId3Navigation", "HeadId4Navigation" };
			ContextCompareSet.CompareAndSet(headConfigId, newHeadConfig, ignoreList, context);
		}
		public static void UpdateInj(int injConfigId, InjConfig newInjConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "InjConfigId", "InjConfigUpdated", "EngId", "Eng", "InjId1Navigation",
				"InjId2Navigation", "InjId3Navigation", "InjId4Navigation", "InjId5Navigation", "InjId6Navigation", "InjId7Navigation",
				"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation", "InjId13Navigation",
				"InjId14Navigation", "InjId15Navigation", "InjId16Navigation", "InjId17Navigation", "InjId18Navigation", "InjId19Navigation",
				"InjId20Navigation", "InjId21Navigation", "InjId22Navigation", "InjId23Navigation", "InjId24Navigation" };
			ContextCompareSet.CompareAndSet(injConfigId, newInjConfig, ignoreList, context);
		}
		public static void UpdatePiston(int pistonConfigId, PistonConfig newPistonConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "PistonConfigId", "PistonConfigUpdated", "EngId", "Eng", "PistonId1Navigation",
				"PistonId2Navigation", "PistonId3Navigation", "PistonId4Navigation", "PistonId5Navigation", "PistonId6Navigation", "PistonId7Navigation",
				"PistonId8Navigation", "PistonId9Navigation", "PistonId10Navigation", "PistonId11Navigation", "PistonId12Navigation" };
			ContextCompareSet.CompareAndSet(pistonConfigId, newPistonConfig, ignoreList, context);
		}
	}
}