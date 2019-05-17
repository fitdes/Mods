using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class BoostingType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Boost Unit Type Required!")]
			public string BoostingType1 { get; set; }
		}
	}
		
}
