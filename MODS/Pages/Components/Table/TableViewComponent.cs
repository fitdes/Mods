using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Mvc;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Pages.Components.Table
{
	public class TableViewComponent : ViewComponent
	{
		public TableViewComponent() { }
		public IViewComponentResult Invoke(string tableType, bool sort)
		{
			string select = null;
			List<dynamic> tableData = new List<dynamic>();

			switch (tableType)
			{
				case "Eng":
					select = LINQStringBuilder.Select(TableColumnLists.engTableColumns);
					tableData = Query<Eng>(select);
					break;
				default:
					break;
			}
			return View("TableDefault", (tableData, sort));
		}
		public List<dynamic> Query<T>(string select) where T : class
		{
			using (TestEngContext context = new TestEngContext())
			{
				var list = context.Set<T>()
					.Select(select)
					.ToDynamicList();
				return list;
			}
		}
	}
}