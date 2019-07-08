using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
	public static class TableColumnLists
	{
		#region Eng
		public static List<TableColumn> engTableColumns = new List<TableColumn>
		{
			new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine_Number" },
			new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
			new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project_Code" },
			new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
			new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
			new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date_Updated" },
			new TableColumn { SqlColumnName = "EngType.EngType1", HeaderName = "Engine_Type" },
			new TableColumn { SqlColumnName = "CylNo", HeaderName = "Cylinder_Number" },
			new TableColumn { SqlColumnName = "Capacity" },
			new TableColumn { SqlColumnName = "Bore" },
			new TableColumn { SqlColumnName = "Stroke" },
			new TableColumn { SqlColumnName = "CrankOffset", HeaderName = "Crank_Offset" },
			new TableColumn { SqlColumnName = "CrankThrow", HeaderName = "Crank_Throw" },
			new TableColumn { SqlColumnName = "RodLength", HeaderName = "Rod_Length" },
			new TableColumn { SqlColumnName = "Cr", HeaderName = "Compression_Ratio" }
		};
		public static List<TableColumn> engEditTableColumns = new List<TableColumn>
		{
			//note on adding html to values -->
			new TableColumn { SqlColumnName = "EngId.ToString()", HeaderName = "Link",
				Html = "<a class=\"formTableLink\" href=\"EngineConfigurationForm/edt/###REPLACE###\">Create<a />" },
			new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine_Number" },
			new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
			new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project_Code" },
			new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
			new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
			new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date_Updated" }
		};
		public static List<TableColumn> engUpdateTableColumns = new List<TableColumn>
		{
			new TableColumn { SqlColumnName = "EngId.ToString()", HeaderName = "Link",
				Html = "<a class=\"formTableLink\" href=\"EngineConfigurationForm/upd/###REPLACE###\">Update<a />" },
			new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine_Number" },
			new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
			new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project_Code" },
			new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
			new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
			new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date_Updated" }
		};
		#endregion
		#region TestRecord
		public static List<TableColumn> testRecordColumns = new List<TableColumn> {
			new TableColumn { SqlColumnName = "TestTitle", HeaderName = "Title" },
			new TableColumn { SqlColumnName = "TestRecordDesc", HeaderName = "Description" },
			new TableColumn { SqlColumnName = "TestNo", HeaderName = "Test_Number" },
			new TableColumn { SqlColumnName = "WisNo", HeaderName = "WIS_Number" },
			new TableColumn { SqlColumnName = "CellHours", HeaderName = "Cell_Hours" },
			new TableColumn { SqlColumnName = "TestRecordUpdated", HeaderName = "Date" },
			new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Engineer" },
			//can do if statements (using ternary operator - condition ? true : false) inside linq queries!
			new TableColumn { SqlColumnName = "(EngHealth.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Health_Checks" },
			new TableColumn { SqlColumnName = "(OilMeas.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Oil_Samples" },
			new TableColumn { SqlColumnName = "(Oil.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Oil_Service" }
		};
		public static List<TableColumn> testRecordEngHealthColumns = new List<TableColumn> {

		};
		public static List<TableColumn> testRecordOilSamplesColumns = new List<TableColumn> {

		};
		public static List<TableColumn> testRecordOilServiceColumns = new List<TableColumn> {

		};
		#endregion
	}
}