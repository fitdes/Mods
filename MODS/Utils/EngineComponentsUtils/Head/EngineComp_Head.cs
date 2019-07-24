using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineComponentsUtils.Head
{
	public class EngineComp_Head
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