using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public class OilTypeExtensions
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Manufacturer Required!")]
			public string OilManufacturer { get; set; }
			[Required(ErrorMessage = "Oil Range Required!")]
			public string OilRange { get; set; }
			[Required(ErrorMessage = "Oil Grade Required!")]
			public string OilGrade { get; set; }
		}
	}
}
