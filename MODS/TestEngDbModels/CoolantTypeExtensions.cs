using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
	// Partial extension class for CoolantType db entity - contains validation data attributes.
	// In seperate partial class to avoid being overwritten if/when db model is regenerated

	[ModelMetadataType(typeof(MetaData))]
	public partial class CoolantType
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Coolant Type Required!")]
			public string CoolantType1 { get; set; }
			[Required(ErrorMessage = "Product Code Required!")]
			public string ProductCode { get; set; }
		}
	}
}
