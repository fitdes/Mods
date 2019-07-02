using FormsTablesLib;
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
		public static (string, string) BuildTable<T>(string area, string type, string method, string col, string value, List<string> columns, 
			List<string> values, List<string> headers, string defaultSortCol, string defaultSortValue, 
			List<(int, bool, List<int>, string)> htmlElements = null) 
			where T : class
		{
			//filter string
			string rowFilterString = SortFilterStrings.BuildFilterRowString(area, type, method, col, value);
			//filter columns (edit columns and corresponding values and headers)
			string columnFilterString = null;
			(columnFilterString, headers) = SortFilterStrings.BuildFilterColumnString(headers, columns, values);
			//sort rows
			string fS_sortCurrentDiv = SortFilterStrings.BuildSortString(area, type, method, col, value, defaultSortCol, defaultSortValue);
			//display string
			string displayString = SortFilterStrings.BuildDisplayString(area, type, method, col, value);
			//dynamically create linq query
			using (TestEngContext context = new TestEngContext())
			{
				var rowsDynamic = context.Set<T>()
					.Where(rowFilterString)
					.OrderBy(fS_sortCurrentDiv)
					.Select(columnFilterString)
					.ToDynamicList();
				//convert to list of strings
				List<List<string>> rows = DynamicListToStringList.Convert(rowsDynamic, columns);
				if (htmlElements != null)
					rows = BuildHTMLTableElements.Build(rows, htmlElements);
				rows.Insert(0, headers);
				//remove placeholders
				rows = RemovePlaceholders.Remove(rows);
				//convert to html string and return
				return (HtmlBuilder.BuildTable(rows), displayString);
			}
		}
		public static (string, string) BuildCoolantTypeTable(string area, string type, string method, string col, string value, 
			List<string> headers, List<(int, bool, List<int>, string)> htmlElements = null)
		{
			using (TestEngContext context = new TestEngContext())
			{
				string displayString = SortFilterStrings.BuildDisplayString(area, type, method, col, value);
				var rowsDynamic = context.CoolantType
					.Where(x => x.CoolantRatio == "50:50")
					.Select(x => new { x.CoolantTypeId, x.CoolantType1, x.ProductCode })
					.ToDynamicList();
				List<string> columns = new List<string> { "CoolantTypeId", "CoolantType1", "ProductCode" };
				List<List<string>> rows = DynamicListToStringList.Convert(rowsDynamic, columns);
				if (htmlElements != null)
					rows = BuildHTMLTableElements.Build(rows, htmlElements);
				rows.Insert(0, headers);
				rows = RemovePlaceholders.Remove(rows);
				return (HtmlBuilder.BuildTable(rows), displayString);
			}
		}
	}
}