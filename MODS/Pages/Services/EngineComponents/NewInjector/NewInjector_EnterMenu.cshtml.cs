using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

namespace MODS.Pages.Services.EngineComponents.NewInjector
{
	public class NewInjector_EnterMenuModel : PageModel
    {
		public IActionResult OnPostCreate()
		{
			if (ModelState.IsValid)
			{
				return new RedirectResult("/Services/EngineComponents/NewInjector/NewInjector/new/0");
			}
			else
			{
				return Page();
			}
		}
		public JsonResult OnPostBuildTable(string sortFilter, string column, string value, string editUpdate)
		{
			var (html, display) = BuildTable.Build("Injector", editUpdate, sortFilter, ConvertColumnNames.Convert(column, "Injector", editUpdate), value);
			return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
		}
	}
}