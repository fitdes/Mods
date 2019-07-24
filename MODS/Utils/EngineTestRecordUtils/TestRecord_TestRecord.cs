using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
	public class TestRecord_TestRecord
	{
		[Required(ErrorMessage = "Test Title Required!")]
		public string TestTitle { get; set; }
		[Required(ErrorMessage = "Test Number Required!")]
		public int TestNo { get; set; }
		[Required(ErrorMessage = "WIS Number Required!")]
		public int WISNo { get; set; }
		[Required(ErrorMessage = "Cell Hours Required!")]
		[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
		public decimal CellHours { get; set; }
		[Required(ErrorMessage = "Engineer Required!")]
		public string Engineer { get; set; }
		[Required(ErrorMessage = "Tank Type Required!")]
		public string TankType { get; set; }
		public string EMSCalibration { get; set; }
		[Required(ErrorMessage = "Test Description Required!")]
		public string Description { get; set; }
	}
}