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

namespace MODS.Pages.Services.EngineComponents.NewInjector
{
    public class NewInjectorModel : PageModel
    {
        [BindProperty]
        public Inj uInj { get; set; }
        [BindProperty]
        public InjType uInjType { get; set; }
        [BindProperty]
        public Manufacturer uManufacturer { get; set; }

        public (string, string, bool) LoadInjector()
        {
            ClearSession.Form("newInj");
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);
            string injTypeString = null;
            bool injMeasCheck = false;
            if (formType != "new")
            {
                using (TestEngContext context = new TestEngContext())
                {
                    if (formType == "upd")
                    {
                        var injType = context.InjType.Where(x => x.InjTypeId == formId).Include(x => x.Manufacturer).Single();
                        EngineComponentSession.InjType(injType);
                        injTypeString = injType.InjType1;
                        if (injType.NozzelCnt != null)
                            injMeasCheck = true;
                    }
                    else if (formType == "edt")
                    {
                        var inj = context.Inj.Where(x => x.InjId == formId).Include(x => x.InjType).Include(x => x.InjType.Manufacturer)
                            .Single();
                        EngineComponentSession.Inj(inj);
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
            string formType = RouteData.Values["text"].ToString();
            int formId = Convert.ToInt32(RouteData.Values["id"]);

            using (var context = new TestEngContext())
            {
                if (formType == "new" || formType == "upd")
                {
                    var InjTypeQuery = context.InjType
                    .Where(x => x.InjType1 == uInjType.InjType1)
                    .Where(x => x.InjPartNo == uInjType.InjPartNo)
                    .Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
                    .SingleOrDefault();
                    if (InjTypeQuery != null)
                    {
                        uInj.InjTypeId = InjTypeQuery.InjTypeId;
                    }
                    else
                    {
                        uInjType.ManufacturerId =
                            context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
                        uInj.InjType = uInjType;
                    }
                    context.Inj.Add(uInj);
                }
                else if (formType == "edt")
                {
                    var existingInj = context.Inj.Where(x => x.InjId == formId).Single();
                    int manufacturerId = context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
                    existingInj.InjTypeId = context.InjType
                        .Where(x => x.ManufacturerId == manufacturerId)
                        .Where(x => x.InjType1 == uInjType.InjType1)
                        .Where(x => x.InjPartNo == uInjType.InjPartNo)
                        .Single().InjTypeId;
                    existingInj.InjSn = uInj.InjSn;
                }
                context.SaveChanges();
            }
        }
        public string InjectorDropDown(string target)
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
                //save data
                SaveInjector();
                //clear session
                ClearSession.Form("newInj");
                //session
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New Injector Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Injector Type:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Part No/Serial No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, uInjType.InjType1);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, uInjType.InjPartNo + "/" + uInj.InjSn);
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