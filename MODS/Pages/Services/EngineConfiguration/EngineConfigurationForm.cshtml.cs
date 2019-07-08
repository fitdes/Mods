using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using MODS.Utils.TestEngDb;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineConfigurationUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.FormUtils;

namespace MODS.Pages.Services.EngineConfiguration
{
    public class EngineConfigurationFormModel : PageModel
    {
        //bind form data to server-side using ef entities
        //engine
        [BindProperty]
        public Eng newEng { get; set; }
        [BindProperty]
        public LocationType newEngLocationType { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "Project Code Required!")]
        public string newProjectCode { get; set; }
        [BindProperty]
        public EngType newEngType { get; set; }
        //oil
        [BindProperty]
        public Oil newOil { get; set; }
        [BindProperty]
        public OilType newOilType { get; set; }
        //coolant
        [BindProperty]
        public Coolant newCoolant { get; set; }
        [BindProperty]
        public CoolantType newCoolantType { get; set; }
        //turbo
        [BindProperty]
        public List<Turbo> newTurb { get; set; } = new List<Turbo>();
        [BindProperty]
        public List<TurbType> newTurbType { get; set; } = new List<TurbType>();
        [BindProperty]
        public List<BoostingType> newBoostingType { get; set; } = new List<BoostingType>();
        [BindProperty]
        public List<Manufacturer> newTurbManufacturer { get; set; } = new List<Manufacturer>();
        [BindProperty]
        [Required(ErrorMessage = "Turbo Location Required!")]
        public List<string> newTurbLocation { get; set; } = new List<string>();
        //cam
        [BindProperty]
        public List<Cam> newCam { get; set; } = new List<Cam>();
        [BindProperty]
        public List<CamType> newCamType { get; set; } = new List<CamType>();
        [BindProperty]
        [Required(ErrorMessage = "Cam Location Required!")]
        public List<string> newCamLocation { get; set; } = new List<string>();
        [BindProperty]
        public List<MOP> newCamMop { get; set; } = new List<MOP>();
        //head
        [BindProperty]
        public List<Head> newHead { get; set; } = new List<Head>();
        [BindProperty]
        public List<HeadType> newHeadType { get; set; } = new List<HeadType>();
        [BindProperty]
        public List<Manufacturer> newHeadManufacturer { get; set; } = new List<Manufacturer>();
        [BindProperty]
        [Required(ErrorMessage = "Head Location Required!")]
        public List<string> newHeadLocation { get; set; } = new List<string>();
        //injector
        [BindProperty]
        public List<Inj> newInj { get; set; } = new List<Inj>();
        [BindProperty]
        public List<InjType> newInjType { get; set; } = new List<InjType>();
        [BindProperty]
        public List<Manufacturer> newInjManufacturer { get; set; } = new List<Manufacturer>();
        [BindProperty]
        [Required(ErrorMessage = "Inj Location Required!")]
        public List<string> newInjLocation { get; set; } = new List<string>();
        [BindProperty]
        [Required(ErrorMessage = "Inj Type Required!")]
        public string newInjTypeString { get; set; }
        //piston
        [BindProperty]
        public List<Piston> newPiston { get; set; } = new List<Piston>();
        [BindProperty]
        public List<PistonType> newPistonType { get; set; } = new List<PistonType>();
        [BindProperty]
        public List<Manufacturer> newPistonManufacturer { get; set; } = new List<Manufacturer>();
        [BindProperty]
        [Required(ErrorMessage = "Piston Location Required!")]
        public List<string> newPistonLocation { get; set; } = new List<string>();

        //load data from sql db
        public (int turbNo, int camNo, int headNo, int injNo, int pistNo) LoadData()
        {
            //clear session variables first to avoid previous values being loaded into form
            ClearSession.Form("engineConfig");
            //use page url to determine form type and unique engine id
            string formType = RouteData.Values["text"].ToString();
            int formEngId = Convert.ToInt32(RouteData.Values["id"]);
            //initialize variables for return
            int turbNo = 0, pistonNo = 0, injNo = 0, headNo = 0, camNo = 0;
            List<Turbo> turbList = new List<Turbo>();
            List<Piston> pistonList = new List<Piston>();
            List<Inj> injList = new List<Inj>();
            List<Head> headList = new List<Head>();
            List<Cam> camList = new List<Cam>();
            if (formType != "new")  //exit if form is new --> no data to load
            {
                using (var context = new TestEngContext())
                {
                    //engine data
                    var eng = context.Eng.Where(x => x.EngId == formEngId).Include(x => x.LocationType).Include(x => x.Project).Include(x => x.EngType)
                        .Single();
                    ECFSession.Eng(eng);	//store values to display on form, and id for comparison later
                    //oil data
                    var oil = context.Oil.Where(x => x.EngId == formEngId)
                        .Include(x => x.OilType).SingleOrDefault();
                    if (oil != null)
                        ECFSession.Oil(oil);
                    //coolant data
                    var coolant = context.Coolant.Where(x => x.EngId == formEngId)
                        .Include(x => x.CoolantType).SingleOrDefault();
                    if (coolant != null)
                        ECFSession.Coolant(coolant);
                    //turbo data
                    var turbConfig = context.TurbConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.TurbConfigUpdated).FirstOrDefault();
                    if (turbConfig != null)
                        (turbNo, turbList) = ECFSession.Turbo(turbConfig);
                    //camshaft data
                    var camConfig = context.CamConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.CamConfigUpdated).FirstOrDefault();
                    if (camConfig != null)
                        (camNo, camList) = ECFSession.Cam(camConfig);
                    //cylinder head data
                    var headConfig = context.HeadConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.HeadConfigUpdated).FirstOrDefault();
                    if (headConfig != null)
                        (headNo, headList) = ECFSession.Head(headConfig);
                    //injector data
                    var injConfig = context.InjConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.InjConfigUpdated).FirstOrDefault();
                    if (injConfig != null)
                        (injNo, injList) = ECFSession.Inj(injConfig);
                    //piston data
                    var pistonConfig = context.PistonConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.PistonConfigUpdated).FirstOrDefault();
                    if (pistonConfig != null)
                        (pistonNo, pistonList) = ECFSession.Piston(pistonConfig);
                }
                //update
            }
            return (turbNo, camNo, headNo, injNo, pistonNo);
        }
        //save data to sql db
        public void SaveData()
        {
            //page data
            string formType = RouteData.Values["text"].ToString();
            int engineId = Convert.ToInt32(RouteData.Values["id"]);

            //get id's from session then get data from db
            int engId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.engId));
            int oilId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.oilId));
            int coolantId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.coolantId));
            int turbConfigId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.turbConfigId));
            int camConfigId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.camConfigId));
            int headConfigId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.headConfigId));
            int injConfigId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.injConfigId));
            int pistonConfigId = Convert.ToInt32(HttpContext.Session.GetInt32(EngineConfigSessionNames.pistonConfigId));

            using (TestEngContext context = new TestEngContext())
            {
                bool engCheck = false, oilCheck = false, coolantCheck = false, turbCheck = false, camCheck = false, headCheck = false, injCheck = false,
                    pistonCheck = false;
                List<Turbo> turbList = new List<Turbo>();
                TurbConfig turbConfig = new TurbConfig(), newTurbConfig = new TurbConfig();
                List<Cam> camList = new List<Cam>();
                CamConfig camConfig = new CamConfig(), newCamConfig = new CamConfig();
                List<Head> headList = new List<Head>();
                HeadConfig headConfig = new HeadConfig(), newHeadConfig = new HeadConfig();
                List<Inj> injList = new List<Inj>();
                InjConfig injConfig = new InjConfig(), newInjConfig = new InjConfig();
                List<Piston> pistonList = new List<Piston>();
                PistonConfig pistonConfig = new PistonConfig(), newPistonConfig = new PistonConfig();

                //compare values
                //eng
                (engCheck, newEng) = ECFCompare.CompareEng(engId, newEng, newProjectCode, newEngLocationType, newEngType, context);
                //oil
                (oilCheck, newOil) = ECFCompare.CompareOil(oilId, newOil, newOilType, context);
                //coolant
                (coolantCheck, newCoolant) = ECFCompare.CompareCoolant(coolantId, newCoolant, newCoolantType, context);
                //turbo
                (turbList, turbConfig) = ECFGetComponents.GetTurbos(turbConfigId, context);
                (turbCheck, newTurbConfig, newTurb) = ECFCompare.CompareTurbo(turbConfig, turbList, newTurb, newTurbType, newBoostingType,
                    newTurbManufacturer, newTurbLocation, context);
                //cam
                (camList, camConfig) = ECFGetComponents.GetCams(camConfigId, context);
                (camCheck, newCamConfig, newCam) = ECFCompare.CompareCam(camConfig, camList, newCam, newCamType, newCamLocation, newCamMop, context);
                //head
                (headList, headConfig) = ECFGetComponents.GetHeads(headConfigId, context);
                (headCheck, newHeadConfig, newHead) = ECFCompare.CompareHead(headConfig, headList, newHead, newHeadType, newHeadManufacturer,
                    newHeadLocation, context);
                //inj
                (injList, injConfig) = ECFGetComponents.GetInjs(injConfigId, context);
                (injCheck, newInjConfig, newInj) = ECFCompare.CompareInj(injConfig, injList, newInj, newInjType, newInjManufacturer, newInjLocation,
                    context);
                //piston
                (pistonList, pistonConfig) = ECFGetComponents.GetPistons(pistonConfigId, context);
                (pistonCheck, newPistonConfig, newPiston) = ECFCompare.ComparePiston(pistonConfig, pistonList, newPiston, newPistonType,
                    newPistonManufacturer, newPistonLocation, context);
                //insert new records or update existing records based on comparison
                if (formType == "new")
                {
                    //check if engine number exists --> if yes, switch formtype to edit
                    ECFDbChange.Insert(formType, newEng, newOil, newCoolant, newTurbConfig, newTurb, newCamConfig, newHeadConfig, newInjConfig,
                        newPistonConfig, context);
                }
                else if (formType == "upd")
                {
                    if (!engCheck)
                        engId = ECFDbChange.InsertEng(newEng, context); //change engId if required
                    if (!oilCheck)
                        ECFDbChange.InsertOil(engId, newOil, context);
                    if (!coolantCheck)
                        ECFDbChange.InsertCoolant(engId, newCoolant, context);
                    if (!camCheck)
                        ECFDbChange.InsertCam(engId, newCamConfig, context);
                    if (!headCheck)
                        ECFDbChange.InsertHead(engId, newHeadConfig, context);
                    if (!injCheck)
                        ECFDbChange.InsertInj(engId, newInjConfig, context);
                    if (!pistonCheck)
                        ECFDbChange.InsertPiston(engId, newPistonConfig, context);
                    if (!turbCheck)
                        ECFDbChange.InsertTurbo(engId, newTurbConfig, turbList, newTurb, formType, context);
                }
                else //ie if formType == "edt"
                {
                    if (!engCheck)
                        ECFDbChange.UpdateEng(engId, newEng, context);
                    if (!oilCheck)
                        ECFDbChange.UpdateOil(oilId, newOil, context);
                    if (!coolantCheck)
                        ECFDbChange.UpdateCoolant(coolantId, newCoolant, context);
                    if (!camCheck)
                        ECFDbChange.UpdateCam(camConfigId, newCamConfig, context);
                    if (!headCheck)
                        ECFDbChange.UpdateHead(headConfigId, newHeadConfig, context);
                    if (!injCheck)
                        ECFDbChange.UpdateInj(injConfigId, newInjConfig, context);
                    if (!pistonCheck)
                        ECFDbChange.UpdatePiston(pistonConfigId, newPistonConfig, context);
                    if (!turbCheck)
                        ECFDbChange.UpdateTurbo(turbConfigId, newTurbConfig, context, newTurb);
                }
            }
        }
        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, i: componentNo);
        }
        //function to update dropdown box options based on chosen value of previous dropdown --> called using js ajax request
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public JsonResult OnPostAJAXRedirect(string type)
        {
            Response.Cookies.Append("subFormCookie", "true");
            return new JsonResult("Success!");
        }
        public IActionResult OnPostSubmit()
        {
            ECFInjType.InjType(newInjType, newInjTypeString, ModelState);
            if (ModelState.IsValid)
            {
                //save data to sql db
                SaveData();
                //clear all session variables for this form
                ClearSession.Form("engineConfig");
                //add values to session storage for "FormSubmit" success message
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Engine Configuration Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Engine Number:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Project Code:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, newEng.EngNumb);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, newProjectCode);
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