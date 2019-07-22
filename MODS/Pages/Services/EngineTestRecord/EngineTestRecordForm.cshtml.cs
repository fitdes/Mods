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
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MODS.Pages.Services.EngineTestRecord
{
    public class EngineTestRecordFormModel : PageModel
    {
        //project/engine selection
        [BindProperty]
        [Required]
        public string projectCode { get; set; }
        [BindProperty]
        [Required]
        public string engNumb { get; set; }
        [BindProperty]
        [Required]
        public string engType { get; set; }
        [BindProperty]
        [Required]
        public string cylNum { get; set; }
        //test record
        [BindProperty]
        public TestRecord testRecord { get; set; }
        [BindProperty]
        [Required]
        public string testRecordEngineer { get; set; }
		[BindProperty]
		public TankType testRecordTankType { get; set; }
        //oil sample
        [BindProperty]
        public List<OilMeas> oilMeas { get; set; } = new List<OilMeas>();
        [BindProperty]
        public string oilMeasTechnician { get; set; }
        //oil service
        [BindProperty]
        public Oil oilService { get; set; }
        [BindProperty]
        public string oilServiceTechnician { get; set; }
        //health checks
        [BindProperty]
        public EngHealth healthCheck { get; set; }
        [BindProperty]
        public List<CylData> cylinders { get; set; } = new List<CylData>();

        public void SaveData()
        {
            using (TestEngContext context = new TestEngContext())
            {
				//get eng id and oil id based on engine number
				int engId = context.Eng.Where(x => x.EngNumb == engNumb).OrderByDescending(x => x.EngUpdated).FirstOrDefault().EngId;
                int oilId = context.Oil.Where(x => x.EngId == engId).OrderByDescending(x => x.OilUpdated).Single().OilId;
                //save data to relevant tables (if relevant)
                //test record
                testRecord = EngineTestRecord_Assign.TestRecordEmployee(testRecord, testRecordEngineer, context);
                testRecord.EngId = engId;
                context.TestRecord.Add(testRecord);
                context.SaveChanges();
                int testRecordId = testRecord.TestRecordId; //need to save changes first, then get id, otherwise it messes up

				//fuel tank

                //health checks
				if (healthCheck.EngHealthTestNo != 0)
				{
					healthCheck = EngineTestRecord_Assign.HealthCheckCylinderData(healthCheck, cylinders, context);
					healthCheck.TestRecordId = testRecordId;
					context.EngHealth.Add(healthCheck);
					context.SaveChanges();
				}
                //oil service
                if (oilService.OilTestNo != null && oilService.OilTestNo != 0)	//oil test no is nullable int (int?) so can be used for this check
                {
					oilService.TestRecordId = testRecordId;
                    oilService.OilCellHours = testRecord.CellHours;
                    EngineTestRecord_Assign.OilService(oilService, oilId, oilServiceTechnician, context);
                    context.SaveChanges();
                }
                //oil sample/meas
                if (oilMeas.Count > 0)
                {
                    oilMeas = EngineTestRecord_Assign.OilMeasEmployee(oilMeas, oilMeasTechnician, context);
                    foreach (OilMeas o in oilMeas)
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
        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, i: componentNo);
        }
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public JsonResult OnPostAJAXRedirect(string type)
        {
			//use a cookie here (instead of a session var) as cookies are accessible across all tabs in the browser and session vars aren't
            Response.Cookies.Append("subFormCookie", "true");
            return new JsonResult("Success!");
        }
        public JsonResult OnPostEngineConfigurationForm(string formEngNum)
        {
            //use engine no to get engine id for form
            using (TestEngContext context = new TestEngContext())
            {
                var engId = context.Eng.Where(x => x.EngNumb == formEngNum).Single().EngId;
                //return to browser for redirect
                return new JsonResult(engId);
            }
        }
        public JsonResult OnPostOilData(string formEngNum)
        {
            using (TestEngContext context = new TestEngContext())
            {
                var oilType = context.Oil.Where(x => x.Eng.EngNumb == formEngNum).OrderByDescending(x => x.OilUpdated).SingleOrDefault()
                    .OilType;
                List<string> returnList = new List<string> { oilType.OilManufacturer, oilType.OilRange, oilType.OilGrade };
                return new JsonResult(JsonConvert.SerializeObject(returnList));
            }
        }
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
				//clear form new session var
                //save data
                SaveData();
                //session variables for form submission page
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Engine Test Record Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Engine Number:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Project Code:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, engNumb);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, projectCode);
                //redirect
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
		//table builder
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
    public class CylData
    {
        [Required]
        [RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
        public decimal? CompPress { get; set; }
        [Required]
        [RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
        public decimal? Leakage { get; set; }
        [Required]
        public string PlugCond { get; set; }
        [Required]
        [RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
        public decimal? PlugFitTorque { get; set; }
        [RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
        public decimal? PlugGap { get; set; }
    }
}