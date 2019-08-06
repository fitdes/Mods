using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace MODS.Utils.TableUtils
{
    public static class TableSqlQuery
    {
        public static List<dynamic> Query<T>(string select, string sort, string filter) where T : class
        {
            using (TestEngContext context = new TestEngContext())
            {
                var list = context.Set<T>()
                    .Where(filter)
                    .OrderBy(sort)
                    .Select(select)
                    .ToDynamicList();
                return list;
            }
        }
    }
}