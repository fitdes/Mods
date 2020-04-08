using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineTestRecord
{
    [BindProperties]

    public class EngineTestRecordFormModel : PageModel
    {
        //project/engine selection
        public TestRecord_Eng eng { get; set; }
        //test record
        public TestRecord_TestRecord testRecord { get; set; }
        public TestRecord_FuelTank fuelTank { get; set; }
        //oil sample
        public List<TestRecord_OilSample> oilSamples { get; set; } = new List<TestRecord_OilSample>();
        //oil service
        public TestRecord_OilService oilService { get; set; }
        //health checks
        public TestRecord_EngHealth healthCheck { get; set; }
        public List<TestRecord_EngHealthCylData> cylData { get; set; } = new List<TestRecord_EngHealthCylData>();

        public void OnGet()
        {
            string debuggah = "wot";
        }

        public void SaveData()
        {
            using (TestEngContext context = new TestEngContext())
            {
                //get eng id and oil id based on engine number
                int engId = context.Eng
                    .Where(x => x.EngNumb == eng.EngNumb)
                    .OrderByDescending(x => x.EngUpdated)
                    .FirstOrDefault()
                    .EngId;
                int oilId;
                try
                {
                    oilId = context.Oil
                    .Where(x => x.EngId == engId)
                    .OrderByDescending(x => x.OilUpdated)
                    .Single()
                    .OilId;
                }
                catch (Exception)
                {
                    oilId = 1104;
                }


                //save data to relevant tables (if relevant)
                //test record
                //assign form values to ef entity
                TestRecord testRecordEntity = TestRecord_Assign.TestRecord(testRecord, context);
                //add engine id
                testRecordEntity.EngId = engId;
                //add test record to db
                context.TestRecord.Add(testRecordEntity);
                //save to db
                context.SaveChanges();
                //get new test record id for saving other entities
                int testRecordId = testRecordEntity.TestRecordId;

                //fuel tank (if tank has changed --> date and time inputs disabled hence default values)
                if (fuelTank.Date != "default" && fuelTank.Time != "default")
                {
                    ChangeTank(fuelTank);
                }

                //health checks
                if (healthCheck.TestNo != 0)
                {
                    EngHealth healthCheckEntity = TestRecord_Assign.HealthCheck(healthCheck, cylData, context);
                    healthCheckEntity.TestRecordId = testRecordId;
                    context.EngHealth.Add(healthCheckEntity);
                    context.SaveChanges();
                }
                //oil service
                if (oilService.TestNo != 0)
                {
                    Oil oilServiceEntity = TestRecord_Assign.OilService(oilService, oilId, context);
                    oilServiceEntity.TestRecordId = testRecordId;
                    oilServiceEntity.OilCellHours = testRecord.CellHours;
                    //do not add oil to db --> editing existing entry
                    context.SaveChanges();
                }
                //oil sample/meas
                if (oilSamples.Count > 0)
                {
                    List<OilMeas> oilSampleEntities = TestRecord_Assign.OilSample(oilSamples, context);
                    foreach (OilMeas o in oilSampleEntities)
                    {
                        o.TestRecordId = testRecordId;
                        o.OilMeasCellHours = testRecord.CellHours;
                        o.OilId = oilId;
                        context.OilMeas.Add(o);
                    }
                    context.SaveChanges();
                }
            }
        }


        //conditional dropdowns and autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }

        //function to open engine config form (with relevant engine) in new tab if user clicks button
        public JsonResult OnPostEngineConfigurationForm(string formEngNum)
        {
            //use engine no to get engine id for form
            using (TestEngContext context = new TestEngContext())
            {
                var engId = context.Eng.Where(x => x.EngNumb == formEngNum).Single().EngId;
                //set cookie for submission page
                Response.Cookies.Append("subFormCookie", "true");
                //return to browser for redirect
                return new JsonResult(engId);
            }
        }

        //function to get tank and store in session --> for dropdown
        public JsonResult OnPostLoadTank(string engNum)
        {
            string tankType = null;
            using (TestEngContext context = new TestEngContext())
            {
                var locationType = context.Eng
                    .Where(x => x.EngNumb == engNum)
                    .Select(x => x.LocationType)
                    .FirstOrDefault();

                tankType = context.Tank
                    .Where(x => x.LocationType == locationType)
                    .Select(x => x.TankType.TankType1)
                    .FirstOrDefault();
            }
            return new JsonResult(tankType);
        }
        //function to check chosen tank against existing tank for cell/location --> called via AJAX
        public JsonResult OnPostCheckTank(string locationType, string tankType)
        {
            //init
            bool changed = false;

            //query db
            using (TestEngContext context = new TestEngContext())
            {
                //location id
                var locationTypeId = context.LocationType
                    .Where(x => x.LocationType1 == locationType)
                    .Single()
                    .LocationTypeId;
                //tank id
                var tankTypeId = context.TankType
                    .Where(x => x.TankType1 == tankType)
                    .Single()
                    .TankTypeId;
                //tank
                var tank = context.Tank
                    .Where(x => x.LocationTypeId == locationTypeId)
                    .OrderByDescending(x => x.FuelUpdated)
                    .FirstOrDefault();
                //check if tank has changed
                if (tank != null)
                {
                    if (tank.TankTypeId != tankTypeId)
                    {
                        changed = true;
                    }
                }
                else
                {
                    //if no tank entry exists for location --> make a new one by default
                    changed = true;
                }
            }
            return new JsonResult(changed);
        }
        //function to change tank used for location in db to new value selected by user
        public void ChangeTank(TestRecord_FuelTank fuelTank)
        {
            //concatenate date and time into correct format for db
            DateTime fuelUpdated = Convert.ToDateTime(fuelTank.Date + " " + fuelTank.Time);

            using (TestEngContext context = new TestEngContext())
            {
                //location id
                var locationTypeId = context.LocationType
                    .Where(x => x.LocationType1 == fuelTank.LocationType)
                    .Single()
                    .LocationTypeId;
                //tank id
                var tankTypeId = context.TankType
                    .Where(x => x.TankType1 == fuelTank.TankType)
                    .Single()
                    .TankTypeId;
                //create new tank entry
                var tank = new Tank
                {
                    LocationTypeId = locationTypeId,
                    TankTypeId = tankTypeId,
                    FuelUpdated = fuelUpdated
                };
                //add to db and save
                context.Add(tank);
                context.SaveChanges();
            }
        }

        //table builder function
        public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType)
        {
            string html = null, display = null;
            string engType = null;
            for (int i = 2; i < values.Length; i++)
            {
                engType += values[i] + " ";
            }
            if (values[0] != null)
            {
                //testRecord specific --> get engId from engNumb for query
                column = "EngId";
                string[] engIdArr = null;
                using (TestEngContext context = new TestEngContext())
                {
                    var projId = context.Project
                        .Where(x => x.ProjectCode == values[1] && x.EngineType == engType)
                        .FirstOrDefault().ProjectId;

                    // account for more than one entry of the same engine #
                    var engIds = context.Eng
                        .Where(x => x.EngNumb == values[0] && x.ProjectId == projId)
                        .OrderBy(x => x.EngUpdated)
                        .Select(x => x.EngId)
                        .ToList();
                    engIdArr = engIds.Select(x => x.ToString()).ToArray();
                }
                //continue as normal
                (html, display) = TableBuild.Build("TestRecord", tableType, sortFilter, column, engIdArr);
            }
            return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        }

        public void OnPostExportTable()
        {

        }

        //form submission handler
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data
                SaveData();
                //session variables for form submission page
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Engine Test Record Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Engine Number:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Project Code:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, eng.EngNumb);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, eng.ProjectCode);
                //redirect
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
}