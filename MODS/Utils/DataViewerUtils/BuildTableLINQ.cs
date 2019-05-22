using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.DataViewerUtils
{
	public static class BuildTableLINQ
	{
		public static string BuildVariableTable<T>(string type, string method, string col, string value, List<string> columns, List<string> values,
			List<string> headers, string defaultSortCol, string defaultSortValue) where T : class
		{
			//filter string
			string rowFilterString = SortFilterStrings.BuildFilterString(type, method, col, value);
			//filter columns (edit columns and corresponding values and headers)
			string select = "new(EngNumb, EngDesc, (Project.ProjectCode + \" \" + Project.EngineType) as Project, LocationType.LocationType1 as Location, " +
						"(Employee.LastName + \", \" + Employee.FirstName) as Author, EngUpdated, EngType.EngType1 as EngType, CylNo, Capacity, Bore, " +
						"Stroke, CrankOffset, CrankThrow, RodLength, Cr)";
			//sort rows
			string sortString = SortFilterStrings.BuildSortString(type, method, col, value, defaultSortCol, defaultSortValue);
			//dynamically create linq query
			using (TestEngContext context = new TestEngContext())
			{
				var rowsDynamic = context.Set<T>()
					.Where(rowFilterString)
					.OrderBy(sortString)
					.Select(select)
					.ToDynamicList();
				//convert to list of strings
				List<List<string>> rows = DynamicListToStringList.Convert(rowsDynamic, columns);
				rows.Insert(0, headers);
				//convert to html string and return
				return HtmlBuilder.BuildTable(rows);
			}
		}
	}
}