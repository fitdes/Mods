using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineComponentsUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.EngineComponentsUtils.Turbo;

namespace MODS.Pages.Services.EngineComponents.NewBoost
{
    public class NewBoostModel : PageModel
    {
        [BindProperty]
        public TestRecord_Turbo turbo { get; set; }

        public string LoadTurbo()
        {
            //clear session
            ClearSession.Form("newBoost");

            //use url data to determine which turbo/turbtype to load
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);

			//load data
            if (formType != "new")
            {
                using (TestEngContext context = new TestEngContext())
                {
                    if (formType == "upd")
                    {
						//if update --> create new sn with existing turbo type, therefore only load turbType
                        var turbType = context.TurbType
							.Where(x => x.TurbTypeId == formId)
							.Include(x => x.BoostingType)
							.Include(x => x.Manufacturer)
                            .Single();
						//store data in session
                        EngineComponentSession.TurbType(turbType);
                    }
                    else if (formType == "edt")
                    {
						//correct errors in existing turbo, therefore load entire turbo entity
                        var turbo = context.Turbo.Where(x => x.TurbId == formId)
							.Include(x => x.TurbType)
							.Include(x => x.TurbType.BoostingType)
                            .Include(x => x.TurbType.Manufacturer)
							.Single();
						//store data in session
                        EngineComponentSession.Turbo(turbo);
                    }
                }
            }
            return formType;
        }
        public void SaveTurbo()
        {
            //get url data
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);

			//save data
			using (var context = new TestEngContext())
            {
                if (formType == "new" || formType == "upd")
                {
					//init new turbo and assign form values
					var turboEntity = new Turbo
					{
						TurbSn = turbo.SerialNo,
					};

					//check if turbType already exists --> query using values from form
					var turbType = context.TurbType
                        .Where(x => x.BoostingType.BoostingType1 == turbo.BoostingType
							&& x.Manufacturer.Manufacturer1 == turbo.Manufacturer
							&& x.CustomerPn == turbo.CustomerPartNo)
                        .SingleOrDefault();
                    if (turbType != null)
                    {
						//if turbType already exists --> use id
                        turboEntity.TurbTypeId = turbType.TurbTypeId;
					}
                    else
                    {
						//otherwise assign form values to new turbType
						turboEntity.TurbType = new TurbType
						{
							CustomerPn = turbo.CustomerPartNo,
							ManufacturerPn = turbo.ManufacturerPartNo,
							BoostingTypeId = context.BoostingType
								.Where(x => x.BoostingType1 == turbo.BoostingType)
								.Single()
								.BoostingTypeId,
							ManufacturerId = context.Manufacturer
								.Where(x => x.Manufacturer1 == turbo.Manufacturer)
								.Single()
								.ManufacturerId
						};
					}
                    //add new turbo to db
                    context.Turbo.Add(turboEntity);
                }
                else if (formType == "edt")
                {
                    //edit existing turbo
					//get from db
                    var existingTurbo = context.Turbo
						.Where(x => x.TurbId == formId)
						.Single();
					//assign new values
                    int boostingTypeId = context.BoostingType
						.Where(x => x.BoostingType1 == turbo.BoostingType)
						.Single()
						.BoostingTypeId;
                    int manufacturerId = context.Manufacturer
						.Where(x => x.Manufacturer1 == turbo.Manufacturer)
						.Single()
						.ManufacturerId;
                    existingTurbo.TurbTypeId = context.TurbType
                        .Where(x => x.BoostingTypeId == boostingTypeId)
                        .Where(x => x.ManufacturerId == manufacturerId)
                        .Where(x => x.CustomerPn == turbo.CustomerPartNo)
                        .Single()
						.TurbTypeId;
                    existingTurbo.TurbSn = turbo.SerialNo;
                }
				//save db
                context.SaveChanges();
            }
        }
		//dropdowns
        public string TurboDropDown(string target)
        {
            return FormInputs.DropDowns(target);
        }
		//conditional dropdowns/autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data to db
                SaveTurbo();
                //clear session
                ClearSession.Form("newBoost");
                //redirect to form submission page
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Boost Unit Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Boost Unit Type:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Customer Part No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, turbo.BoostingType);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, turbo.CustomerPartNo);
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
}