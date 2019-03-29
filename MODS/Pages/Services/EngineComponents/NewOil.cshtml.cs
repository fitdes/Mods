using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace MODS.Pages.Services.EngineComponents
{
    public class NewOilModel : PageModel
    {
		[BindProperty]
		public OilData Oil_Data { get; set; }

        public void OnPostSumbit()
        {

        }
    }
	public class OilData
	{
		[Required(ErrorMessage = "Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Oil Range Required!")]
		public string Range { get; set;}
		[Required(ErrorMessage = "Oil Grade Required!")]
		public string Grade { get; set; }
		//tools.file extensions
		public IFormFile Datasheet { get; set; }
	}
}