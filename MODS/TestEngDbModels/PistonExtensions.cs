using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class Piston
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Serial Number Required!")]
			public string PistonSn { get; set; }
		}
	}
}
