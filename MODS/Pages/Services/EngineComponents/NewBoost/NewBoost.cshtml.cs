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

namespace MODS.Pages.Services.EngineComponents.NewBoost
{
    public class NewBoostModel : PageModel
    {
        [BindProperty]
        public Turbo uTurbo { get; set; }
        [BindProperty]
        public TurbType uTurbType { get; set; }
        [BindProperty]
        public BoostingType uBoostingType { get; set; }
        [BindProperty]
        public Manufacturer uManufacturer { get; set; }

        public string LoadTurbo()
        {
            //clear session
            ClearSession.Form("newBoost");
            //use url data to determine which turbo/turbtype to load
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);
            if (formType != "new")
            {
                using (TestEngContext context = new TestEngContext())
                {
                    if (formType == "upd")
                    {
                        var turbType = context.TurbType.Where(x => x.TurbTypeId == formId).Include(x => x.BoostingType).Include(x => x.Manufacturer)
                            .Single();
                        EngineComponentSession.TurbType(turbType);
                    }
                    else if (formType == "edt")
                    {
                        var turbo = context.Turbo.Where(x => x.TurbId == formId).Include(x => x.TurbType).Include(x => x.TurbType.BoostingType)
                            .Include(x => x.TurbType.Manufacturer).Single();
                        EngineComponentSession.Turbo(turbo);
                    }
                }
            }
            return formType;
        }
        public void SaveTurbo()
        {
            //url data
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);

            uTurbo.TurbType = new TurbType();
            using (var context = new TestEngContext())
            {
                if (formType == "new" || formType == "upd")
                {
                    //check if turbType already exists --> get id if it does, else use data from form to insert new turbType
                    var turbTypeQuery = context.TurbType
                        .Where(x => x.BoostingType.BoostingType1 == uBoostingType.BoostingType1)
                        .Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
                        .Where(x => x.CustomerPn == uTurbType.CustomerPn)
                        .SingleOrDefault();
                    if (turbTypeQuery != null)
                    {
                        uTurbo.TurbTypeId = turbTypeQuery.TurbTypeId;
                    }
                    else
                    {
                        uTurbo.TurbType = uTurbType;
                        uTurbo.TurbType.BoostingTypeId =
                            context.BoostingType.Where(x => x.BoostingType1 == uBoostingType.BoostingType1).Single().BoostingTypeId;
                        uTurbo.TurbType.ManufacturerId =
                            context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
                    }
                    //save
                    context.Turbo.Add(uTurbo);
                }
                else if (formType == "edt")
                {
                    //edit existing turbo
                    var existingTurbo = context.Turbo.Where(x => x.TurbId == formId).Single();
                    int boostingTypeId = context.BoostingType.Where(x => x.BoostingType1 == uBoostingType.BoostingType1).Single().BoostingTypeId;
                    int manufacturerId = context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
                    existingTurbo.TurbTypeId = context.TurbType
                        .Where(x => x.BoostingTypeId == boostingTypeId)
                        .Where(x => x.ManufacturerId == manufacturerId)
                        .Where(x => x.CustomerPn == uTurbType.CustomerPn)
                        .Single().TurbTypeId;
                    existingTurbo.TurbSn = uTurbo.TurbSn;
                }
                context.SaveChanges();
            }
        }
        public string TurboDropDown(string target)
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
                //save data to db
                SaveTurbo();
                //clear session
                ClearSession.Form("newBoost");
                //redirect to form submission page
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Boost Unit Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Boost Unit Type:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Customer Part No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, uBoostingType.BoostingType1);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, uTurbType.CustomerPn);
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
}