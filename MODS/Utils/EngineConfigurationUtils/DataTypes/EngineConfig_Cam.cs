using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineConfigurationUtils.DataTypes
{
	public class EngineConfig_Cam
	{
		[Required(ErrorMessage = "Cam Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Cam Part No. Required!")]
		public string PartNo { get; set; }
		[Required(ErrorMessage = "Cam Serial No. Required!")]
		public string SerialNo { get; set; }
		[Required(ErrorMessage = "Cam Location Required!")]
		public string Location { get; set; }
		[Required(ErrorMessage = "Cam MOP Required!")]
		[RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
		public decimal MOP { get; set; }
	}
}