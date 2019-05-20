using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class PistonMeas
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Crevice Volume Required!")]
			[RegularExpression(@"^\d+(?:\.\d{2})?|0$", ErrorMessage = "2 Decimal Places Required")]
			public decimal CreviceVol { get; set; }
			[Required(ErrorMessage = "Butt Gap Required!")]
			[RegularExpression(@"^\d+(?:\.\d{2})(?=\d)?|0$", ErrorMessage = "2 Decimal Places Required")]
			public decimal ButtGap { get; set; }
			[Required(ErrorMessage = "Cylinder Volume Required!")]
			[RegularExpression(@"^\d+(?:\.\d{3})(?=\d)?|0$", ErrorMessage = "3 Decimal Places Required")]
			public decimal CylVol { get; set; }
			[Required(ErrorMessage = "Ring Gap Required!")]
			[RegularExpression(@"^\d+(?:\.\d{3})(?=\d)?|0$", ErrorMessage = "3 Decimal Places Required")]
			public decimal RingGap { get; set; }
			[Required(ErrorMessage = "Cylinder Number Required!")]
			public int CylNum { get; set; }
		}
	}
}
