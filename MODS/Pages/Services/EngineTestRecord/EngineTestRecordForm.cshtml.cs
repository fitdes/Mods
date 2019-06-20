using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MODS.Pages.Services.EngineTestRecord
{
	public class EngineTestRecordFormModel : PageModel
    {
		[BindProperty]
		public string projectCode { get; set; }

		public void SaveData()
		{

		}
		/*public IActionResult OnPostSubmit()
		{

		}*/
    }
}