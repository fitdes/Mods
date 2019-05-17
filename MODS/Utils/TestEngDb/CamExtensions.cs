using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class Cam
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Serial Number Required!")]
			public string CamSn { get; set; }
		}
	}
}
