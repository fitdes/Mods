using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Turbo
	{
		[Required(ErrorMessage = "Turbo Type Required!")]
		public string BoostingType { get; set; }
		[Required(ErrorMessage = "Turbo Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Turbo Serial No. Required!")]
		public string SerialNo { get; set; }
		[Required(ErrorMessage = "Turbo Part No. Required!")]
		public string CustomerPartNo { get; set; }
		[Required(ErrorMessage = "Turbo Location Required!")]
		public string Location { get; set; }
	}
}