using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Head
{
	public class EngineComp_HeadCylVol
	{
		[Required(ErrorMessage = "Cylinder Volume Required!")]
		[RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? Volume { get; set; }
	}
}