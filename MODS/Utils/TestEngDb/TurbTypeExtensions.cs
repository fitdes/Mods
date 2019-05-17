using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class TurbType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Customer Part Number Required!")]
			public string CustomerPn { get; set; }
		}
	}
}
