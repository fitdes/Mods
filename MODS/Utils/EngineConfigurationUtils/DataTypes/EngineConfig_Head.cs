using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Head
	{
		[Required(ErrorMessage = "Head Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Head Part No. Required!")]
		public string PartNo { get; set; }
		[Required(ErrorMessage = "Head Serial No. Required!")]
		public string SerialNo { get; set; }
		[Required(ErrorMessage = "Head Location Required!")]
		public string Location { get; set; }
	}
}