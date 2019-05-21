using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.FuelDataUtils;

namespace MODS.Pages.Services.FuelData
{
	public class TestingModel : PageModel
    {
        FuelGlobalNames httpObjects = new FuelGlobalNames();

        public string PreviewPdf()
        {
            string html = string.Empty;



            return html;
        }
    }
}