using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class CamType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Type Required!")]
			public string CamType1 { get; set; }
			[Required(ErrorMessage = "Part Number Required!")]
			public string CamPartNo { get; set; }
			[RegularExpression(@"^\d+(?:\.\d{1})?|0$", ErrorMessage = "1 Decimal Place Required")]
			public decimal? CamDuration { get; set; }
			[RegularExpression(@"^\d+(?:\.\d{2})?|0$", ErrorMessage = "2 Decimal Places Required")]
			public decimal? CamMaxLift { get; set; }
		}
	}
}
