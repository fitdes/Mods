using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
	public static class BuildTable
	{
		public static (string, string) Build(string tableType, string sortFilter, string column, string value)
		{
			string select = null;
			string sort = null;
			string filter = null;
			string display = null;
			List<dynamic> tableData = new List<dynamic>();

			switch (tableType)
			{
				case "Eng":
					(select, sort, filter, display) = LINQStringBuilder.BuildAll(TableColumnLists.engTableColumns, "dataViewer", null, sortFilter,
						column, value, "engUpdated", "DESC");
					tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
					//replace html (params data and columns)
					break;
				default:
					break;
			}
			return (HtmlBuilder.BuildTable(tableData), display);
		}
	}
}
