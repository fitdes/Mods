using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Turbo
{
	public class TestRecord_Turbo
	{
		[Required(ErrorMessage = "Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Boosting Type Required!")]
		public string BoostingType { get; set; }
		[Required(ErrorMessage = "Customer Part Number Required!")]
		public string CustomerPartNo { get; set; }
		public string ManufacturerPartNo { get; set; }
		[Required(ErrorMessage = "Serial Number Required!")]
		public string SerialNo { get; set; }
	}
}