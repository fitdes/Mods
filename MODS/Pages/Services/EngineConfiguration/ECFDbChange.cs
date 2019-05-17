using MODS.TestEngDbModels;
using MODS.Tools;
using System;
using System.Collections.Generic;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFDbChange
	{
		public static void Insert(string formType, Eng eng, Oil oil, Coolant coolant, TurbConfig turbConfig, List<Turbo> turbList, CamConfig camConfig, 
			HeadConfig headConfig, InjConfig injConfig, PistonConfig pistonConfig, TestEngContext context)
		{
			context.Eng.Add(eng);
			oil.EngId = eng.EngId;
			context.Oil.Add(oil);
			coolant.EngId = eng.EngId;
			context.Coolant.Add(coolant);
			camConfig.EngId = eng.EngId;
			context.CamConfig.Add(camConfig);
			headConfig.EngId = eng.EngId;
			context.HeadConfig.Add(headConfig);
			injConfig.EngId = eng.EngId;
			context.InjConfig.Add(injConfig);
			pistonConfig.EngId = eng.EngId;
			context.PistonConfig.Add(pistonConfig);
			if (turbList.Count > 0)
			{
				turbConfig.EngId = eng.EngId;
				context.TurbConfig.Add(turbConfig);
			}
			else
			{
				if (formType == "upd")
				{

				}
			}
			context.SaveChanges();
			//else
			//{
			//	if (turbList.Count > 0)
			//	{
			//		newTurbConfig.TurbId1 = 31;
			//		newTurbConfig.TurbLoc1 = "Null Placeholder"
			//	}
			//}
		}
		public static void UpdateEng(int engId, Eng newEng, TestEngContext context)
		{
			newEng.EngEdited = DateTime.Now.ToString("yyyy-dd-MM HH:mm:ss");
			List<string> ignoreList = new List<string> { "EngId", "Project", "LocationType", "EngType", "EmployeeId", "EngUpdated", "Oil",
				"Coolant", "TurbConfig", "CamConfig", "HeadConfig", "InjConfig", "PistonConfig", "TestRecord" };
			TypeComparison.CompareAndSet(engId, newEng, ignoreList, context);
		}
		public static void UpdateOil(int oilId, Oil newOil, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "OilId", "OilType", "EngId", "Eng", "OilMeas", "OilAdded" };
			TypeComparison.CompareAndSet(oilId, newOil, ignoreList, context);
		}
		public static void UpdateCoolant(int coolantId, Coolant newCoolant, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "CoolantId", "CoolantType", "EngId", "Eng", "CoolantQuantity", "CoolantAdded" };
			TypeComparison.CompareAndSet(coolantId, newCoolant, ignoreList, context);
		}
		public static void UpdateTurbo(int turbConfigId, TurbConfig newTurbConfig, TestEngContext context, List<Turbo> newTurbList)
		{
			List<string> ignoreList = new List<string> { "TurbConfigId", "EngId", "Eng", "TurbConfigUpdated", "TurbId1Navigation",
				"TurbId2Navigation", "TurbId3Navigation", "TurbId4Navigation" };
			if (newTurbList.Count > 0)
			{
				TypeComparison.CompareAndSet(turbConfigId, newTurbConfig, ignoreList, context);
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
			TypeComparison.CompareAndSet(camConfigId, newCamConfig, ignoreList, context);
		}
		public static void UpdateHead(int headConfigId, HeadConfig newHeadConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "HeadConfigId", "HeadConfigUpdated", "EngId", "Eng", "HeadId1Navigation",
				"HeadId2Navigation", "HeadId3Navigation", "HeadId4Navigation" };
			TypeComparison.CompareAndSet(headConfigId, newHeadConfig, ignoreList, context);
		}
		public static void UpdateInj(int injConfigId, InjConfig newInjConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "InjConfigId", "InjConfigUpdated", "EngId", "Eng", "InjId1Navigation",
				"InjId2Navigation", "InjId3Navigation", "InjId4Navigation", "InjId5Navigation", "InjId6Navigation", "InjId7Navigation",
				"InjId8Navigation", "InjId9Navigation", "InjId10Navigation", "InjId11Navigation", "InjId12Navigation" };
			TypeComparison.CompareAndSet(injConfigId, newInjConfig, ignoreList, context);
		}
		public static void UpdatePiston(int pistonConfigId, PistonConfig newPistonConfig, TestEngContext context)
		{
			List<string> ignoreList = new List<string> { "PistonConfigId", "PistonConfigUpdated", "EngId", "Eng", "PistonId1Navigation",
				"PistonId2Navigation", "PistonId3Navigation", "PistonId4Navigation", "PistonId5Navigation", "PistonId6Navigation", "PistonId7Navigation",
				"PistonId8Navigation", "PistonId9Navigation", "PistonId10Navigation", "PistonId11Navigation", "PistonId12Navigation" };
			TypeComparison.CompareAndSet(pistonConfigId, newPistonConfig, ignoreList, context);
		}
	}
}