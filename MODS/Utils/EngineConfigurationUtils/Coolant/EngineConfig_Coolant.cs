using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.Coolant
{
	public class EngineConfig_Coolant
	{
		[Required(ErrorMessage = "Coolant Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Coolant Ratio Required!")]
		public string Ratio { get; set; }
	}
}