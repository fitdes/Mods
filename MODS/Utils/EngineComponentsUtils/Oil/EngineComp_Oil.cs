using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Oil
{
	public class EngineComp_Oil
	{
		[Required(ErrorMessage = "Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Oil Range Required!")]
		public string Range { get; set; }
		[Required(ErrorMessage = "Oil Grade Required!")]
		public string Grade { get; set; }
		public IFormFile DataSheet { get; set; }
	}
}