using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class HeadType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Part No. Required")]
			public string HeadPartNo { get; set; }
		}
	}
}
