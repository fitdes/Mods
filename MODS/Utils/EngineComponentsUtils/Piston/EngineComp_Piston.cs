using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Piston
{
	public class EngineComp_Piston
	{
		[Required(ErrorMessage = "Manufacturer Required!")]
		public string Manufacturer { get; set; }
		[Required(ErrorMessage = "Part Number Required!")]
		public string PartNo { get; set; }
		public string Description { get; set; }
		[Required(ErrorMessage = "Serial Number Required!")]
		public string SerialNo { get; set; }
	}
}