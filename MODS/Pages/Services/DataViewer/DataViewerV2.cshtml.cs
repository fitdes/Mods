using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.TestEngDb;

namespace MODS.Pages.Services.DataViewer
{
	public class DataViewerV2Model : PageModel
    {
        public List<dynamic> Query<T>() where T : class
        {
			using (TestEngContext context = new TestEngContext())
			{
				var list = context.Set<T>().Select("new(EngNumb as Engine_Number, EngDesc as Description)").ToDynamicList();
				return list;
			}
        }
    }
}