using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class ECFDbChange
	{
		public static void Insert(string formType, Eng eng, Oil oil, Coolant coolant, TurbConfig turbConfig, List<Turbo> turbList, CamConfig camConfig, 
			HeadConfig headConfig, InjConfig injConfig, PistonConfig pistonConfig, TestEngContext context)
		{
			int engId = InsertEng(eng, context);
			InsertOil(engId, oil, context);
			InsertCoolant(engId, coolant, context);
			InsertTurbo(engId, turbConfig, new List<Turbo>(), turbList, formType, context);
			InsertCam(engId, camConfig, context);
			InsertHead(engId, headConfig, context);
			InsertInj(engId, injConfig, context);
			InsertPiston(engId, pistonConfig, context);
		}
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
		public static void InsertTurbo(int engId, TurbConfig turbConfig, List<Turbo> oldTurbList, List<Turbo> newTurbList, 
			string formType, TestEngContext context)
		{
			if (newTurbList.Count > 0)
			{
				turbConfig.EngId = engId;
				context.TurbConfig.Add(turbConfig);
			}
			else
			{
				if (formType == "upd")
				{
					int oldCount = 0;
					for (int i = 0; i < 4; i++)
					{
						if (oldTurbList[i].TurbId != 0)
							oldCount++;
					}
					if (oldCount > 0)
					{
						turbConfig.TurbId1 = 31;
						turbConfig.TurbLoc1 = "Null Placeholder";
						turbConfig.EngId = engId;
						context.TurbConfig.Add(turbConfig);
					}
				}
			}
			context.SaveChanges();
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
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilAdded" };
			ContextCompareSet.CompareAndSet(oilId, newOil, ignoreList, context);
		}
		public static void UpdateCoolant(int coolantId, Coolant newCoolant, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantAdded" };
			ContextCompareSet.CompareAndSet(coolantId, newCoolant, ignoreList, context);
		}
		public static void UpdateTurbo(int turbConfigId, TurbConfig newTurbConfig, TestEngContext context, List<Turbo> newTurbList)
		{
			List<string> ignoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
				"TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
			if (newTurbList.Count > 0)
			{
				ContextCompareSet.CompareAndSet(turbConfigId, newTurbConfig, ignoreList, context);
			}
			else
			{
				var tc = context.Find(typeof(TurbConfig), turbConfigId);
				if (tc != null)
				{
					context.TurbConfig.Remove((TurbConfig)tc);
					context.SaveChanges();
				}
			}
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
				"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation" };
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