using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Coolant
	{
		[Required(ErrorMessage = "Coolant Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Coolant Ratio Required!")]
		public string Ratio { get; set; }
	}
}