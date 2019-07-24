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
using MODS.Utils.EngineComponentsUtils.Inj;

namespace MODS.Pages.Services.EngineComponents.NewInjector
{
    public class NewInjectorModel : PageModel
    {
        [BindProperty]
        public EngineComp_Inj inj { get; set; }

        public (string, string, bool) LoadInjector()
        {
			//clear session
            ClearSession.Form("newInj");

			//url data
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);

			//init return values
            string injTypeString = null;
            bool injMeasCheck = false;

			//load data
            if (formType != "new")
            {
                using (TestEngContext context = new TestEngContext())
                {
                    if (formType == "upd")
                    {
						//if update --> creating new sn with existing pn, only load injType
                        var injType = context.InjType
							.Where(x => x.InjTypeId == formId)
							.Include(x => x.Manufacturer)
							.Single();
						//store data in session
                        EngineComponentSession.InjType(injType);
						//set return values
                        injTypeString = injType.InjType1;
                        if (injType.NozzelCnt != null)
                            injMeasCheck = true;
                    }
                    else if (formType == "edt")
                    {
						//else correct errors in existing inj --> load inj entity
                        var inj = context.Inj
							.Where(x => x.InjId == formId)
							.Include(x => x.InjType)
							.Include(x => x.InjType.Manufacturer)
                            .Single();
						//store in session
                        EngineComponentSession.Inj(inj);
						//return values
                        injTypeString = inj.InjType.InjType1;
                        if (inj.InjType.NozzelCnt != null)
                            injMeasCheck = true;
                    }
                }
            }
            return (formType, injTypeString, injMeasCheck);
        }
        public void SaveInjector()
        {
			//url data
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);

			//save data
            using (var context = new TestEngContext())
            {
                if (formType == "new" || formType == "upd")
                {
					//init new inj entity and assign values from form
					var injEntity = new Inj
					{
						InjSn = inj.SerialNo
					};
					//check to see if injType already exists
                    var injType = context.InjType
						.Where(x => x.InjType1 == inj.Type 
							&& x.InjPartNo == inj.PartNo 
							&& x.Manufacturer.Manufacturer1 == inj.Manufacturer)
						.SingleOrDefault();
                    if (injType != null)
                    {
						//if injType exists, assign id
                        injEntity.InjTypeId = injType.InjTypeId;
                    }
                    else
                    {
						//else init new injType and assign values
						injEntity.InjType = new InjType
						{
							InjType1 = inj.Type,
							ManufacturerId = context.Manufacturer
								.Where(x => x.Manufacturer1 == inj.Manufacturer)
								.Single()
								.ManufacturerId,
							InjPartNo = inj.PartNo,
							NozzelCnt = inj.NozzleCount,
							QStatRefPress = inj.QStatRefPress,
							MaxPress = inj.MaxPress
						};
                    }
					//add new inj to db
                    context.Inj.Add(injEntity);
                }
                else if (formType == "edt")
                {
					//correct errors in existing inj
					//load existing inj from db
                    var existingInj = context.Inj
						.Where(x => x.InjId == formId)
						.Single();
					//assign new values
                    int manufacturerId = context.Manufacturer
						.Where(x => x.Manufacturer1 == inj.Manufacturer)
						.Single()
						.ManufacturerId;
                    existingInj.InjTypeId = context.InjType
                        .Where(x => x.ManufacturerId == manufacturerId 
							&& x.InjType1 == inj.Type 
							&& x.InjPartNo == inj.PartNo)
                        .Single().InjTypeId;
                    existingInj.InjSn = inj.SerialNo;
                }
				//save db
                context.SaveChanges();
            }
        }
		//dropdowns
        public string InjectorDropDown(string target)
        {
            return FormInputs.DropDowns(target);
        }
		//conditional dropdowns and autofills
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data
                SaveInjector();
                //clear session
                ClearSession.Form("newInj");
                //session
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Injector Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Injector Type:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Part No/Serial No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, inj.Type);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, inj.PartNo + "/" + inj.SerialNo);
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