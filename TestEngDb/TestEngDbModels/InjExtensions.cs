using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class Inj
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Serial Number Required!")]
			public string InjSn { get; set; }
		}
	}
}
