using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Inj
{
	public class EngineComp_Inj
	{
		[Required(ErrorMessage = "Injector Type Required")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Manufacturer Required")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Part Number Required")]
		public string PartNo { get; set; }
		[Required(ErrorMessage = "Serial Number Required")]
		public string SerialNo { get; set; }
		public int? NozzleCount { get; set; }
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? QStatRefPress { get; set; }
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? MaxPress { get; set; }
	}
}