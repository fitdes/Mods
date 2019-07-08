using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class TestRecord
	{
		public class MetaData
		{
			[RegularExpression(@"^\d+(?:\.\d{2})$|0$", ErrorMessage = "2 Decimal Places Required")]
			public decimal CellHours { get; set; }
		}
	}
}