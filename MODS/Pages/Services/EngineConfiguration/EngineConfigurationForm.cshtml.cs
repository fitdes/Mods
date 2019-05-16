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
		//[Required(ErrorMessage = "Cam MOP Required!")]
		//[RegularExpression(@"/^\d+\.\d{1}$/", ErrorMessage = "1 Decimal Place Required")]
		public List<MOP> newCamMop { get; set; } = new List<MOP>();
		//head
		//injector
		//piston

		//bind form data to server-side properties --> "FormData" class must be defined for every page
		[BindProperty]
        public HeadCount Head_Count { get; set; }
        [BindProperty]
        public List<HeadData> Head_Data { get; set; } = new List<HeadData>();
        [BindProperty]
        public List<PistonData> Piston_Data { get; set; } = new List<PistonData>(); //no Piston_Count class required --> always same as cylinder no
        [BindProperty]
        public InjConfigData Injector_ConfigData { get; set; }
        [BindProperty]
        public List<InjData> Injector_Data { get; set; } = new List<InjData>();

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
				if (formType != "new")
				{
					//get loaded data for comparison and compare values
					bool engCheck = false, oilCheck = false, coolantCheck = false, turbCheck = false, camCheck = false, headCheck = false,
						injCheck = false, pistonCheck = false;
					//eng
					var eng = engId != 0 ? context.Eng.Where(x => x.EngId == engId).Single() : null;
					(engCheck, newEng) = ECFCompare.CompareEng(eng, newEng, newProjectCode, newEngLocationType, newEngType, context);
					//oil
					var oil = oilId != 0 ? context.Oil.Where(x => x.OilId == oilId).Include(x => x.OilType).Single() : null;
					(oilCheck, newOil) = ECFCompare.CompareOil(oil, newOil, newOilType, context);
					//coolant
					var coolant = coolantId != 0 ? context.Coolant.Where(x => x.CoolantId == coolantId).Include(x => x.CoolantType).Single() : null;
					(coolantCheck, newCoolant) = ECFCompare.CompareCoolant(coolant, newCoolant, newCoolantType, context);
					//turbo
					List<Turbo> turbList = new List<Turbo>();
					TurbConfig turbConfig = new TurbConfig(), newTurbConfig = new TurbConfig();
					(turbList, turbConfig) = ECFGetComponents.GetTurbos(turbConfigId, context);
					(turbCheck, newTurbConfig, newTurb) = ECFCompare.CompareTurbo(turbConfig, turbList, newTurb, newTurbType, newBoostingType, 
						newTurbManufacturer, newTurbLocation, context);
					//cam
					List<Cam> camList = new List<Cam>();
					CamConfig camConfig = new CamConfig(), newCamConfig = new CamConfig();
					(camList, camConfig) = ECFGetComponents.GetCams(camConfigId, context);
					(camCheck, newCamConfig, newCam) = ECFCompare.CompareCam(camConfig, camList, newCam, newCamType, newCamLocation, newCamMop, context);
					//head
					List<Head> headList = new List<Head>();
					HeadConfig headConfig = new HeadConfig(), newHeadConfig = new HeadConfig();
					(headList, headConfig) = ECFGetComponents.GetHeads(headConfigId, context);
					//inj
					List<Inj> injList = new List<Inj>();
					InjConfig injConfig = new InjConfig(), newInjConfig = new InjConfig();
					(injList, injConfig) = ECFGetComponents.GetInjs(injConfigId, context);
					//piston
					List<Piston> pistonList = new List<Piston>();
					PistonConfig pistonConfig = new PistonConfig(), newPistonConfig = new PistonConfig();
					(pistonList, pistonConfig) = ECFGetComponents.GetPistons(pistonConfigId, context);
				}
				//insert new records or update existing records based on comparison (or all new if new engine)
			}

            /*
            //now build the query
            string eng = null;
            string oil = null;
            string clt = null;
            string turb = null;
            string turbNull = null; //for updating/editing turbConfig entries to have no turbo data in them
            string cam = null;
            string head = null;
            string inj = null;
            string pist = null;

            string query = null;

            switch (formType)
            {
                case "edt": //use update queries if correcting errors ("edit")
                    eng = engUpdate;
                    oil = oilUpdate;
                    clt = cltUpdate;
                    turb = turbUpdate;
                    turbNull = turbUpdateNull;
                    cam = camUpdate;
                    head = headUpdate;
                    inj = injUpdate;
                    pist = pistUpdate;
                    break;
                default:    //else insert new entries ("new"/"update")
                    eng = engInsert;
                    oil = oilInsert;
                    clt = cltInsert;
                    turb = turbInsert;
                    turbNull = turbInsertNull;
                    cam = camInsert;
                    head = headInsert;
                    inj = injInsert;
                    pist = pistInsert;
                    break;
            }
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
                HttpContext.Session.SetString("submit_title", newEng.EngNumb + "/" /*+ uEngProjectCode*/);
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
    public class HeadCount
    {
        public int Count { get; set; }
    }
    public class HeadData
    {
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
    public class InjConfigData
    {
        public string Type { get; set; }
        public int PerCylinder { get; set; }
    }
    public class InjData
    {
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
    public class PistonData
    {
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
}