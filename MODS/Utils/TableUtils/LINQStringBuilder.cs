using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.TableUtils
{
	public static class LINQStringBuilder
	{
		public static (string, string, string) SelectSortFilter(List<TableColumn> columns)
		{
			string select = Select(columns);
			string sort = Sort(columns);
			string filter = Filter(columns);
			return (select, sort, filter);
		}
		private static string Select(List<TableColumn> columns)
		{
			string select = "new(";
			foreach (TableColumn t in columns)
			{
				select += t.SqlColumnName;
				if (t.HeaderName != null)
					select += " as " + t.HeaderName;
				if (t != columns.Last())
					select += ", ";
			}
			select += ")";
			return select;
		}
		private static string Sort(List<TableColumn> columns)
		{
			return "";
		}
		private static string Filter(List<TableColumn> columns)
		{
			return "";
		}
		public static string Display(List<TableColumn> columns)
		{
			return "";
		}
	}
}