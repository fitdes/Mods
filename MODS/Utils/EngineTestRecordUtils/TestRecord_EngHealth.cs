using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
	public class TestRecord_EngHealth
	{
		[Required(ErrorMessage = "Test Number Required!")]
		public int TestNo { get; set; }
		[Required(ErrorMessage = "Description Required!")]
		public string Description { get; set; } = "default";
	}
}