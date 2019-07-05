using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
	public static class BuildTable
	{
		public static (string, string) Build(string tableType, string editUpdate, string sortFilter = null, string column = null, string value = null)
		{
			string select = null;
			string sort = null;
			string filter = null;
			string display = null;
			List<dynamic> tableData = new List<dynamic>();

			//massive case statement --> sorry lads
			switch (tableType)
			{
				case "Eng":
					(select, sort, filter, display) = LINQStringBuilder.BuildAll(TableColumnLists.engTableColumns, "dataViewer", editUpdate, sortFilter,
					column, value, "engUpdated", "DESC");
					tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
					break;
				default:
					break;
			}
			return (HtmlBuilder.BuildTable(tableData), display);
		}
	}
}
