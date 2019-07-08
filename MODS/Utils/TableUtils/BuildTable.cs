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
					//test record specific --> hardcode filter/where string as it's the same every time
					filter = "EngId = \"" + value + "\"";
					if (editUpdate == "Test Records Only")	//use editUpdate input (unused for test record) as tableType --> changes what data gets loaded
					{
						//change editUpdate
						editUpdate = "single";
						tableColumns = TableColumnLists.testRecordColumns;
						(select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
							column, value, "testRecordUpdated", "ASC");
						tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
					}
					else if (editUpdate == "Health Checks")
					{
						editUpdate = "single";
						tableColumns = TableColumnLists.testRecordEngHealthColumns;
						(select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
							column, value, "testRecordUpdated", "ASC");	//#####update default sort#####
						filter += " AND EngHealth.Count > 0";
						tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
					}
					else if (editUpdate == "Oil Samples")
					{
						editUpdate = "single";
						tableColumns = TableColumnLists.testRecordOilSamplesColumns;
						(select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
							column, value, "testRecordUpdated", "ASC");
						filter += " AND OilMeas.Count > 0";
						tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
					}
					else
					{
						editUpdate = "single";
						tableColumns = TableColumnLists.testRecordOilServiceColumns;
						(select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
							column, value, "testRecordUpdated", "ASC");
						filter += " AND Oil.Count > 0";
						tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
					}
					break;
				default:
					break;
			}
			ValueToHtml.ConvertValue(tableData, tableColumns);	//convert specific values to html as necessary
			return (HtmlBuilder.BuildTable(tableData), display);	//return table html string and filter/sort display string
		}
	}
}