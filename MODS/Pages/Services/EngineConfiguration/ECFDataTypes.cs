using System.ComponentModel.DataAnnotations;

namespace MODS.Pages.Services.EngineConfiguration
{
	public class MOP    //need a separate class to apply regex --> won't apply to a list
	{
		[Required(ErrorMessage = "Cam MOP Required!")]
		[RegularExpression(@"^\d+\.\d{1}$", ErrorMessage = "1 Decimal Place Required")]
		public decimal Value { get; set; }
	}
}
