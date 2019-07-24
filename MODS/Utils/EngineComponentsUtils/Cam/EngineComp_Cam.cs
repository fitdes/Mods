using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Cam
{
	public class EngineComp_Cam
	{
		[Required(ErrorMessage = "Cam Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Part Number Required!")]
		public string PartNo { get; set; }
		public string Description { get; set; }
		[Required(ErrorMessage = "Serial Number Required!")]
		public string SerialNo { get; set; }
		[RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
		public decimal? Duration { get; set; }
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? MaxLift { get; set; }
		public IFormFile Profile { get; set; }
	}
}