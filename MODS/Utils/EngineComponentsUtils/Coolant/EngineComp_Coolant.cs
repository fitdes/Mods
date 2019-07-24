using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Coolant
{
	public class EngineComp_Coolant
	{
		[Required(ErrorMessage = "Coolant Type Required")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Product Code Required")]
		public string ProductCode { get; set; }
	}
}