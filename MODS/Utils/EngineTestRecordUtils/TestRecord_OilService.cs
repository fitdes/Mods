using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
	public class TestRecord_OilService
	{
		[Required(ErrorMessage = "Oil Quantity Added Required!")]
		//[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? Added { get; set; } = default(decimal); //if value is nullable and may be submitted as nullable, give a default value
		[Required(ErrorMessage = "Oil Quantity Removed Required!")]
		//[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? Removed { get; set; } = default(decimal);
		[Required(ErrorMessage = "Test Number Required!")]
		public int? TestNo { get; set; } = 0;
		[Required(ErrorMessage = "Technician Required!")]
		public string Technician { get; set; } = "default";
	}
}