using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Linq;
using MODS.Utils.SessionUtils;
using System;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.EngineComponentsUtils.Piston;

namespace MODS.Pages.Services.EngineComponents.NewPiston
{
    public class NewPistonModel : PageModel
    {
        [BindProperty]
        public EngineComp_Piston piston { get; set; }
		[BindProperty]
		public EngineComp_PistonMeas pistonMeas { get; set; }
        [BindProperty]
        public string pistonMeasCheck { get; set; }

		public (string, bool) LoadPiston()
		{
			//clear session
			ClearSession.Form("newPiston");

			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//init return values
			bool pistonMeasCheck = false;

			//load data
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						//new sn with existing pn --> load pistonType only
						var pistonType = context.PistonType
							.Where(x => x.PistonTypeId == formId)
							.Include(x => x.Manufacturer)
							.Single();
						//store data in session
						EngineComp_PistonSession.PistonType(pistonType);
					}
					else if (formType == "edt")
					{
						//load piston and pistonMeas
						var piston = context.Piston
							.Where(x => x.PistonId == formId)
							.Include(x => x.PistonType)
							.Include(x => x.PistonType.Manufacturer)
							.Single();
						var pistonMeas = context.PistonMeas
							.Where(x => x.PistonId == formId)
							.SingleOrDefault();
						//store data in session
						EngineComp_PistonSession.Piston(piston);
						if (pistonMeas != null)
						{
							//store data in session
							EngineComp_PistonSession.PistonMeas(pistonMeas);
							pistonMeasCheck = true;
						}
					}
				}
			}
			return (formType, pistonMeasCheck);
		}
        public void SavePiston()
        {
			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//save data
			using (var context = new TestEngContext())
            {
				if (formType == "new" || formType == "upd")
				{
					//init new piston and assign form values
					var pistonEntity = new Piston
					{
						PistonSn = piston.SerialNo
					};

					//check if pistonType already exists
					var PistonTypeQuery = context.PistonType
						.Where(x => x.PistonPartNo == piston.PartNo 
							&& x.Manufacturer.Manufacturer1 == piston.Manufacturer)
						.SingleOrDefault();
					if (PistonTypeQuery != null)
					{
						//if pistonType exists, assign id only
						pistonEntity.PistonTypeId = PistonTypeQuery.PistonTypeId;
					}
					else
					{
						//else init new pistonType and assign values from form
						pistonEntity.PistonType = new PistonType
						{
							ManufacturerId = context.Manufacturer
								.Where(x => x.Manufacturer1 == piston.Manufacturer)
								.Single()
								.ManufacturerId,
							PistonPartNo = piston.PartNo,
							PistonTypeDesc = piston.Description
						};
					}
					//add piston to db
					context.Piston.Add(pistonEntity);

					//piston meas
					if (pistonMeasCheck == "yes")
					{
						//init new pistonMeas entity and assign values
						var pistonMeasEntity = new PistonMeas
						{
							PistonId = pistonEntity.PistonId,   //note - need to add piston to db before using its id
							CreviceVol = pistonMeas.CreviceVol,
							ButtGap = pistonMeas.ButtGap,
							CylVol = pistonMeas.CylVol,
							RingGap = pistonMeas.RingGap,
							CylNum = pistonMeas.CylNum
						};
						//add to db
						context.PistonMeas.Add(pistonMeasEntity);
					}
				}
				else
				{
					//get existing piston and assign new values to it
					//query from db
					var existingPiston = context.Piston
						.Where(x => x.PistonId == formId)
						.Single();
					//assign new values
					int manufacturerId = context.Manufacturer
						.Where(x => x.Manufacturer1 == piston.Manufacturer)
						.Single()
						.ManufacturerId;
					existingPiston.PistonTypeId = context.PistonType
						.Where(x => x.ManufacturerId == manufacturerId 
							&& x.PistonPartNo == piston.PartNo)
						.Single().PistonTypeId;
					existingPiston.PistonSn = piston.SerialNo;
					//piston meas
					var existingPistonMeas = context.PistonMeas
						.Where(x => x.PistonId == formId)
						.SingleOrDefault();
					if (pistonMeasCheck == "yes")
					{
						if (existingPistonMeas != null)
						{
							//if piston meas exists
							existingPistonMeas.ButtGap = pistonMeas.ButtGap;
							existingPistonMeas.CreviceVol = pistonMeas.CreviceVol;
							existingPistonMeas.RingGap = pistonMeas.RingGap;
							existingPistonMeas.CylVol = pistonMeas.CylVol;
							existingPistonMeas.CylNum = pistonMeas.CylNum;
						}
						else
						{
							//else init new
							var pistonMeasEntity = new PistonMeas
							{
								PistonId = existingPiston.PistonId,
								CreviceVol = pistonMeas.CreviceVol,
								ButtGap = pistonMeas.ButtGap,
								CylVol = pistonMeas.CylVol,
								RingGap = pistonMeas.RingGap,
								CylNum = pistonMeas.CylNum
							};
							//add to db
							context.PistonMeas.Add(pistonMeasEntity);
						}
					}
				}
				//save db
                context.SaveChanges();
            }
        }
		//dropdowns
        public string PistonDropDown(string target)
        {
            return FormInputs.DropDowns(target);
        }
		//conditional dropdowns and autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data to sql db
                SavePiston();
				//clear session
				ClearSession.Form("newPiston");
				//session
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Piston Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Part No/Serial No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, piston.PartNo + "/" + piston.SerialNo);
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