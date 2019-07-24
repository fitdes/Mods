using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Pages.Services.EngineTestRecord
{
    public class EngineTestRecordFormModel : PageModel
    {
        //project/engine selection
        [BindProperty]
        public TestRecord_Eng eng { get; set; }
        //test record
        [BindProperty]
        public TestRecord_TestRecord testRecord { get; set; }
        //oil sample
        [BindProperty]
        public List<TestRecord_OilSample> oilSamples { get; set; } = new List<TestRecord_OilSample>();
        //oil service
        [BindProperty]
        public TestRecord_OilService oilService { get; set; }
        //health checks
        [BindProperty]
        public TestRecord_EngHealth healthCheck { get; set; }
        [BindProperty]
        public List<TestRecord_EngHealthCylData> cylData { get; set; } = new List<TestRecord_EngHealthCylData>();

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
                int oilId = context.Oil
					.Where(x => x.EngId == engId)
					.OrderByDescending(x => x.OilUpdated)
					.Single()
					.OilId;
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

				//fuel tank

                //health checks
				if (healthCheck.TestNo != 0)
				{
					EngHealth healthCheckEntity = TestRecord_Assign.HealthCheck(healthCheck, cylData, context);
					healthCheckEntity.TestRecordId = testRecordId;
					context.EngHealth.Add(healthCheckEntity);
					context.SaveChanges();
				}
                //oil service
                if (oilService.TestNo != null && oilService.TestNo != 0)	//oil test no is nullable int (int?) so can be null or 0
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
		//dropdowns
        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, i: componentNo);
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
		//table builder function
		public JsonResult OnPostBuildTable(string sortFilter, string column, string value, string editUpdate)
		{
			//testRecord specific --> get engId from engNumb for query
			column = "EngId";
			using (TestEngContext context = new TestEngContext())
			{
				value = context.Eng.Where(x => x.EngNumb == value).OrderByDescending(x => x.EngUpdated).Single().EngId.ToString();
			}
			//continue as normal
			var (html, display) = BuildTable.Build("TestRecord", editUpdate, sortFilter, column, value);
			return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
		}
	}
}