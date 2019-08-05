using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
	public class TestRecord_Eng
	{
		[Required(ErrorMessage = "Project Code Required!")]
		public string ProjectCode { get; set; }
		[Required(ErrorMessage = "Engine Number Required!")]
		public string EngNumb { get; set; }
		[Required(ErrorMessage = "Engine Type Required!")]
		public string EngType { get; set; }
		[Required(ErrorMessage = "Cylinder Number Required!")]
		public int CylNo { get; set; }
	}
}