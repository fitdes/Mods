using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MODS.FormsTablesLib;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using MODS.Utils.FuelDataUtils;
using UtilitiesExtensionsLib.Extensions;
using System.Globalization;

namespace MODS.Utils.FormUtils
{
    public static class FormInputs
    {
        public static JsonResult FormInputsMain(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            string result = "";
            if (componentNo > maxComponentNo)   //check
            {
                return new JsonResult("");
            }
            switch (type)
            {
                case "autoFill":
                    result = AutoFills(target, condition1, componentNo);
                    break;
                case "dropDown":
                    result = DropDowns(target, condition1, condition2, condition3, componentNo);
                    break;
                default:
                    break;
            }
            return new JsonResult(result);
        }
        public static string AutoFills(string target, string condition1 = null, int componentNo = 0)
        {
            string value = null;
            using (var context = new TestEngContext())
            {
                switch (target)
                {
                    //engine test record
                    case "engineTestRecord_engType":
                        var engineTestRecord_engTypeQuery = context.Eng.Where(x => x.EngNumb == condition1)
                            .Include(x => x.EngType).OrderByDescending(x => x.EngId).FirstOrDefault();
                        value = engineTestRecord_engTypeQuery?.EngType.EngType1;
                        break;
                    case "engineTestRecord_cylNum":
                        var engineTestRecord_cylNumQuery = context.Eng.Where(x => x.EngNumb == condition1)
                            .OrderByDescending(x => x.EngId).FirstOrDefault();
                        value = engineTestRecord_cylNumQuery?.CylNo.ToString();
                        break;
                    case "engineTestRecord_emsCal":
                        var engineTestRecord_emsCalQuery = context.TestRecord.Where(x => x.Eng.EngNumb == condition1)
                            .OrderByDescending(x => x.TestRecordUpdated).FirstOrDefault();
                        value = engineTestRecord_emsCalQuery?.EmsCalibration;
                        break;
                    case "engineTestRecord_location":
                        var engineTestRecord_locationQuery = context.Eng.Where(x => x.EngNumb == condition1)
                            .Include(x => x.LocationType).OrderByDescending(x => x.EngId).FirstOrDefault();
                        value = engineTestRecord_locationQuery?.LocationType.LocationType1;
                        break;
                    case "engineTestRecord_tank":
                        var engineTestRecord_tankQuery = context.Tank.Where(x => x.LocationType.LocationType1 == condition1)
                            .Include(x => x.TankType).SingleOrDefault();
                        value = engineTestRecord_tankQuery?.TankType.TankType1;
                        break;
                    //head
                    case "engineConfig_head_description":
                    case "newHead_description": //double up cases on repeated dropdowns
                        var engineConfig_headDescQuery = context.HeadType.Where(x => x.HeadPartNo == condition1).SingleOrDefault();
                        value = engineConfig_headDescQuery?.HeadTypeDesc;    //elvis operator!
                        break;
                    //cam
                    case "engineConfig_cam_description":
                    case "newCam_description":
                        var engineConfig_camDescQuery = context.CamType.Where(x => x.CamPartNo == condition1).SingleOrDefault();
                        value = engineConfig_camDescQuery?.CamTypeDesc;
                        break;
                    case "newCam_duration":
                        var newCam_camDurationQuery = context.CamType.Where(x => x.CamPartNo == condition1).SingleOrDefault();
                        value = newCam_camDurationQuery?.CamDuration.ToString();
                        break;
                    case "newCam_maxLift":
                        var newCam_camMaxLiftQuery = context.CamType.Where(x => x.CamPartNo == condition1).SingleOrDefault();
                        value = newCam_camMaxLiftQuery?.CamMaxLift.ToString();
                        break;
                    //piston
                    case "engineConfig_piston_description":
                    case "newPiston_description":
                        var engineConfig_pistonTypeQuery = context.PistonType.Where(x => x.PistonPartNo == condition1).SingleOrDefault();
                        value = engineConfig_pistonTypeQuery?.PistonTypeDesc;
                        break;
                    //boost
                    case "engineConfig_boost_manufacturerPartNo":
                    case "newBoost_manufacturerPn":
                        var engineConfig_boostManufacturerPnQuery = context.TurbType.Where(x => x.CustomerPn == condition1).FirstOrDefault();
                        value = engineConfig_boostManufacturerPnQuery?.ManufacturerPn;
                        break;
                    //inj
                    case "newInj_nozzleCount":
                        var newInj_nozzleCountQuery = context.InjType.Where(x => x.InjPartNo == condition1).SingleOrDefault();
                        value = newInj_nozzleCountQuery?.NozzelCnt.ToString();
                        break;
                    case "newInj_qStatRefPress":
                        var newInj_qStatRefPressQuery = context.InjType.Where(x => x.InjPartNo == condition1).SingleOrDefault();
                        value = newInj_qStatRefPressQuery?.QStatRefPress.ToString();
                        break;
                    case "newInj_maxPress":
                        var newInj_maxPressQuery = context.InjType.Where(x => x.InjPartNo == condition1).SingleOrDefault();
                        value = newInj_maxPressQuery?.MaxPress.ToString();
                        break;
                    default:
                        break;
                }
            }
            return value;
        }
        public static string DropDowns(string target, string condition1 = null, string condition2 = null, string condition3 = null,
            int i = 0)
        {
            HttpContextAccessor http = new HttpContextAccessor();
            string selectedValue = null;
            List<string> query = new List<string>();
            using (var context = new TestEngContext())
            {
                switch (target)
                {
                    #region Test Cell Changelog
                    //test cell changelog
                    case "testcellChangelog_engineer":
                        selectedValue = http.HttpContext.Session.GetString(LoginSessionNames.name);
                        goto case "testengineer_generic";
                    case "testcellChangelog_location":
                        // Gets the current cell
                        if (condition1 != null)
                        {
                            selectedValue = IPDetector.thisCell(context, condition1);
                        }
                        query = context.LocationType.Select(x => x.LocationType1).ToList();
                        break;
                    case "testcellChangelog_workType":
                        query = context.WorkType.Select(x => x.WorkType1).ToList();
                        break;
                    case "testcellChangelog_activity":
                        query = context.CellActivity.Select(x => x.CellActivity1).ToList();
                        break;
                    case "testcellChangelog_item":
                        int wTypeId = context.WorkType.Where(x => x.WorkType1 == condition1).Select(x => x.WorkTypeId).FirstOrDefault();
                        query = context.CellItem.Where(x => x.WorkTypeId == wTypeId).OrderBy(x => x.CellItem1).Select(x => x.CellItem1).ToList();
                        break;
                    case "testcellChangelog_pSwitch":
                        int pSw = 3;
                        query = context.PidSwitch.Where(x => x.PidSwitchId != pSw).OrderBy(x => x.PidSwitchId).Select(x => x.PidSwitch1).ToList();
                        break;
                    case "testcellChangelog_dSwitch":
                        int dSw = 2;
                        query = context.PidSwitch.Where(x => x.PidSwitchId != dSw).OrderBy(x => x.PidSwitchId).Select(x => x.PidSwitch1).ToList();
                        break;
                    case "testcellChangelog_chanType":
                        query = context.ChannelTypes.Select(x => x.ChannelTypes1).ToList();
                        break;
                    case "testcellChangelog_chanNum":
                        List<int> _nums = Enumerable.Range(1, 2000).ToList();
                        //query = new List<string>
                        //{
                        query = _nums.ConvertAll<string>(x => x.ToString());
                        //};
                        break;
                    case "testcellChangelog_chanName":
                        query = context.ChannelNames
                          .Select(x => x.ChannelName)
                            .Where(x => x != null)
                            .ToList();
                        query.AddRange(context.NormNames
                            .Select(y => y.NormName)
                            .ToList());
                        query.Sort();
                        query.Add("Other: Add Channel");
                        break;

                    case "testcellChangelog_engId":
                        query = context.Eng
                            .Select(x => x.EngId.ToString())
                            .ToList();
                        break;
                    #endregion
                    #region Residency Plot
                    case "residencyPlot_componentId":

                        string dbTable;
                        switch (condition1)
                        {
                            case "Cam":
                                dbTable = "cam";
                                //List<string> engQuery = context.Eng
                                //    .Where(x => x.LocationTypeId == Convert.ToInt16(condition2))
                                //    .Select(x => x.EngId.ToString())
                                //    .ToList();

                                query = (from a in context.Eng
                                         join b in context.CamConfig on a.EngId equals b.EngId
                                         join c in context.Cam on b.CamId1 equals c.CamId
                                         //where a.LocationTypeId == Convert.ToInt16(condition2)
                                         select c.CamId.ToString()).ToList();

                                //List<string> camConfigQuery = context.CamConfig
                                //    .Where(x=>x.EngId == engQuery)
                                //query = context.Cam
                                //    .Where(x => x.LocationTypeId == Convert.ToInt16(condition2))
                                //    .Where(context.Cam => )
                                //    .Select(x => x.EngId.ToString())
                                //    .ToList();
                                break;
                            case "Engine":
                                dbTable = "Eng";
                                query = context.Eng
                                    .Where(x => x.LocationTypeId == Convert.ToInt16(condition2))
                                    .Select(x => x.EngNumb.ToString())
                                    .ToList();
                                break;
                            case "Injector":
                                dbTable = "inj";
                                break;
                            case "Head":
                                dbTable = "head";
                                break;
                            case "Piston":
                                dbTable = "piston";
                                break;
                            case "Dyno":
                                dbTable = "dyno";
                                break;
                            case "Turbo":
                                dbTable = "turbo";
                                break;
                            default:
                                dbTable = null;
                                break;
                        }
                        if (dbTable != null)
                        {
                            //query = context.
                            //    .Where(x => x.LocationTypeId == Convert.ToInt16(condition2))
                            //    .Select(x => x.EngId.ToString())
                            //    .ToList();
                            //query = context.Eng
                            //    .Where(x => x.LocationTypeId == Convert.ToInt16(condition2))
                            //    .Select(x => x.EngId.ToString())
                            //    .ToList();
                        }
                        else
                        {

                        }
                        break;
                    #endregion

                    //new user access levels
                    case "newUser_accessLevels":
                        query = context.EmployeeAccessLevel.Select(x => x.AccessLevel).ToList();
                        break;
                    //fuel tank dropdown
                    case "fuelData_tank":
                        goto case "tank_generic";
                    //project main
                    case "project_project":
                        string all = "All Projects";
                        query.Add(all);
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.engProject);
                        //query.AddRange(context.Project.Select(x => x.ProjectCode).ToList());
                        query.AddRange(context.Project.Select(x => (x.ProjectCode).Substring(0, 3)).Distinct().ToList());
                        break;
                    case "project_engine":
                        goto case "engineTestRecord_engNum";
                    //engine test record
                    case "engineTestRecord_project":
                        goto case "engineConfig_project";
                    case "engineTestRecord_engNum":
                        //split project code
                        string[] projectCode = condition1.Split(new[] { ' ' }, 2);
                        query = context.Eng.Where(x => x.Project.ProjectCode == projectCode[0].Trim() && x.Project.EngineType == projectCode[1].Trim())
                            .Select(x => x.EngNumb).Distinct().ToList();
                        break;
                    case "engineTestRecord_engineer":
                        selectedValue = http.HttpContext.Session.GetString(LoginSessionNames.name);
                        goto case "engineer_generic";
                    case "engineTestRecord_technician":
                        goto case "technician_generic";
                    case "engineTestRecord_tank":
                        goto case "tank_generic";
                    //engine config (general)
                    case "engineConfig_location":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.engLocation);
                        query = context.LocationType.Select(x => x.LocationType1).ToList();
                        break;
                    case "engineConfig_project":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.engProject);
                        query = context.Project.Select(x => (x.ProjectCode + " " + x.EngineType)).ToList();
                        break;
                    case "engineConfig_engineType":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.engType);
                        query = context.EngType.Select(x => x.EngType1).ToList();
                        break;
                    //engine config (oil)
                    case "engineConfig_oil_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.oilManufacturer);
                        query = context.OilType.Select(x => x.OilManufacturer).Distinct().ToList();
                        break;
                    case "engineConfig_oil_range":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.oilRange);
                        query = context.OilType.Where(x => x.OilManufacturer == condition1).Select(x => x.OilRange).ToList();
                        break;
                    case "engineConfig_oil_grade":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.oilGrade);
                        query = context.OilType.Where(x => x.OilManufacturer == condition1 && x.OilRange == condition2)
                            .Select(x => x.OilGrade).ToList();
                        break;
                    //engine config (coolant)
                    case "engineConfig_coolant_type":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.coolantType);
                        query = context.CoolantType.Select(x => x.CoolantType1).Distinct().ToList();
                        break;
                    case "engineConfig_coolant_ratio":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.coolantRatio);
                        query = context.CoolantType.Where(x => x.CoolantType1 == condition1).Select(x => x.CoolantRatio).ToList();
                        break;
                    //engine config (head)
                    case "engineConfig_head_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.headManufacturer + i);
                        goto case "manufacturer_generic";
                    case "engineConfig_head_partNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.headPartNo + i);
                        goto case "head_partNo_generic";
                    case "engineConfig_head_serialNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.headSerialNo + i);
                        query = context.Head.Where(x => x.HeadType.Manufacturer.Manufacturer1 == condition1
                            && x.HeadType.HeadPartNo == condition2)
                            .Select(x => x.HeadSn).ToList();
                        break;
                    //engine config (cam)
                    case "engineConfig_cam_type":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.camType + i);
                        query = context.CamType.Select(x => x.CamType1).Distinct().ToList();
                        break;
                    case "engineConfig_cam_partNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.camPartNo + i);
                        goto case "cam_partNo_generic";
                    case "engineConfig_cam_serialNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.camSerialNo + i);
                        query = context.Cam.Where(x => x.CamType.CamType1 == condition1 && x.CamType.CamPartNo == condition2)
                            .Select(x => x.CamSn).ToList();
                        break;
                    //engine config (piston)
                    case "engineConfig_piston_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.pistonManufacturer + i);
                        goto case "manufacturer_generic";
                    case "engineConfig_piston_partNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.pistonPartNo + i);
                        goto case "piston_partNo_generic";
                    case "engineConfig_piston_serialNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.pistonSerialNo + i);
                        query = context.Piston.Where(x => x.PistonType.Manufacturer.Manufacturer1 == condition1
                            && x.PistonType.PistonPartNo == condition2)
                            .Select(x => x.PistonSn).Distinct().ToList();
                        break;
                    //engine config (injector)
                    case "engineConfig_injector_type":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.injType);
                        query = context.InjType.Select(x => x.InjType1).Distinct().ToList();
                        break;
                    case "engineConfig_injector_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.injManufacturer + i);
                        goto case "manufacturer_generic";
                    case "engineConfig_injector_partNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.injPartNo + i);
                        goto case "newInj_pn";
                    case "engineConfig_injector_serialNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.injSerialNo + i);
                        query = context.Inj.Where(x => x.InjType.InjType1 == condition1 && x.InjType.Manufacturer.Manufacturer1 == condition2
                            && x.InjType.InjPartNo == condition3)
                            .Select(x => x.InjSn).Distinct().ToList();
                        break;
                    //engine config (boost)
                    case "engineConfig_boost_type":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.boostType + i);
                        goto case "boost_type_generic";
                    case "engineConfig_boost_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.boostManufacturer + i);
                        goto case "manufacturer_generic";
                    case "engineConfig_boost_customerPartNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.boostCustomerPn + i);
                        goto case "boost_partNo_generic";
                    case "engineConfig_boost_serialNo":
                        selectedValue = http.HttpContext.Session.GetString(EngineConfigSessionNames.boostSerialNo + i);
                        query = context.Turbo
                            .Where(x => x.TurbType.BoostingType.BoostingType1 == condition1
                                && x.TurbType.Manufacturer.Manufacturer1 == condition2
                                && x.TurbType.CustomerPn == condition3)
                            .Select(x => x.TurbSn).ToList();
                        break;
                    //new boost form
                    case "newBoost_type":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.boostType);
                        goto case "boost_type_generic";
                    case "newBoost_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.boostManufacturer);
                        goto case "manufacturer_generic";
                    case "newBoost_customerPn":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.boostCustomerPn);
                        goto case "boost_partNo_generic";
                    //new cam form
                    case "newCam_pn":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.camPartNo);
                        goto case "cam_partNo_generic";
                    //new head form
                    case "newHead_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.headManufacturer);
                        goto case "manufacturer_generic";
                    case "newHead_pn":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.headPartNo);
                        goto case "head_partNo_generic";
                    //new inj form
                    case "newInj_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.injManufacturer);
                        goto case "manufacturer_generic";
                    case "newInj_pn":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.injPartNo);
                        goto case "inj_partNo_generic";
                    //new piston form
                    case "newPiston_manufacturer":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.pistonManufacturer);
                        goto case "manufacturer_generic";
                    case "newPiston_pn":
                        selectedValue = http.HttpContext.Session.GetString(EngineComponentsSessionNames.pistonPartNo);
                        goto case "piston_partNo_generic";
                    //generic manufacturer
                    case "manufacturer_generic":
                        query = context.Manufacturer.Select(x => x.Manufacturer1).ToList();
                        break;
                    //generic boost type
                    case "boost_type_generic":
                        query = context.BoostingType.Select(x => x.BoostingType1).ToList();
                        break;
                    //generic boost part no
                    case "boost_partNo_generic":
                        query = context.TurbType.Where(x => x.BoostingType.BoostingType1 == condition1
                            && x.Manufacturer.Manufacturer1 == condition2)
                            .Select(x => x.CustomerPn).ToList();
                        break;
                    //generic cam part no
                    case "cam_partNo_generic":
                        query = context.CamType.Where(x => x.CamType1 == condition1).Select(x => x.CamPartNo).ToList();
                        break;
                    //generic head part no
                    case "head_partNo_generic":
                        query = context.HeadType.Where(x => x.Manufacturer.Manufacturer1 == condition1)
                            .Select(x => x.HeadPartNo).ToList();
                        break;
                    //generic piston part no
                    case "piston_partNo_generic":
                        query = context.PistonType.Where(x => x.Manufacturer.Manufacturer1 == condition1).Select(x => x.PistonPartNo).ToList();
                        break;
                    //generic inj part no
                    case "inj_partNo_generic":
                        query = context.InjType.Where(x => x.InjType1 == condition1 && x.Manufacturer.Manufacturer1 == condition2)
                            .Select(x => x.InjPartNo).Distinct().ToList();
                        break;
                    //generic employees
                    case "technician_generic":
                        query = context.Employees.Where(x => x.AccessLevelId == 3).Select(x => x.FirstName + " " + x.LastName).ToList();
                        break;
                    case "engineer_generic":
                        query = context.Employees.Where(x => x.AccessLevelId == 2 || x.AccessLevelId == 1).Select(x => x.FirstName + " " + x.LastName).ToList();
                        break;
                    case "testengineer_generic":
                        query = context.Employees.Where(x => x.AccessLevelId == 1 || x.AccessLevelId == 1).Select(x => x.FirstName + " " + x.LastName).ToList();
                        break;
                    //fuel tank
                    case "tank_generic":
                        query = context.TankType.Select(x => x.TankType1).ToList();
                        break;
                    case "fuelpdftype":
                        PdfDataTags.DataAndSourceDoc fuel_cert = http.HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
                        query = new List<string> { FuelGlobalNames.gas_95, FuelGlobalNames.gas_98, FuelGlobalNames.gas_102, FuelGlobalNames.diesel };
                        if (fuel_cert != null)
                        {
                            selectedValue = query.Where(x => x.Contains(fuel_cert.MetaData.FuelType)).FirstOrDefault();
                        }
                        break;
                    case "cellLocations":
                        if (condition1 != null)
                        {
                            selectedValue = IPDetector.thisCell(context, condition1);
                        }
                        query = context.LocationType.Select(x => x.LocationType1).ToList();
                        query = query.GetRange(0, 12);
                        //query.Insert(0, "All Cells");
                        break;
                    case "ETSchecker_filter":
                        query = new List<string>
                        {
                            "All",
                            "Conflicts Only",
                            "Matched Only"
                        };
                        selectedValue = condition1;
                        break;
                    case "fuelLevel_tankNo":
                        query = context.TankType.Select(x => x.TankType1).ToList().GetRange(0, 6);
                        break;
                    case "fuelLevel_channel":
                        //query = context.FuelTankChannels.Select(x => x.FuelTankChannelsName.Substring(0, 1) + x.FuelTankChannelsName.Substring(1).ToLower()).ToList();
                        query = context.FuelTankChannels.Select(x => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(x.FuelTankChannelsName.ToLower())).ToList();
                        break;
                    //default
                    default:
                        return "";
                }
            }
            return HtmlBuilder.BuildDropdown(query, selectedValue);
        }
    }
}