using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;
using System.Linq;
using MODS.Utils.FormTableUtils;

namespace MODS.Pages.Services.EngineComponents.Piston
{
    public class NewPistonModel : PageModel
    {
        [BindProperty]
        public Utils.TestEngDb.Piston uPiston { get; set; }
        [BindProperty]
        public PistonType uPistonType { get; set; }
        [BindProperty]
        public Manufacturer uManufacturer { get; set; }
        [BindProperty]
        public PistonMeas uPistonMeas { get; set; }
        [BindProperty]
        public string PistonMeasCheck { get; set; }

        public void SavePiston()
        {
            using (var context = new TestEngContext())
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
                //session
                HttpContext.Session.SetString("submit_service", "Eng. Config.");
                HttpContext.Session.SetString("submit_name", "New Piston Form");
                HttpContext.Session.SetString("submit_heading", "Piston Serial No:");
                HttpContext.Session.SetString("submit_title", uPiston.PistonSn);
                HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");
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