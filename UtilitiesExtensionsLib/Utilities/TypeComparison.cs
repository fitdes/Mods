using System;
using System.Collections.Generic;

namespace UtilitiesExtensionsLib.Utilities
{
	public static class TypeComparison
	{
		public static bool Compare<T>(T a, T b, List<string> ignoreList) where T : class
		{
			bool different = false;
			Type type = typeof(T);
			foreach (System.Reflection.PropertyInfo pi in type.GetProperties(System.Reflection.BindingFlags.Public |
				System.Reflection.BindingFlags.Instance))
			{
				if (!ignoreList.Contains(pi.Name))
				{
					object aVal = type.GetProperty(pi.Name).GetValue(a, null);
					object bVal = type.GetProperty(pi.Name).GetValue(b, null);
					if (aVal != bVal && (aVal == null || !aVal.Equals(bVal)))
					{
						different = true;
					}
				}
			}
			return different;
		}
	}
}