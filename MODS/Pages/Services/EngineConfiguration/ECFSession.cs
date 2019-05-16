using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using MODS.TestEngDbModels;
using Microsoft.EntityFrameworkCore;

namespace MODS.Pages.Services.EngineConfiguration
{
	public static class ECFSession
	{
		public static void Eng(Eng eng)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString("engineConfig_project", eng.Project.ProjectCode + " " + eng.Project.EngineType);
			httpAccess.HttpContext.Session.SetString("engineConfig_engineNumber", eng.EngNumb);
			httpAccess.HttpContext.Session.SetString("engineConfig_description", eng.EngDesc);
			httpAccess.HttpContext.Session.SetString("engineConfig_cylinders", eng.CylNo.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_engineType", eng.EngType.EngType1);
			httpAccess.HttpContext.Session.SetString("engineConfig_location", eng.LocationType.LocationType1);
			httpAccess.HttpContext.Session.SetString("engineConfig_bore", eng.Bore.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_stroke", eng.Stroke.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_rodLength", eng.RodLength.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_crankThrow", eng.CrankThrow.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_compressionRatio", eng.Cr.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_crankOffset", eng.CrankOffset.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_pinOffset", eng.PinOffset.ToString());
			httpAccess.HttpContext.Session.SetString("engineConfig_capacity", eng.Capacity.ToString());
			//id for comparison
			httpAccess.HttpContext.Session.SetInt32("engineConfig_engineId", eng.EngId);
		}
		public static void Oil(Oil oil)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString("engineConfig_oil_manufacturer", oil.OilType.OilManufacturer);
			httpAccess.HttpContext.Session.SetString("engineConfig_oil_range", oil.OilType.OilRange);
			httpAccess.HttpContext.Session.SetString("engineConfig_oil_grade", oil.OilType.OilGrade);
			httpAccess.HttpContext.Session.SetInt32("engineConfig_oilId", oil.OilId);
		}
		public static void Coolant(Coolant coolant)
		{
			HttpContextAccessor httpAccess = new HttpContextAccessor();
			httpAccess.HttpContext.Session.SetString("engineConfig_coolant_type", coolant.CoolantType.CoolantType1);
			httpAccess.HttpContext.Session.SetString("engineConfig_coolant_ratio", coolant.CoolantType.CoolantRatio);
			httpAccess.HttpContext.Session.SetInt32("engineConfig_coolantId", coolant.CoolantId);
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
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_type" + i, turbo.TurbType.BoostingType.BoostingType1);
						//manufacturer
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_manufacturer" + i, turbo.TurbType.Manufacturer.Manufacturer1);
						//customer pn
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_customerPartNo" + i, turbo.TurbType.CustomerPn);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_serialNo" + i, turbo.TurbSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_boost_location" + i,
							config.GetType().GetProperty("TurbLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_turbConfigId", config.TurbConfigId);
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
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_type" + i, cam.CamType.CamType1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_partNo" + i, cam.CamType.CamPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_serialNo" + i, cam.CamSn);
						//mop
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_mop" + i,
							config.GetType().GetProperty("Mop" + i).GetValue(config, null).ToString());
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_cam_location" + i,
							config.GetType().GetProperty("CamLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_camConfigId", config.CamConfigId);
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
						httpAccess.HttpContext.Session.SetString("engineConfig_head_manufacturer" + i, head.HeadType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_head_partNo" + i, head.HeadType.HeadPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_head_serialNo" + i, head.HeadSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_head_location" + i,
							config.GetType().GetProperty("HeadLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_headConfigId", config.HeadConfigId);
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
						//manufacturer
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_manufacturer" + i, inj.InjType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_partNo" + i, inj.InjType.InjPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_serialNo" + i, inj.InjSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_injector_location" + i,
							config.GetType().GetProperty("InjLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_injConfigId", config.InjConfigId);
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
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_manufacturer" + i, piston.PistonType.Manufacturer.Manufacturer1);
						//part no
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_partNo" + i, piston.PistonType.PistonPartNo);
						//serial no
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_serialNo" + i, piston.PistonSn);
						//location
						httpAccess.HttpContext.Session.SetString("engineConfig_piston_location" + i,
							config.GetType().GetProperty("PistonLoc" + i).GetValue(config, null).ToString());
					}
				}
				httpAccess.HttpContext.Session.SetInt32("engineConfig_pistonConfigId", config.PistonConfigId);
			}
			return (count, list);
		}
	}
}
