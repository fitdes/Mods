using System.Collections.Generic;

namespace MODS.Utils.DataViewerUtils
{
	public static class RemovePlaceholders
	{
		public static List<List<string>> Remove(List<List<string>> rows)
		{
			rows.RemoveAll(x => x.Contains("Null Placeholder"));
			return rows;
		}
	}
}
