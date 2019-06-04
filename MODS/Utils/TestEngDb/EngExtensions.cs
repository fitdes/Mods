using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class Eng
	{
		public class MetaData
		{
			[Required(ErrorMessage = "Engine No. Required!")]
			public string EngNumb { get; set; }
			[Required(ErrorMessage = "Capacity Required!")]
			public decimal Capacity { get; set; }
			[Required(ErrorMessage = "Cylinder No. Required!")]
			public int CylNo { get; set; }
			[Required(ErrorMessage = "Bore Required!")]
			public decimal Bore { get; set; }
			[Required(ErrorMessage = "Stroke Required!")]
			public decimal Stroke { get; set; }
			[Required(ErrorMessage = "Crank Offset Required!")]
			public decimal CrankOffset { get; set; }
			[Required(ErrorMessage = "Rod Length Required!")]
			public decimal RodLength { get; set; }
			[Required(ErrorMessage = "Engine Desc. Required!")]
			public string EngDesc { get; set; }
		}
	}
}
