using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class PistonType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Part Number Required!")]
			public string PistonPartNo { get; set; }
		}
	}
}
