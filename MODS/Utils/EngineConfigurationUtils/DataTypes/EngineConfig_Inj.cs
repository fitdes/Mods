using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Inj
	{
		/*[Required(ErrorMessage = "Injector Type Required!")]
		public string Type { get; set; }*/
		[Required(ErrorMessage = "Injector Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Injector Part No. Required!")]
		public string PartNo { get; set; }
		[Required(ErrorMessage = "Injector Serial No. Required!")]
		public string SerialNo { get; set; }
		[Required(ErrorMessage = "Injector Location Required!")]
		public string Location { get; set; }
	}
}