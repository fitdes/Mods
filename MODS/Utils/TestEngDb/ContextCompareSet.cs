using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
	public static class ContextCompareSet
	{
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