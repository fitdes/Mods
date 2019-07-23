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
        public List<EngineConfig_Turbo> newTurb { get; set; } = new List<EngineConfig_Turbo>();
        //cam
        [BindProperty]
        public List<EngineConfig_Cam> newCam { get; set; } = new List<EngineConfig_Cam>();
        //head
        [BindProperty]
        public List<EngineConfig_Head> newHead { get; set; } = new List<EngineConfig_Head>();
        //injector
        [BindProperty]
        public List<EngineConfig_Inj> newInj { get; set; } = new List<EngineConfig_Inj>();
        [BindProperty]
        [Required(ErrorMessage = "Injector Type Required!")]
        public string newInjType { get; set; }
        //piston
        [BindProperty]
        public List<EngineConfig_Piston> newPiston { get; set; } = new List<EngineConfig_Piston>();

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
						.Include(x => x.LocationType)	//make sure to include child entities in query (.Include(x => x.ChildEntity))
						.Include(x => x.Project)
						.Include(x => x.EngType)
						.OrderByDescending(x => x.EngUpdated)
						.FirstOrDefault();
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
                var (coolantChanged, coolantEntity) = EngineConfig_Compare.CompareCoolant(coolantId, newCoolant, context);

                //turbo
                var (turbChanged, turbConfigEntity) = EngineConfig_Compare.CompareTurbo(turbConfigId, newTurb, context);

                //cam
                var (camChanged, camConfigEntity) = EngineConfig_Compare.CompareCam(camConfigId, newCam, context);

                //head
                var (headChanged, headConfigEntity) = EngineConfig_Compare.CompareHead(headConfigId, newHead, context);

                //inj
                var (injChanged, injConfigEntity) = EngineConfig_Compare.CompareInj(injConfigId, newInj, newInjType, context);

                //piston
                var (pistonChanged, pistonConfigEntity) = EngineConfig_Compare.ComparePiston(pistonConfigId, newPiston, context);

                //insert new records or update existing records based on comparison
                if (formType == "new")
                {
					//if new engine --> insert new records for engine and all associated components
					engId = EngineConfig_DBAccess.InsertEng(engEntity, context);  //get engine id and use to link other components
					EngineConfig_DBAccess.InsertOil(engId, oilEntity, context);
					EngineConfig_DBAccess.InsertCoolant(engId, coolantEntity, context);
					EngineConfig_DBAccess.InsertTurbo(engId, turbConfigEntity, context);
					EngineConfig_DBAccess.InsertCam(engId, camConfigEntity, context);
					EngineConfig_DBAccess.InsertHead(engId, headConfigEntity, context);
					EngineConfig_DBAccess.InsertInj(engId, injConfigEntity, context);
					EngineConfig_DBAccess.InsertPiston(engId, pistonConfigEntity, context);
				}
                else if (formType == "upd")
                {
					//if updating engine
                    if (engChanged)
					{
						//if engine itself has changed --> create new engine entity, then component entities with new engine id
						engId = EngineConfig_DBAccess.InsertEng(engEntity, context);
						EngineConfig_DBAccess.InsertOil(engId, oilEntity, context);
						EngineConfig_DBAccess.InsertCoolant(engId, coolantEntity, context);
						EngineConfig_DBAccess.InsertTurbo(engId, turbConfigEntity, context);
						EngineConfig_DBAccess.InsertCam(engId, camConfigEntity, context);
						EngineConfig_DBAccess.InsertHead(engId, headConfigEntity, context);
						EngineConfig_DBAccess.InsertInj(engId, injConfigEntity, context);
						EngineConfig_DBAccess.InsertPiston(engId, pistonConfigEntity, context);
					}
					else
					{
						//otherwise change individual components as required
						if (oilChanged)
							EngineConfig_DBAccess.InsertOil(engId, oilEntity, context);
						if (coolantChanged)
							EngineConfig_DBAccess.InsertCoolant(engId, coolantEntity, context);
						if (camChanged)
							EngineConfig_DBAccess.InsertCam(engId, camConfigEntity, context);
						if (headChanged)
							EngineConfig_DBAccess.InsertHead(engId, headConfigEntity, context);
						if (injChanged)
							EngineConfig_DBAccess.InsertInj(engId, injConfigEntity, context);
						if (pistonChanged)
							EngineConfig_DBAccess.InsertPiston(engId, pistonConfigEntity, context);
						if (turbChanged)
							EngineConfig_DBAccess.InsertTurbo(engId, turbConfigEntity, context);
					}
                }
                else
                {
					//if editing/correcting errors --> make changes to existing entities
                    if (engChanged)
                        EngineConfig_DBAccess.UpdateEng(engId, engEntity, context);
                    if (oilChanged)
                        EngineConfig_DBAccess.UpdateOil(oilId, oilEntity, context);
                    if (coolantChanged)
                        EngineConfig_DBAccess.UpdateCoolant(coolantId, coolantEntity, context);
                    if (camChanged)
                        EngineConfig_DBAccess.UpdateCam(camConfigId, camConfigEntity, context);
                    if (headChanged)
                        EngineConfig_DBAccess.UpdateHead(headConfigId, headConfigEntity, context);
                    if (injChanged)
                        EngineConfig_DBAccess.UpdateInj(injConfigId, injConfigEntity, context);
                    if (pistonChanged)
                        EngineConfig_DBAccess.UpdatePiston(pistonConfigId, pistonConfigEntity, context);
                    if (turbChanged)
                        EngineConfig_DBAccess.UpdateTurbo(turbConfigId, turbConfigEntity, context);
                }
            }
        }
		//function to make dropdowns (the ones which don't depend on any other values) work --> call function which retrieves dropdown options
        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, i: componentNo);
        }
        //function to update dropdown box options/autofill values based on chosen value of previous dropdown --> called using js ajax request
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
		//function to open component creation sub-forms in a new tab
        public JsonResult OnPostAJAXSubForm(string type)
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
                //add values to session storage for "FormSubmit" success page
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Engine Configuration Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Engine Number:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Project Code:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, newEng.EngNumb);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, newEng.ProjectCode);
                //redirect to success page
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
}