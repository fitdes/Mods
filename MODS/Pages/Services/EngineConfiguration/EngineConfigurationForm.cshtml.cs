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
using MODS.Utils.SessionUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.EngineConfigurationUtils.Cam;
using MODS.Utils.EngineConfigurationUtils.Eng;
using MODS.Utils.EngineConfigurationUtils.Oil;
using MODS.Utils.EngineConfigurationUtils.Coolant;
using MODS.Utils.EngineConfigurationUtils.Turbo;
using MODS.Utils.EngineConfigurationUtils.Head;
using MODS.Utils.EngineConfigurationUtils.Inj;
using MODS.Utils.EngineConfigurationUtils.Piston;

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
					EngineConfig_LoadEng.Load(eng);

                    //oil
                    var oil = context.Oil.Where(x => x.EngId == formEngId)
						.Include(x => x.OilType)
						.OrderByDescending(x => x.OilUpdated)
						.FirstOrDefault();
					if (oil != null)
                        EngineConfig_LoadOil.Load(oil);

                    //coolant
                    var coolant = context.Coolant.Where(x => x.EngId == formEngId)
                        .Include(x => x.CoolantType)
						.OrderByDescending(x => x.CoolantUpdated)
						.FirstOrDefault();
					if (coolant != null)
                        EngineConfig_LoadCoolant.Load(coolant);

                    //turbo
                    var turbConfig = context.TurbConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.TurbConfigUpdated)
						.FirstOrDefault();
                    if (turbConfig != null)
                        turbNo = EngineConfig_LoadTurbo.Load(turbConfig);

                    //cam
                    var camConfig = context.CamConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.CamConfigUpdated)
						.FirstOrDefault();
                    if (camConfig != null)
                        camNo = EngineConfig_LoadCam.Load(camConfig);

                    //head
                    var headConfig = context.HeadConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.HeadConfigUpdated)
						.FirstOrDefault();
                    if (headConfig != null)
                        headNo = EngineConfig_LoadHead.Load(headConfig);

                    //inj
                    var injConfig = context.InjConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.InjConfigUpdated)
						.FirstOrDefault();
                    if (injConfig != null)
                        injNo = EngineConfig_LoadInj.Load(injConfig);

                    //piston
                    var pistonConfig = context.PistonConfig.Where(x => x.EngId == formEngId)
						.OrderByDescending(x => x.PistonConfigUpdated)
						.FirstOrDefault();
                    if (pistonConfig != null)
                        pistonNo = EngineConfig_LoadPiston.Load(pistonConfig);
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
            int engId = Convert.ToInt32(RouteData.Values["id"]);

            //get component id's from session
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
                var (engChanged, engEntity) = EngineConfig_CompareEng.Compare(engId, newEng, context);

                //oil
                var (oilChanged, oilEntity) = EngineConfig_CompareOil.Compare(oilId, newOil, context);

                //coolant
                var (coolantChanged, coolantEntity) = EngineConfig_CompareCoolant.Compare(coolantId, newCoolant, context);

                //turbo
                var (turbChanged, turbConfigEntity) = EngineConfig_CompareTurbo.Compare(turbConfigId, newTurb, context);

                //cam
                var (camChanged, camConfigEntity) = EngineConfig_CompareCam.Compare(camConfigId, newCam, context);

                //head
                var (headChanged, headConfigEntity) = EngineConfig_CompareHead.Compare(headConfigId, newHead, context);

                //inj
                var (injChanged, injConfigEntity) = EngineConfig_CompareInj.Compare(injConfigId, newInj, newInjType, context);

                //piston
                var (pistonChanged, pistonConfigEntity) = EngineConfig_ComparePiston.Compare(pistonConfigId, newPiston, context);

                //insert new records or update existing records based on comparison
                if (formType == "new")
                {
					//if new engine --> insert new records for engine and all associated components
					engId = EngineConfig_SaveEng.Insert(engEntity, context);  //get engine id and use to link other components
					EngineConfig_SaveOil.Insert(engId, oilEntity, context);
					EngineConfig_SaveCoolant.Insert(engId, coolantEntity, context);
					EngineConfig_SaveTurbo.Insert(engId, turbConfigEntity, context);
					EngineConfig_SaveCam.Insert(engId, camConfigEntity, context);
					EngineConfig_SaveHead.Insert(engId, headConfigEntity, context);
					EngineConfig_SaveInj.Insert(engId, injConfigEntity, context);
					EngineConfig_SavePiston.Insert(engId, pistonConfigEntity, context);
				}
                else if (formType == "upd")
                {
					//if updating engine
                    if (engChanged)
					{
						//if engine itself has changed --> create new engine entity, then component entities with new engine id
						engId = EngineConfig_SaveEng.Insert(engEntity, context);
						EngineConfig_SaveOil.Insert(engId, oilEntity, context);
						EngineConfig_SaveCoolant.Insert(engId, coolantEntity, context);
						EngineConfig_SaveTurbo.Insert(engId, turbConfigEntity, context);
						EngineConfig_SaveCam.Insert(engId, camConfigEntity, context);
						EngineConfig_SaveHead.Insert(engId, headConfigEntity, context);
						EngineConfig_SaveInj.Insert(engId, injConfigEntity, context);
						EngineConfig_SavePiston.Insert(engId, pistonConfigEntity, context);
					}
					else
					{
						//otherwise change individual components as required
						if (oilChanged)
							EngineConfig_SaveOil.Insert(engId, oilEntity, context);
						if (coolantChanged)
							EngineConfig_SaveCoolant.Insert(engId, coolantEntity, context);
						if (camChanged)
							EngineConfig_SaveCam.Insert(engId, camConfigEntity, context);
						if (headChanged)
							EngineConfig_SaveHead.Insert(engId, headConfigEntity, context);
						if (injChanged)
							EngineConfig_SaveInj.Insert(engId, injConfigEntity, context);
						if (pistonChanged)
							EngineConfig_SavePiston.Insert(engId, pistonConfigEntity, context);
						if (turbChanged)
							EngineConfig_SaveTurbo.Insert(engId, turbConfigEntity, context);
					}
                }
                else
                {
					//if editing/correcting errors --> make changes to existing entities
                    if (engChanged)
                        EngineConfig_SaveEng.Update(engId, engEntity, context);
                    if (oilChanged)
                        EngineConfig_SaveOil.Update(oilId, oilEntity, context);
                    if (coolantChanged)
                        EngineConfig_SaveCoolant.Update(coolantId, coolantEntity, context);
                    if (camChanged)
                        EngineConfig_SaveCam.Update(camConfigId, camConfigEntity, context);
                    if (headChanged)
                        EngineConfig_SaveHead.Update(headConfigId, headConfigEntity, context);
                    if (injChanged)
                        EngineConfig_SaveInj.Update(injConfigId, injConfigEntity, context);
                    if (pistonChanged)
                        EngineConfig_SavePiston.Update(pistonConfigId, pistonConfigEntity, context);
                    if (turbChanged)
                        EngineConfig_SaveTurbo.Update(turbConfigId, turbConfigEntity, context);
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