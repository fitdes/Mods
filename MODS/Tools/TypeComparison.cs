using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;

namespace MODS.Tools
{
	public static class TypeComparison
	{
		public static bool Compare<T>(T a, T b, List<string> ignoreList) where T : class
		{
			bool equal = true;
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
						equal = false;
					}
				}
			}
			return equal;
		}
		public static void CompareAndSet<T>(int id, T newObj, List<string> ignoreList, TestEngContext context)
		{
			Type type = typeof(T);
			var oldObj = context.Find(type, id);
			foreach (System.Reflection.PropertyInfo pi in type.GetProperties(System.Reflection.BindingFlags.Public |
				System.Reflection.BindingFlags.Instance))
			{
				if (!ignoreList.Contains(pi.Name))
				{
					object oldVal = type.GetProperty(pi.Name).GetValue(oldObj, null);
					object newVal = type.GetProperty(pi.Name).GetValue(newObj, null);
					if (oldVal != newVal && (oldVal == null || !oldVal.Equals(newVal)))
					{
						oldObj.GetType().GetProperty(pi.Name).SetValue(oldObj, newVal);
					}
				}
			}
			context.SaveChanges();
		}
	}
}