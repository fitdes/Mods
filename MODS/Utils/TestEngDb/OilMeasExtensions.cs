using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class OilMeas
	{
		public class MetaData
		{
			[RegularExpression(@"^\d+(?:\.\d{1})$|0$", ErrorMessage = "1 Decimal Place Required")]
			public decimal? OilMeasTimeTaken { get; set; }
		}
	}
}