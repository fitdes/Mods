using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Oil
	{
		[Required(ErrorMessage = "Oil Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Oil Range Required!")]
		public string Range { get; set; }
		[Required(ErrorMessage = "Oil Grade Required!")]
		public string Grade { get; set; }
	}
}