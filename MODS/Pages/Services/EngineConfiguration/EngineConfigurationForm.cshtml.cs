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
using MODS.Utils.EngineConfigurationUtils.DataTypes;

namespace MODS.Pages.Services.EngineConfiguration
{
    public class EngineConfigurationFormModel : PageModel
    {
        //bind form data --> use classes, not db entities, to allow more control over model binding (no need to edit/extend entities)
        //engine
		[BindProperty]
		public EngineConfig_Eng newEng { get; set; }
        //oil
        [BindProperty]
        public EngineConfig_Oil newOil { get; set; }
        //coolant
        [BindProperty]
        public EngineConfig_Coolant newCoolant { get; set; }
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
            //clear session variables first to avoid incorrect values being loaded into form
            ClearSession.Form("engineConfig");

            //use page url to determine form type (new engine "new", update "upd" or correct "edt") and engine id
            string formType = RouteData.Values["text"].ToString();
            int formEngId = Convert.ToInt32(RouteData.Values["id"]);

            //initialize variables for return
            int turbNo = 0, pistonNo = 0, injNo = 0, headNo = 0, camNo = 0;

			//load data if updating or correcting existing engine config
            if (formType != "new")
            {
                using (var context = new TestEngContext())
                {
					//get existing engine config data and store in session

                    //eng
                    var eng = context.Eng.Where(x => x.EngId == formEngId)
						.Include(x => x.LocationType)	//make sure to include child entities in query
						.Include(x => x.Project)
						.Include(x => x.EngType)
                        .Single();
                    EngineConfig_Load.Eng(eng);

                    //oil
                    var oil = context.Oil.Where(x => x.EngId == formEngId)
						.Include(x => x.OilType)
						.OrderByDescending(x => x.OilUpdated)
						.FirstOrDefault();
					if (oil != null)
                        EngineConfig_Load.Oil(oil);

                    //coolant
                    var coolant = context.Coolant.Where(x => x.EngId == formEngId)
                        .Include(x => x.CoolantType)
						.OrderByDescending(x => x.CoolantAdded)
						.FirstOrDefault();
					if (coolant != null)
                        EngineConfig_Load.Coolant(coolant);

                    //turbo
                    var turbConfig = context.TurbConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.TurbConfigUpdated)
						.FirstOrDefault();
                    if (turbConfig != null)
                        turbNo = EngineConfig_Load.Turbo(turbConfig);

                    //cam
                    var camConfig = context.CamConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.CamConfigUpdated)
						.FirstOrDefault();
                    if (camConfig != null)
                        camNo = EngineConfig_Load.Cam(camConfig);

                    //head
                    var headConfig = context.HeadConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.HeadConfigUpdated)
						.FirstOrDefault();
                    if (headConfig != null)
                        headNo = EngineConfig_Load.Head(headConfig);

                    //inj
                    var injConfig = context.InjConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.InjConfigUpdated)
						.FirstOrDefault();
                    if (injConfig != null)
                        injNo = EngineConfig_Load.Inj(injConfig);

                    //piston
                    var pistonConfig = context.PistonConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.PistonConfigUpdated)
						.FirstOrDefault();
                    if (pistonConfig != null)
                        pistonNo = EngineConfig_Load.Piston(pistonConfig);
                }
                //update
            }
            return (turbNo, camNo, headNo, injNo, pistonNo);
        }
        //save data to sql db
        public void SaveData()
        {
            //get page data
            string formType = RouteData.Values["text"].ToString();
            int engineId = Convert.ToInt32(RouteData.Values["id"]);

            //get component id's from session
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
                //assign values entered by user to entities, then compare entity values against values at load
				//	--> determines whether to edit exisitng entities, create new ones, or do nothing

                //eng
                var (engChanged, engEntity) = EngineConfig_Compare.CompareEng(engId, newEng, context);

                //oil
                var (oilChanged, oilEntity) = EngineConfig_Compare.CompareOil(oilId, newOil, context);

                //coolant
                var (coolantChanged, newCoolant) = EngineConfig_Compare.CompareCoolant(coolantId, newCoolant, newCoolantType, context);

                //turbo
                var (turbList, turbConfig) = EngineConfig_LoadComponents.GetTurbos(turbConfigId, context);
                var (turbChanged, newTurbConfig, newTurb) = EngineConfig_Compare.CompareTurbo(turbConfig, turbList, newTurb, newTurbType, newBoostingType,
                    newTurbManufacturer, newTurbLocation, context);
                //cam
                var (camList, camConfig) = EngineConfig_LoadComponents.GetCams(camConfigId, context);
                var (camChanged, newCamConfig, newCam) = EngineConfig_Compare.CompareCam(camConfig, camList, newCam, newCamType, newCamLocation, newCamMop, context);
                //head
                var (headList, headConfig) = EngineConfig_LoadComponents.GetHeads(headConfigId, context);
                var (headChanged, newHeadConfig, newHead) = EngineConfig_Compare.CompareHead(headConfig, headList, newHead, newHeadType, newHeadManufacturer,
                    newHeadLocation, context);
                //inj
                var (injList, injConfig) = EngineConfig_LoadComponents.GetInjs(injConfigId, context);
                var (injChanged, newInjConfig, newInj) = EngineConfig_Compare.CompareInj(injConfig, injList, newInj, newInjType, newInjManufacturer, newInjLocation,
                    context);
                //piston
                var (pistonList, pistonConfig) = EngineConfig_LoadComponents.GetPistons(pistonConfigId, context);
                var (pistonChanged, newPistonConfig, newPiston) = EngineConfig_Compare.ComparePiston(pistonConfig, pistonList, newPiston, newPistonType,
                    newPistonManufacturer, newPistonLocation, context);
                //insert new records or update existing records based on comparison
                if (formType == "new")
                {
                    //check if engine number exists --> if yes, switch formtype to edit
                    EngineConfig_DBAccess.Insert(formType, engEntity, oilEntity, newCoolant, newTurbConfig, newTurb, newCamConfig, newHeadConfig, newInjConfig,
                        newPistonConfig, context);
                }
                else if (formType == "upd")
                {
                    if (engChanged)
                        engId = EngineConfig_DBAccess.InsertEng(engEntity, context); //change engId if required
                    if (oilChanged)
                        EngineConfig_DBAccess.InsertOil(engId, oilEntity, context);
                    if (!coolantChanged)
                        EngineConfig_DBAccess.InsertCoolant(engId, newCoolant, context);
                    if (camChanged)
                        EngineConfig_DBAccess.InsertCam(engId, newCamConfig, context);
                    if (headChanged)
                        EngineConfig_DBAccess.InsertHead(engId, newHeadConfig, context);
                    if (injChanged)
                        EngineConfig_DBAccess.InsertInj(engId, newInjConfig, context);
                    if (pistonChanged)
                        EngineConfig_DBAccess.InsertPiston(engId, newPistonConfig, context);
                    if (turbChanged)
                        EngineConfig_DBAccess.InsertTurbo(engId, newTurbConfig, turbList, newTurb, formType, context);
                }
                else //ie if formType == "edt"
                {
                    if (engChanged)
                        EngineConfig_DBAccess.UpdateEng(engId, engEntity, context);
                    if (oilChanged)
                        EngineConfig_DBAccess.UpdateOil(oilId, oilEntity, context);
                    if (coolantChanged)
                        EngineConfig_DBAccess.UpdateCoolant(coolantId, newCoolant, context);
                    if (camChanged)
                        EngineConfig_DBAccess.UpdateCam(camConfigId, newCamConfig, context);
                    if (headChanged)
                        EngineConfig_DBAccess.UpdateHead(headConfigId, newHeadConfig, context);
                    if (injChanged)
                        EngineConfig_DBAccess.UpdateInj(injConfigId, newInjConfig, context);
                    if (pistonChanged)
                        EngineConfig_DBAccess.UpdatePiston(pistonConfigId, newPistonConfig, context);
                    if (turbChanged)
                        EngineConfig_DBAccess.UpdateTurbo(turbConfigId, newTurbConfig, context, newTurb);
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
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, newEng.ProjectCode);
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