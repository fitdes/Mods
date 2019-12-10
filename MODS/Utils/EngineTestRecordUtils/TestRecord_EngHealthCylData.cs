using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
	public class TestRecord_EngHealthCylData
	{
		[Required(ErrorMessage = "Compression Pressure Required!")]
		//[RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
		public decimal? CompPress { get; set; }
		[Required(ErrorMessage = "Cylinder Leakage Required!")]
		//[RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
		public decimal? Leakage { get; set; }
		[Required(ErrorMessage = "Spark Plug Condition Required!")]
		public string PlugCond { get; set; }
		[Required(ErrorMessage = "Spark Plug Fitting Torque Required!")]
		//[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? PlugFitTorque { get; set; }
		//[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal? PlugGap { get; set; }
	}
}