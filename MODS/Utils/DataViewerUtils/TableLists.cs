using System.Collections.Generic;

namespace MODS.Utils.DataViewerUtils
{
	public static class TableLists
	{
		#region eng
		public static List<string> engHeaders = new List<string> { "Engine Number", "Description", "Project", "Location", "Author", "Date Updated",
			"Engine Type", "Cylinders", "Capacity (cm\xB3)", "Bore (mm)", "Stroke (mm)", "Crank Offset (\xB0)", "Crank Thr. (mm)", "Rod Length (mm)",
			"Comp. Ratio" };
		public static List<string> engColumns = new List<string> { "EngNumb", "EngDesc", "Project", "Location", "Author", "EngUpdated", "EngType",
			"CylNo", "Capacity", "Bore", "Stroke", "CrankOffset", "CrankThrow", "RodLength", "Cr"};
		public static List<string> engValues = new List<string> { "EngNumb", "EngDesc", "(Project.ProjectCode + \" \" + Project.EngineType)",
			"LocationType.LocationType1", "(Employee.LastName + \", \" + Employee.FirstName)", "EngUpdated", "EngType.EngType1", "CylNo", "Capacity",
			"Bore", "Stroke", "CrankOffset", "CrankThrow", "RodLength", "Cr" };
		public static readonly string engDefaultSortCol = "EngUpdated";
		public static readonly string engDefaultSortValue = "DESC";
		#endregion
		#region engUpdate/Edit
		public static List<string> engUpdateEditHeaders = new List<string> { "Link", "Engine Number", "Description", "Project", "Location", "Author",
			"Date Updated" };
		public static List<string> engUpdateEditColumns = new List<string> { "EngId", "EngNumb", "EngDesc", "Project", "Location", "Author", "EngUpdated" };
		public static List<string> engUpdateEditValues = new List<string> { "EngId", "EngNumb", "EngDesc",
			"(Project.ProjectCode + \" \" + Project.EngineType)", "LocationType.LocationType1", "(Employee.LastName + \", \" + Employee.FirstName)",
			"EngUpdated" };
		public static readonly string engUpdateEditDefaultSortCol = "EngUpdated";
		public static readonly string engUpdateEditDefaultSortValue = "DESC";
		public static List<List<string>> engUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"EngineConfigurationForm/upd/###REPLACE###\">Update<a />" }
		};
		public static List<List<string>> engEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"EngineConfigurationForm/edt/###REPLACE###\">Edit<a />" }
		};
		#endregion
		#region fuelData
		public static List<List<string>> fuelDataHtmlElements = new List<List<string>>
		{
			new List<string> { "1", "<input type=\"text\" name=\"fuelTableData[###INDEX###].Value\" value=\"###REPLACE###\" size=\"7\">" }
		};
		#endregion
	}
}
