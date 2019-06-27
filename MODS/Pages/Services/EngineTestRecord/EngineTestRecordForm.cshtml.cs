using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.FormTableUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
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
		public string engineerFullName { get; set; }
		//oil sample
		[BindProperty]
		[Required]
		public string technicianOilSample { get; set; }
		[BindProperty]
		public List<string> oilSampleDummy { get; set; } = new List<string>();
		//oil service
		[BindProperty]
		[Required]
		public string technicianOilService { get; set; }
		[BindProperty]
		public string oilServiceDummy { get; set; }
		//health checks
		[BindProperty]
		public EngHealth healthCheck { get; set; }
		[BindProperty]
		[Required]
		public int healthCheckTestNo { get; set; }
		[BindProperty]
		public List<CylData> cylinders { get; set; } = new List<CylData>();

		public void SaveData()
		{
			//set project etc. from strings
			//assign cylinder data values for health checks
			//save data to relevant tables (if not null) --> test record first, get id, then save others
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