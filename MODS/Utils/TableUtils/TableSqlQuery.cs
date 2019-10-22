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
                // If this falls over then check:
                // 1. The class for the correct naming of tables as they aren't always identical to those in the database (e.g. DynoTypeId --> DynoType in the Dyno class)
                // 2. Headers don't start with a number. Lead with a space if there is a number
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