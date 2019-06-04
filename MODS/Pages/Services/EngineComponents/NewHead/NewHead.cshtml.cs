using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using MODS.Utils.FormTableUtils;
using MODS.Utils.SessionUtils;
using System;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;

namespace MODS.Pages.Services.EngineComponents.NewHead
{
	public class NewHeadModel : PageModel
    {
		[BindProperty]
		public Head uHead { get; set; }
		[BindProperty]
		public HeadType uHeadType { get; set; }
		[BindProperty]
		public Manufacturer uManufacturer { get; set; }
		[BindProperty]
		public HeadMeas uHeadMeas { get; set; }
		[BindProperty]
		public string HeadMeasCheck { get; set; }
		[BindProperty]
		[Range(1, 12, ErrorMessage = "1 \u2264 Cylinder Number \u2264 12")]
		public int CylNo { get; set; }
		[BindProperty]
		public List<CylVol> CylVols { get; set; } = new List<CylVol>();

		public class CylVol //internal class for internal data type
		{
			[Required(ErrorMessage = "Cylinder Volume Required!")]
			[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
			public decimal? Vol { get; set; }
		}

		public (string, int) LoadHead()
		{
			ClearSession.Form("newHead");
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			int cylNo = 0;
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						var headType = context.HeadType.Where(x => x.HeadTypeId == formId).Include(x => x.Manufacturer).Single();
						EngineComponentSession.HeadType(headType);
					}
					else if (formType == "edt")
					{
						var head = context.Head.Where(x => x.HeadId == formId).Include(x => x.HeadType).Include(x => x.HeadType.Manufacturer).Single();
						var headMeas = context.HeadMeas.Where(x => x.HeadId == formId).SingleOrDefault();
						EngineComponentSession.Head(head);
						if (headMeas != null)
							cylNo = EngineComponentSession.HeadMeas(headMeas);
					}
				}
			}
			return (formType, cylNo);
		}
		public void SaveHead()
        {
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);
			//save head and headmeas if applicable (null check)
			using (var context = new TestEngContext())
			{
				if (formType == "new" || formType == "upd")
				{
					var headTypeQuery = context.HeadType
					.Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
					.Where(x => x.HeadPartNo == uHeadType.HeadPartNo)
					.SingleOrDefault();
					if (headTypeQuery != null)
					{
						uHead.HeadTypeId = headTypeQuery.HeadTypeId;
					}
					else
					{
						uHead.HeadType = uHeadType;
						uHead.HeadType.ManufacturerId =
							context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
					}
					//save head
					context.Head.Add(uHead);
					//check if headMeas data exists --> assign data and save it
					if (HeadMeasCheck == "yes")
					{
						for (int i = 0; i < CylVols.Count; i++)
						{
							uHeadMeas.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(uHeadMeas, CylVols[i].Vol);
						}
						uHeadMeas.HeadId = uHead.HeadId;
						context.HeadMeas.Add(uHeadMeas);
					}
				}
				else
				{
					var existingHead = context.Head.Where(x => x.HeadId == formId).Single();
					int manufacturerId = context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
					existingHead.HeadTypeId = context.HeadType
						.Where(x => x.ManufacturerId == manufacturerId)
						.Where(x => x.HeadPartNo == uHeadType.HeadPartNo)
						.Single().HeadTypeId;
					existingHead.HeadSn = uHead.HeadSn;
					var existingHeadMeas = context.HeadMeas.Where(x => x.HeadId == formId).SingleOrDefault();
					if (HeadMeasCheck == "yes")
					{
						if (existingHeadMeas != null)
						{
							for (int i = 0; i < 12; i++)
							{
								if (i < CylVols.Count)
									existingHeadMeas.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(existingHeadMeas, CylVols[i].Vol);
								else
									existingHeadMeas.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(existingHeadMeas, null);
							}
						}
						else
						{
							uHeadMeas.HeadId = formId;
							context.HeadMeas.Add(uHeadMeas);
						}
					}
				}
				context.SaveChanges();

			}
        }
		public string HeadDropDown(string target)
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
                SaveHead();
				//clear session
				ClearSession.Form("newHead");
				//session
				HttpContext.Session.SetString(FormSubmitSessionNames.serviceType, "Eng. Comp.");
                HttpContext.Session.SetString(FormSubmitSessionNames.formName, "New Head Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.valueType, "Head Serial No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value, uHead.HeadSn);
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