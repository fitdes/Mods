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
                // If this falls over then DON'T modify but check:
                // 1. The class for the correct naming of tables as they aren't always identical to those in the database (e.g. the SQL table DynoTypeId --> DynoType in the Dyno class)
                // 2. Headers don't start with a number. Lead with a space if there is a number
                // 3. Sorting doesn't work with column that contains links - need to find why
                var list = context.Set<T>()
                    .Where(filter)
                    .OrderBy(sort)
                    .Select(select)
                    .ToDynamicList();
                return list;
            }
        }

        public static List<dynamic> QueryBasic<T>(string select) where T : class
        {
            using (TestEngContext context = new TestEngContext())
            {
                var list = context.Set<T>()
                    .Select(select)
                    .ToDynamicList();
                return list;
            }
        }
    }
}