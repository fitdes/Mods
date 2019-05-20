using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class Manufacturer
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Manufacturer Required!")]
			public string Manufacturer1 { get; set; }
		}
	}
}
