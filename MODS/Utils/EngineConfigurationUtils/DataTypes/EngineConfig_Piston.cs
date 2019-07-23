using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Piston
	{
		[Required(ErrorMessage = "Piston Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Piston Part No. Required!")]
		public string PartNo { get; set; }
		[Required(ErrorMessage = "Piston Serial No. Required!")]
		public string SerialNo { get; set; }
		[Required(ErrorMessage = "Piston Location Required!")]
		public string Location { get; set; }
	}
}