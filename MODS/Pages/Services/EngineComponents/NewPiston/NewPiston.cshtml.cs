using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Linq;
using MODS.Utils.FormTableUtils;
using MODS.Utils.SessionUtils;
using System;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;

namespace MODS.Pages.Services.EngineComponents.NewPiston
{
    public class NewPistonModel : PageModel
    {
        [BindProperty]
        public Piston uPiston { get; set; }
        [BindProperty]
        public PistonType uPistonType { get; set; }
        [BindProperty]
        public Manufacturer uManufacturer { get; set; }
        [BindProperty]
        public PistonMeas uPistonMeas { get; set; }
        [BindProperty]
        public string PistonMeasCheck { get; set; }

		public (string, bool) LoadPiston()
		{
			ClearSession.Form("newPiston");
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			bool pistonMeasCheck = false;
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						var pistonType = context.PistonType.Where(x => x.PistonTypeId == formId).Include(x => x.Manufacturer).Single();
						EngineComponentSession.PistonType(pistonType);
					}
					else if (formType == "edt")
					{
						var piston = context.Piston.Where(x => x.PistonId == formId).Include(x => x.PistonType).Include(x => x.PistonType.Manufacturer)
							.Single();
						var pistonMeas = context.PistonMeas.Where(x => x.PistonId == formId).SingleOrDefault();
						EngineComponentSession.Piston(piston);
						if (pistonMeas != null)
						{
							EngineComponentSession.PistonMeas(pistonMeas);
							pistonMeasCheck = true;
						}
					}
				}
			}
			return (formType, pistonMeasCheck);
		}
        public void SavePiston()
        {
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			using (var context = new TestEngContext())
            {
				if (formType == "new" || formType == "upd")
				{
					var PistonTypeQuery = context.PistonType
					.Where(x => x.PistonPartNo == uPistonType.PistonPartNo)
					.Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
					.SingleOrDefault();
					if (PistonTypeQuery != null)
					{
						uPiston.PistonTypeId = PistonTypeQuery.PistonTypeId;
					}
					else
					{
						uPistonType.ManufacturerId =
							context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
						uPiston.PistonType = uPistonType;
					}
					context.Piston.Add(uPiston);
					//piston meas
					if (PistonMeasCheck == "yes")
					{
						uPistonMeas.PistonId = uPiston.PistonId;
						context.PistonMeas.Add(uPistonMeas);
					}
				}
				else
				{
					var existingPiston = context.Piston.Where(x => x.PistonId == formId).Single();
					int manufacturerId = context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
					existingPiston.PistonTypeId = context.PistonType
						.Where(x => x.ManufacturerId == manufacturerId)
						.Where(x => x.PistonPartNo == uPistonType.PistonPartNo)
						.Single().PistonTypeId;
					existingPiston.PistonSn = uPiston.PistonSn;
					var existingPistonMeas = context.PistonMeas.Where(x => x.PistonId == formId).SingleOrDefault();
					if (PistonMeasCheck == "yes")
					{
						if (existingPistonMeas != null)
						{
							existingPistonMeas.ButtGap = uPistonMeas.ButtGap;
							existingPistonMeas.CreviceVol = uPistonMeas.CreviceVol;
							existingPistonMeas.RingGap = uPistonMeas.RingGap;
							existingPistonMeas.CylVol = uPistonMeas.CylVol;
							existingPistonMeas.CylNum = uPistonMeas.CylNum;
						}
						else
						{
							uPistonMeas.PistonId = formId;
							context.PistonMeas.Add(uPistonMeas);
						}
					}
				}
                context.SaveChanges();
            }
        }
        public string PistonDropDown(string target)
        {
            return FormInputs.DropDowns(target);
        }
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
				HttpContext.Session.SetString(FormSubmitSessionNames.serviceType, "Eng. Config.");
                HttpContext.Session.SetString(FormSubmitSessionNames.formName, "New Piston Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.valueType, "Piston Serial No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value, uPiston.PistonSn);
                HttpContext.Session.SetString(FormSubmitSessionNames.menuButton, "/Services/EngineComponents/EngineComponents_MainMenu");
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