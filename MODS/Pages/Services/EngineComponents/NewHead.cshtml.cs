using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MODS.Pages.Services.EngineComponents
{
	public class NewHeadModel : PageModel
    {
		[BindProperty]
		public Head uHead { get; set; }
		[BindProperty]
		public HeadType uHeadType { get; set; }
		[BindProperty]
		public Manufacturer uManufacturer { get; set; }
		[BindProperty]
		public HeadMeas uHeadMeas { get; set; }
		[BindProperty]
		public string HeadMeasCheck { get; set; }
		[BindProperty]
		[Range(1, 12, ErrorMessage = "1 \u2264 Cylinder Number \u2264 12")]
		public int CylNo { get; set; }
		[BindProperty]
		public List<CylVol> CylVols { get; set; } = new List<CylVol>();

		public class CylVol //internal class for internal data type
		{
			[Required(ErrorMessage = "Cylinder Volume Required!")]
			[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
			public decimal Vol { get; set; }
		}

		public void SaveHead()
        {
			//save head and headmeas if applicable (null check)
			using (var context = new TestEngContext())
			{
				var headTypeQuery = context.HeadType
					.Where(x => x.Manufacturer.Manufacturer1 == uManufacturer.Manufacturer1)
					.Where(x => x.HeadPartNo == uHeadType.HeadPartNo)
					.SingleOrDefault();
				if (headTypeQuery != null)
				{
					uHead.HeadTypeId = headTypeQuery.HeadTypeId;
				}
				else
				{
					uHead.HeadType = uHeadType;
					uHead.HeadType.ManufacturerId =
						context.Manufacturer.Where(x => x.Manufacturer1 == uManufacturer.Manufacturer1).Single().ManufacturerId;
				}
				//save head
				context.Head.Add(uHead);
				//check if headMeas data exists --> assign data and save it
				if (HeadMeasCheck ==  "yes")
				{
					for (int i = 0; i < CylVols.Count; i++)
					{
						uHeadMeas.GetType().GetProperty("ChamberVol" + (i + 1)).SetValue(uHeadMeas, CylVols[i].Vol);
					}
					uHeadMeas.HeadId = uHead.HeadId;
					context.HeadMeas.Add(uHeadMeas);
				}
				context.SaveChanges();

			}
        }
		public string HeadDropDown(string target)
		{
			FormInputs fi = new FormInputs();
			return fi.DropDowns(target);
		}
		public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
		{
			FormInputs fi = new FormInputs();
			return fi.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
		}
		public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data to sql db
                SaveHead();
                //session
                HttpContext.Session.SetString("submit_service", "Eng. Comp.");
                HttpContext.Session.SetString("submit_name", "New Head Form");
                HttpContext.Session.SetString("submit_heading", "Head Serial No:");
                HttpContext.Session.SetString("submit_title", uHead.HeadSn);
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