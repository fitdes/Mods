using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.SessionUtils;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class ECFSession
	{
		public static void Eng(Eng eng)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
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
		public static void Oil(Oil oil)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.oilManufacturer, oil.OilType.OilManufacturer);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.oilRange, oil.OilType.OilRange);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.oilGrade, oil.OilType.OilGrade);
			httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.oilId, oil.OilId);
		}
		public static void Coolant(Coolant coolant)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.coolantType, coolant.CoolantType.CoolantType1);
			httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.coolantRatio, coolant.CoolantType.CoolantRatio);
			httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.coolantId, coolant.CoolantId);
		}
		public static (int, List<Turbo>) Turbo(TurbConfig config)
		{
			int count = 0;
			List<Turbo> list = new List<Turbo>();
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 4; i++)
				{
					int turbId = Convert.ToInt32(config.GetType().GetProperty("TurbId" + i).GetValue(config, null));
					if (turbId != 0)
					{
						if (config.TurbLoc1 == "Null Placeholder")
						{
							continue;
						}
						count++;
						var turbo = context.Turbo.Where(x => x.TurbId == turbId)
							.Include(x => x.TurbType)
							.Include(x => x.TurbType.BoostingType)
							.Include(x => x.TurbType.Manufacturer)
							.Single();
						list.Add(turbo);
						//boosting type
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostType + i, turbo.TurbType.BoostingType.BoostingType1);
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostManufacturer + i, turbo.TurbType.Manufacturer.Manufacturer1);
						//customer pn
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostCustomerPn + i, turbo.TurbType.CustomerPn);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostSerialNo + i, turbo.TurbSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.boostLoc + i,
							config.GetType().GetProperty("TurbLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.turbConfigId, config.TurbConfigId);
			}
			return (count, list);
		}
		public static (int, List<Cam>) Cam(CamConfig config)
		{
			int count = 0;
			List<Cam> list = new List<Cam>();
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 4; i++)
				{
					int camId = Convert.ToInt32(config.GetType().GetProperty("CamId" + i).GetValue(config, null));
					if (camId != 0)
					{
						count++;
						var cam = context.Cam.Where(x => x.CamId == camId)
							.Include(x => x.CamType)
							.Single();
						list.Add(cam);
						//cam type
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camType + i, cam.CamType.CamType1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camPartNo + i, cam.CamType.CamPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camSerialNo + i, cam.CamSn);
						//mop
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camMop + i,
							config.GetType().GetProperty("Mop" + i).GetValue(config, null).ToString());
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.camLoc + i,
							config.GetType().GetProperty("CamLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.camConfigId, config.CamConfigId);
			}
			return (count, list);
		}
		public static (int, List<Head>) Head(HeadConfig config)
		{
			int count = 0;
			List<Head> list = new List<Head>();
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 4; i++)
				{
					int headId = Convert.ToInt32(config.GetType().GetProperty("HeadId" + i).GetValue(config, null));
					if (headId != 0)
					{
						count++;
						var head = context.Head.Where(x => x.HeadId == headId)
							.Include(x => x.HeadType)
							.Include(x => x.HeadType.Manufacturer)
							.Single();
						list.Add(head);
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headManufacturer + i, head.HeadType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headPartNo + i, head.HeadType.HeadPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headSerialNo + i, head.HeadSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.headLoc + i,
							config.GetType().GetProperty("HeadLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.headConfigId, config.HeadConfigId);
			}
			return (count, list);
		}
		public static (int, List<Inj>) Inj(InjConfig config)
		{
			int count = 0;
			List<Inj> list = new List<Inj>();
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 12; i++)
				{
					int injId = Convert.ToInt32(config.GetType().GetProperty("InjId" + i).GetValue(config, null));
					if (injId != 0)
					{
						count++;
						var inj = context.Inj.Where(x => x.InjId == injId)
							.Include(x => x.InjType)
							.Include(x => x.InjType.Manufacturer)
							.Single();
						list.Add(inj);
						//type
						if (i == 1)
							httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injType, inj.InjType.InjType1);
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injManufacturer + i, inj.InjType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injPartNo + i, inj.InjType.InjPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injSerialNo + i, inj.InjSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.injLoc + i,
							config.GetType().GetProperty("InjLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.injConfigId, config.InjConfigId);
			}
			return (count, list);
		}
		public static (int, List<Piston>) Piston(PistonConfig config)
		{
			int count = 0;
			List<Piston> list = new List<Piston>();
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			using (var context = new TestEngContext())
			{
				for (int i = 1; i <= 12; i++)
				{
					int pistonId = Convert.ToInt32(config.GetType().GetProperty("PistonId" + i).GetValue(config, null));
					if (pistonId != 0)
					{
						count++;
						var piston = context.Piston.Where(x => x.PistonId == pistonId)
							.Include(x => x.PistonType)
							.Include(x => x.PistonType.Manufacturer)
							.Single();
						list.Add(piston);
						//manufacturer
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonManufacturer + i, piston.PistonType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonPartNo + i, piston.PistonType.PistonPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonSerialNo + i, piston.PistonSn);
						//location
						httpAccess.HttpContext.Session.SetString(EngineConfigSessionNames.pistonLoc + i,
							config.GetType().GetProperty("PistonLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32(EngineConfigSessionNames.pistonConfigId, config.PistonConfigId);
			}
			return (count, list);
		}
	}
}