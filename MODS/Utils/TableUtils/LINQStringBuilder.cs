using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.TableUtils
{
	public static class LINQStringBuilder
	{
		public static string Select(List<TableColumn> columns)
		{
			string select = "new(";
			foreach(TableColumn t in columns)
			{
				select += t.SqlColumnName;
				if (t.HeaderName != null)
					select += " as " + t.HeaderName;
				if(t != columns.Last())
					select += ", ";
			}
			select += ")";
			return select;
		}
	}
}