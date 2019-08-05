using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.Eng
{
	public class EngineConfig_Eng
	{
		[Required(ErrorMessage = "Project Code Required!")]
		public string ProjectCode { get; set; }
		[Required(ErrorMessage = "Engine No. Required!")]
		public string EngNumb { get; set; }
		[Required(ErrorMessage = "Engine Desc. Required!")]
		public string EngDesc { get; set; }
		[Required(ErrorMessage = "Cylinder No. Required!")]
		[Range(1, 12, ErrorMessage = "Must Be Between 1 and 12!")]
		public int CylNo { get; set; }
		[Required(ErrorMessage = "Engine Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Location Required!")]
		public string Location { get; set; }
		[Required(ErrorMessage = "Bore Required!")]
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal Bore { get; set; }
		[Required(ErrorMessage = "Stroke Required!")]
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal Stroke { get; set; }
		[Required(ErrorMessage = "Rod Length Required!")]
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal RodLength { get; set; }
		[Required(ErrorMessage = "Crank Offset Required!")]
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal CrankOffset { get; set; }
		[Required(ErrorMessage = "Capacity Required!")]
		[RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
		public decimal Capacity { get; set; }
		//nullable properties
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? CompressionRatio { get; set; }
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? CrankThrow { get; set; }
		[RegularExpression(@"^-?\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]   //also allows -ve values
		public decimal? PinOffset { get; set; }
	}
}