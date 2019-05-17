using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class InjType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Injector Type Required!")]
			public string InjType1 { get; set; }
			[Required(ErrorMessage = "Part No. Required!")]
			public string InjPartNo { get; set; }
			public int? NozzelCnt { get; set; }
			[RegularExpression(@"^\d+(?:\.\d{2})?|0$", ErrorMessage = "2 Decimal Places Required")]
			public decimal? QStatRefPress { get; set; }
			[RegularExpression(@"^\d+(?:\.\d{2})?|0$", ErrorMessage = "2 Decimal Places Required")]
			public decimal? MaxPress { get; set; }
		}
	}
}
