using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class Turbo
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Serial Number Required!")]
			public string TurbSn { get; set; }
		}
	}
}
