using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Data;
using System.Dynamic;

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

        public static List<dynamic> OilSampleQuery(string[] values)
        {
            using (TestEngContext context = new TestEngContext())
            {
                int engId = Convert.ToInt16(values[0]);

                DateTime start = context.Eng
                    .Where(a => a.EngId == engId)
                    .Select(a => a.EngUpdated)
                    .FirstOrDefault();

                int engLoc = context.Eng
                    .Where(a => a.EngId == engId)
                    .Select(a => a.LocationTypeId)
                    .FirstOrDefault();

                List<DateTime> _endlist = context.Eng
                    .Where(a => a.LocationTypeId == engLoc)
                    .Select(a => a.EngUpdated)
                    .ToList();

                int i = 0;
                DateTime end = DateTime.Now;
                foreach (var _end in _endlist)
                {
                    if (_end == start)
                    {
                        i = 1;
                    }
                    else if (i == 1)
                    {
                        end = _end.AddDays(-1);
                        break;
                    }
                }

                List<int> testRecIds = context.TestRecord
                .Where(a => a.EngId == engId)
                .Select(a => a.TestRecordId)
                .ToList();

                var query = (from a in context.OilSample
                             join b in context.OilSampleElements on a.ElementsId equals b.ElementsId
                             join c in context.OilMeas on a.OilMeasId equals c.OilMeasId
                             join d in context.Employees on c.EmployeeId equals d.EmployeeId
                             where start < c.OilSampleTaken && c.OilSampleTaken < end && testRecIds.Contains(c.TestRecordId)
                             select (new
                             {
                                 c.OilMeasId,
                                 c.OilId,
                                 c.OilBottleCode,
                                 c.OilMeasType,
                                 c.OilSampleTaken,
                                 c.OilSampleAnalysed,
                                 c.OilMeasCellHours,
                                 c.OilMeasTestNo,
                                 c.TestRecordId,
                                 d.FirstName,
                                 d.LastName,
                                 b.ElementsName,
                                 a.OilsampleValue
                             })
                             );

                var groupqry = (from q in query
                                group q by q.OilMeasId);

                List<dynamic> results = new List<dynamic>();

                foreach (var group in groupqry)
                {
                    var grp = group.ToList();
                    var dict = new Dictionary<string, object>();

                    dict.Add("Bottle Code", grp[0].OilBottleCode);
                    dict.Add("Meas Type", grp[0].OilMeasType);
                    //dict.Add("Oil ID", grp[0].OilId);
                    //dict.Add("Test Record ID", grp[0].TestRecordId);
                    dict.Add("Oil Test No", grp[0].OilMeasTestNo);
                    dict.Add("Cell Hours", grp[0].OilMeasCellHours);
                    dict.Add("Employee", grp[0].FirstName + " " + grp[0].LastName);
                    dict.Add("Date Taken", grp[0].OilSampleTaken);
                    dict.Add("Date Analysed", grp[0].OilSampleAnalysed);

                    foreach (var row in grp)
                    {
                        dict.Add(row.ElementsName.ToString().Trim(), row.OilsampleValue);
                    }

                    results.Add(dict);
                }

                return results;
            }
        }
        private static void AddProperty(ExpandoObject expando, string propertyName, object propertyValue)
        {
            // ExpandoObject supports IDictionary so we can extend it like this
            var expandoDict = expando as IDictionary<string, object>;
            if (expandoDict.ContainsKey(propertyName))
                expandoDict[propertyName] = propertyValue;
            else
                expandoDict.Add(propertyName, propertyValue);
        }
    }
}