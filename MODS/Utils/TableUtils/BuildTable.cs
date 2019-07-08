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
			List<TableColumn> tableColumns = new List<TableColumn>();
			List<dynamic> tableData = new List<dynamic>();

			//massive case statement --> sorry lads
			switch (tableType)
			{
				case "Eng":
					if (editUpdate == "edit")
					{
						tableColumns = TableColumnLists.engEditTableColumns;
						(select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineConfig_enterMenu", editUpdate, sortFilter,
							column, value, "engUpdated", "DESC");
						tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
					}
					else if (editUpdate == "update")
					{
						tableColumns = TableColumnLists.engUpdateTableColumns;
						(select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineConfig_enterMenu", editUpdate, sortFilter,
							column, value, "engUpdated", "DESC");
						tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
					}
					else
					{
						tableColumns = TableColumnLists.engTableColumns;
						(select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", editUpdate, sortFilter,
							column, value, "engUpdated", "DESC");
						tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
					}
					break;
				case "TestRecord":
					tableColumns = TableColumnLists.testRecordColumns;
					(select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
						column, value, "testRecordUpdated", "ASC");
					tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
					//add extra functions here as required
					break;
				default:
					break;
			}
			ValueToHtml.ConvertValue(tableData, tableColumns);	//convert specific values to html as necessary
			return (HtmlBuilder.BuildTable(tableData), display);	//return table html string and filter/sort display string
		}
	}
}