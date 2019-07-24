using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using MODS.Utils.SessionUtils;
using System;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.EngineComponentsUtils.Head;
using System.ComponentModel.DataAnnotations;

namespace MODS.Pages.Services.EngineComponents.NewHead
{
	public class NewHeadModel : PageModel
    {
		[BindProperty]
		public EngineComp_Head head { get; set; }
		[BindProperty]
		public string headMeasCheck { get; set; }
		[BindProperty]
		[Range(1, 12, ErrorMessage = "Must Be Between 1 and 12!")]
		public int headMeasCylNo { get; set; }
		[BindProperty]
		public List<EngineComp_HeadCylVol> headMeadCylVols { get; set; } = new List<EngineComp_HeadCylVol>();

		public (string, int) LoadHead()
		{
			//clear session
			ClearSession.Form("newHead");

			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//init return values
			int cylNo = 0;

			//load data
			if (formType != "new")
			{
				using (TestEngContext context = new TestEngContext())
				{
					if (formType == "upd")
					{
						//new sn with existing pn --> headType only
						var headType = context.HeadType
							.Where(x => x.HeadTypeId == formId)
							.Include(x => x.Manufacturer)
							.Single();
						//store data in session
						EngineComp_HeadSession.HeadType(headType);
					}
					else if (formType == "edt")
					{
						//load head inc. headType and headMeas for editing
						var head = context.Head
							.Where(x => x.HeadId == formId)
							.Include(x => x.HeadType)
							.Include(x => x.HeadType.Manufacturer)
							.Single();
						var headMeas = context.HeadMeas
							.Where(x => x.HeadId == formId)
							.SingleOrDefault();
						//store in session
						EngineComp_HeadSession.Head(head);
						if (headMeas != null)
							//get cylNo from headMeas and store headMeas data in session
							cylNo = EngineComp_HeadSession.HeadMeas(headMeas);
					}
				}
			}
			return (formType, cylNo);
		}
		public void SaveHead()
        {
			//url data
			string formType = RouteData.Values["text"].ToString();
			int formId = Convert.ToInt32(RouteData.Values["id"]);

			//save data
			using (var context = new TestEngContext())
			{
				if (formType == "new" || formType == "upd")
				{
					//init new head entity and assign values
					var headEntity = new Head
					{
						HeadSn = head.SerialNo
					};

					//check if headType already exists
					var headType = context.HeadType
						.Where(x => x.Manufacturer.Manufacturer1 == head.Manufacturer
							&& x.HeadPartNo == head.PartNo)
						.SingleOrDefault();
					if (headType != null)
					{
						//if headType exists, assign id only
						headEntity.HeadTypeId = headType.HeadTypeId;
					}
					else
					{
						//else init new headType and assign values from form
						headEntity.HeadType = new HeadType
						{
							ManufacturerId = context.Manufacturer
								.Where(x => x.Manufacturer1 == head.Manufacturer)
								.Single()
								.ManufacturerId,
							HeadPartNo = head.PartNo,
							HeadTypeDesc = head.Description
						};
							
					}
					//add head to db
					context.Head.Add(headEntity);

					//if headMeas data has been input to form --> init and save new headMeas entity
					if (headMeasCheck == "yes")
					{
						var headMeasEntity = new HeadMeas
						{
							HeadId = headEntity.HeadId  //add head to db before using its id
						};
						for (int i = 0; i < headMeadCylVols.Count; i++)
						{
							headMeasEntity.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(headMeasEntity, headMeadCylVols[i].Volume);
						}
						//add headMeas to db
						context.HeadMeas.Add(headMeasEntity);
					}
				}
				else
				{
					//get existing head (and headType, headMeas) and assign new values from form
					//query from db
					var existingHead = context.Head
						.Where(x => x.HeadId == formId)
						.Single();
					//assign values
					int manufacturerId = context
						.Manufacturer.Where(x => x.Manufacturer1 == head.Manufacturer)
						.Single()
						.ManufacturerId;
					existingHead.HeadTypeId = context.HeadType
						.Where(x => x.ManufacturerId == manufacturerId 
							&& x.HeadPartNo == head.PartNo)
						.Single().HeadTypeId;
					existingHead.HeadSn = head.SerialNo;

					//headMeas
					var existingHeadMeas = context.HeadMeas
						.Where(x => x.HeadId == formId)
						.SingleOrDefault();
					if (headMeasCheck == "yes")
					{
						if (existingHeadMeas != null)
						{
							//if headMeas already exists, simply assign new values from form
							for (int i = 0; i < 12; i++)
							{
								if (i < headMeadCylVols.Count)
									existingHeadMeas.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(existingHeadMeas, headMeadCylVols[i].Volume);
								else
									existingHeadMeas.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(existingHeadMeas, null);
							}
						}
						else
						{
							var headMeasEntity = new HeadMeas
							{
								HeadId = existingHead.HeadId
							};
							for (int i = 0; i < headMeadCylVols.Count; i++)
							{
								headMeasEntity.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(headMeasEntity, headMeadCylVols[i].Volume);
							}
							context.HeadMeas.Add(headMeasEntity);
						}
					}
				}
				//save db
				context.SaveChanges();

			}
        }
		//dropdowns
		public string HeadDropDown(string target)
		{
			return FormInputs.DropDowns(target);
		}
		//conditional dropdowns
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
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Head Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Part No/Serial No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, head.PartNo + "/" + head.SerialNo);               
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