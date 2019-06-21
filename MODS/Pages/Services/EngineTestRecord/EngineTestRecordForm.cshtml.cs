using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.FormTableUtils;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.Services.EngineTestRecord
{
	public class EngineTestRecordFormModel : PageModel
    {
		//project/engine selection
		[BindProperty]
		public string projectCode { get; set; }
		[BindProperty]
		public string engNumb { get; set; }
		[BindProperty]
		public string engType { get; set; }
		[BindProperty]
		public string cylNum { get; set; }
		//checkboxes
		[BindProperty]
		public bool testRecordCheck { get; set; }
		[BindProperty]
		public bool oilSampleCheck { get; set; }
		[BindProperty]
		public bool oilServiceCheck { get; set; }
		[BindProperty]
		public bool healthChecksCheck { get; set; }
		//test record
		//oil sample
		//oil service
		//health checks

		public void SaveData()
		{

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
		public IActionResult OnPostSubmit()
		{
			if (ModelState.IsValid)
			{
				//save data
				SaveData();
				//session variables for form submission page
				//change titles based on what is submitted --> tick boxes
				HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Engine Test Record Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Engine Number:");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Project Code:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value1, "engNumb");	//change
				HttpContext.Session.SetString(FormSubmitSessionNames.value2, "projectCode");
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