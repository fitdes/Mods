using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class HeadType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Part No. Required")]
			public string HeadPartNo { get; set; }
			[Required(ErrorMessage = "Description Required")]
			public string HeadTypeDesc { get; set; }
		}
	}
}
