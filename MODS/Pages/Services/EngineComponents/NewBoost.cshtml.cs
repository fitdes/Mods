using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using MODS.Tools;
using System.Linq;
using MODS.Utils.FormTableUtils;

namespace MODS.Pages.Services.EngineComponents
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

        public void SaveTurbo()
        {
            uTurbo.TurbType = new TurbType();
            using (var context = new TestEngContext())
            {
                //check if turbType already exists --> get id if it does, else use data from form to insert new turbType
                var turbTypeQuery = context.TurbType
                    .Where(x => x.BoostingType.BoostingType1 == uBoostingType.BoostingType1)
                    .Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
                    .Where(x => x.ManufacturerPn == uTurbType.ManufacturerPn)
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
                //redirect to form submission page
                HttpContext.Session.SetString("submit_service", "Eng. Config.");
                HttpContext.Session.SetString("submit_name", "New Boost Unit Form");
                HttpContext.Session.SetString("submit_heading", "Boost Unit Type/Customer Part No:");
                HttpContext.Session.SetString("submit_title", uBoostingType.BoostingType1 + "/" + uTurbType.CustomerPn);
                HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
}