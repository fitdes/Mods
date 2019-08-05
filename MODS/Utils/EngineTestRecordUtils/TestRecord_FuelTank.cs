using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
	public class TestRecord_FuelTank
	{
		[Required(ErrorMessage = "Fuel Tank Required!")]
		public string TankType { get; set; }
		public string LocationType { get; set; }
		[Required(ErrorMessage = "Date Required!")]
		public string Date { get; set; } = "default";
		[Required(ErrorMessage = "Time Required!")]
		public string Time { get; set; } = "default";
	}
}