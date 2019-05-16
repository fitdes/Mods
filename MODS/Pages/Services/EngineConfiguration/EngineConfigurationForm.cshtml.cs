using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using MODS.Tools;
using MODS.TestEngDbModels;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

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
                    var eng = context.Eng.Where(x => x.EngId == formEngId)
                        .Include(x => x.LocationType)
                        .Include(x => x.Project)
                        .Include(x => x.EngType)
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
			int engId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_engineId"));
			int oilId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_oilId"));
			int coolantId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_coolantId"));
			int turbConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_turbConfigId"));
			int camConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_camConfigId"));
			int headConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_headConfigId"));
			int injConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_injConfigId"));
			int pistonConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_pistonConfigId"));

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
				var eng = engId != 0 ? context.Eng.Where(x => x.EngId == engId).Single() : new Eng();
				(engCheck, newEng) = ECFCompare.CompareEng(eng, newEng, newProjectCode, newEngLocationType, newEngType, context);
				//oil
				var oil = oilId != 0 ? context.Oil.Where(x => x.OilId == oilId).Include(x => x.OilType).Single() : new Oil();
				(oilCheck, newOil) = ECFCompare.CompareOil(oil, newOil, newOilType, context);
				//coolant
				var coolant = coolantId != 0 ? context.Coolant.Where(x => x.CoolantId == coolantId).Include(x => x.CoolantType).Single() : new Coolant();
				(coolantCheck, newCoolant) = ECFCompare.CompareCoolant(coolant, newCoolant, newCoolantType, context);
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
				if (formType == "new" || formType ==  "upd")
				{
					context.Eng.Add(newEng);
					newOil.EngId = newEng.EngId;
					context.Oil.Add(newOil);
					newCoolant.EngId = newEng.EngId;
					context.Coolant.Add(newCoolant);
					newCamConfig.EngId = newEng.EngId;
					context.CamConfig.Add(newCamConfig);
					newHeadConfig.EngId = newEng.EngId;
					context.HeadConfig.Add(newHeadConfig);
					newInjConfig.EngId = newEng.EngId;
					context.InjConfig.Add(newInjConfig);
					newPistonConfig.EngId = newEng.EngId;
					context.PistonConfig.Add(newPistonConfig);
					if (newTurb.Count > 0)
					{
						newTurbConfig.EngId = newEng.EngId;
						context.TurbConfig.Add(newTurbConfig);
					}
					context.SaveChanges();
				}
				else //ie if formType == "edt"
				{
					//check all entries and update as required (replace wholesale)
					//set date updated to current date
					string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
					if (!engCheck)
					{
						newEng.EngId = engId;
						newEng.EngEdited = now;
						var editEng = context.Eng.Where(x => x.EngId == engId).Single();
						context.Entry(editEng).CurrentValues.SetValues(newEng);
						context.SaveChanges();
						//individual properties --> function
					}
					//if (oilCheck)
					//{
					//	var editOil = context.Oil.Where(x => x.OilId == oilId).Single();
					//	editOil = newOil;
					//}
					//else
					//{
					//	if (turbList.Count > 0)
					//	{
					//		newTurbConfig.TurbId1 = 31;
					//		newTurbConfig.TurbLoc1 = "Null Placeholder"
					//	}
					//}
				}
				//functions after
			}

            /*
            if (engDataChanged) //if engine data has changed
            {
                query = eng + oil + clt;
            }
            if (turbDataChanged)    //if turbo data has changed
            {
                if (turbRemoved)    //if turbos have been removed
                {
                    query += turbNull;
                }
                else
                {
                    if (turbListLoad.Count != 0)    //if engine previously had turbos
                    {
                        query += turb;  //insert new or update existing turbConfig based on form type
                    }
                    else
                    {
                        query += turbInsert;    //if it didn't --> need to insert new turbConfig irrespective of form type
                    }
                }
            }
            else
            {
                if (valueLists[1].Count != 0 && formType == "upd" && engDataChanged)
                {
                    query += turb;  //if "update" and turbos alraeady existed but haven't changed --> create a new turbConfig to match new engId (if new engId is created as engine data has changed) containing old data
                }
            }
            if (camDataChanged || (formType == "upd" && engDataChanged))
            {
                query += cam;   //create new camConfig either if cam data has changed, or if updating engine (always have cam data --> new config to match engId)
            }
            if (headDataChanged || (formType == "upd" && engDataChanged))
            {
                query += head;
            }
            if (injDataChanged || (formType == "upd" && engDataChanged))
            {
                query += inj;
            }
            if (pistDataChanged || (formType == "upd" && engDataChanged))
            {
                query += pist;
            }
			*/
        }
        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, componentNo: componentNo);
        }
        //function to update dropdown box options based on chosen value of previous dropdown --> called using js ajax request
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public JsonResult OnPostAJAXRedirect(string type)
        {
            HttpContext.Session.SetBoolean("newComponent_subForm", true);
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
                HttpContext.Session.SetString("submit_service", "Eng. Config.");
                HttpContext.Session.SetString("submit_name", "Engine Configuration Form");
                HttpContext.Session.SetString("submit_heading", "Engine Number/Project:");
                HttpContext.Session.SetString("submit_title", newEng.EngNumb + "/" + newProjectCode);
				HttpContext.Session.SetString("submit_menu", "/Services/EngineConfiguration/EngineConfiguration_MainMenu");
                //redirect
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
        public IActionResult OnPostBack()
        {
            //clear session variables
            ClearSession.Form("engineConfig");
            //redirect back to menu
            return new RedirectToPageResult("/Services/EngineConfiguration/EngineConfiguration_EnterMenu");
        }
    }
}