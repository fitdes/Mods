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
		public IViewComponentResult Invoke(string tableType, bool sortBool)
		{
			string select = null;
			string sort = null;
			string filter = null;
			List<dynamic> tableData = new List<dynamic>();

			switch (tableType)
			{
				case "Eng":
					(select, sort, filter) = LINQStringBuilder.SelectSortFilter(TableColumnLists.engTableColumns);
					tableData = Query<Eng>(select, sort, filter);
					//replace html (params data and columns)
					//build display string
					break;
				default:
					break;
			}
			return View("TableDefault", (tableData, sortBool));
		}
		public List<dynamic> Query<T>(string select, string sort, string filter) where T : class
		{
			using (TestEngContext context = new TestEngContext())
			{
				var list = context.Set<T>()
					.Select(select)
					/*.Where(filter)
					.OrderBy(sort)*/
					.ToDynamicList();
				return list;
			}
		}
	}
}