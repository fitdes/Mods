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
                var list = context.Set<T>()
                    .Where(filter)
                    .OrderBy(sort)
                    .Select(select)
                    .ToDynamicList();
                return list;
            }
        }

        public static List<dynamic> OilSampleQuery(string[] values)
        {
            using (TestEngContext context = new TestEngContext())
            {
                DateTime start = context.Eng
                    .Where(a => a.EngId == Convert.ToInt16(values[0]))
                    .Select(a => a.EngUpdated)
                    .FirstOrDefault();

                int engLoc = context.Eng
                    .Where(a => a.EngId == Convert.ToInt16(values[0]))
                    .Select(a => a.LocationTypeId)
                    .FirstOrDefault();

                List<DateTime> _endlist = context.Eng
                    .Where(a => a.LocationTypeId == Convert.ToInt16(engLoc))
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

                List<string> elements = context.OilSampleElements
                    .Select(a => a.ElementsName)
                    .ToList();
                DataTable dt = new DataTable();
                dt.Columns.Add("Oil ID");
                dt.Columns.Add("Bottle Code");
                dt.Columns.Add("Meas Type");
                dt.Columns.Add("Date Taken");
                dt.Columns.Add("Date Analysed");
                dt.Columns.Add("Cell Hours");
                dt.Columns.Add("Test No");
                dt.Columns.Add("Test Record ID");

                var query = (from a in context.OilSample
                             join b in context.OilSampleElements on a.ElementsId equals b.ElementsId
                             join c in context.OilMeas on a.OilMeasId equals c.OilMeasId
                             where start < c.OilSampleTaken && c.OilSampleTaken < end
                             select (new 
                             {
                                 c.OilId,
                                 c.OilBottleCode,
                                 c.OilMeasType,
                                 c.OilSampleTaken,
                                 c.OilSampleAnalysed,
                                 c.OilMeasCellHours,
                                 c.OilMeasTestNo,
                                 c.TestRecordId,
                                 b.ElementsName,
                                 a.OilsampleValue
                             })
                             ).ToList();

                var qry1 = (from a in context.OilMeas
                           //where start < a.OilSampleTaken && a.OilSampleTaken < end
                           select (a));
                var qry2 = (from b in context.OilSample
                            where b.ElementsId == 1
                            select (b));

                var qry3 = (from a in qry1
                            join b in qry2 on a.OilMeasId equals b.OilMeasId
                            select (new
                            {
                                a.OilMeasId,
                                a.OilId,
                                a.OilBottleCode,
                                a.OilMeasType,
                                a.OilSampleTaken,
                                a.OilSampleAnalysed,
                                a.OilMeasCellHours,
                                a.OilMeasTestNo,
                                a.TestRecordId,
                                b.OilsampleValue
                            }));

                var results = (from a in qry1
                              join b in context.OilSample on a.OilMeasId equals b.OilMeasId
                              group b by b.OilMeasId into Group
                              select new
                              {
                                  Products = Group.Select(n => n)
                              }).ToList();

                /*var query1 = from order in qry1
                            join product in context.OilSample on order.OilMeasId equals product.OilMeasId
                            group order by order.OilMeasId into orderGroup
                            select new
                            {
                                CustID = orderGroup.Key,
                                ProductNames =
                                    orderGroup.Aggregate((a, b) =>
                                        new { CustID = a.OilMeasId, Products = (a.OilSample + ", " + b.OilSample) }).OilSampleValue
                            }
                            ;

                /*for (int n = 0;n < qry1.Count(); n++)
                {
                    var qry3 = from a in qry1[n]
                           join b in row on a.OilMeasId equals b.OilMeasId

                }
                foreach (var row in qry1)
                {
                    foreach (var el in qry2)
                    {
                        var qr3 = from a in row
                                  join b in el on row.OilMeasId equals el.OilMeasId
                                  select (new { a });
                    }
                    
                }*/

                var result = new ExpandoObject();
                AddProperty(result, "Oil ID", query[0].OilId);
                AddProperty(result,"Bottle Code", query[0].OilBottleCode);
                AddProperty(result,"Meas Type", query[0].OilMeasType);
                AddProperty(result,"Date Taken", query[0].OilSampleTaken);
                AddProperty(result,"Date Analysed", query[0].OilSampleAnalysed);
                AddProperty(result,"Cell Hours", query[0].OilMeasCellHours);

                var resultcollection = (ICollection<KeyValuePair<String, Object>>)result;
                var dict = new Dictionary<string, object>();
                var elementdata = new List<Tuple<string, decimal>>();

                dict.Add("Oil ID", query[0].OilId);
                dict.Add("Bottle Code", query[0].OilBottleCode);
                dict.Add("Meas Type", query[0].OilMeasType);
                dict.Add("Date Taken", query[0].OilSampleTaken);
                dict.Add("Date Analysed", query[0].OilSampleAnalysed);
                dict.Add("Cell Hours", query[0].OilMeasCellHours);

                foreach (var row in query)
                {
                    //elementdata.Add(Tuple.Create(row.ElementsName, row.OilsampleValue));
                    dict.Add(row.ElementsName.ToString(), row.OilsampleValue);
                }

                List<object> mylist = new List<object>();
                mylist.Add(dict.Values.ToList());

                var objlist = dict.Values.ToList();

                foreach (var kvp in dict)
                {
                    resultcollection.Add(kvp);
                }



                dynamic resultdynamic = result;

                /*dt.Rows.Add(
                    query[0].OilId,
                    query[0].OilBottleCode,
                    query[0].OilMeasType,
                    query[0].OilSampleTaken,
                    query[0].OilSampleAnalysed,
                    query[0].OilMeasCellHours,
                    query[0].OilMeasTestNo,
                    query[0].TestRecordId);

                foreach (var row in query)
                {
                    dt.Columns.Add(row.ElementsName);
                }
                foreach (var row in query)
                {
                    dt.Rows[0][row.ElementsName] = row.OilsampleValue;
                }

                List<DataRow> list = new List<DataRow>();
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr);
                }*/
                return query.ToList().ToDynamicList();

                //var results = context.OilSample
                //    .Select(a=> new
                //    {
                //        Value = a.OilsampleValue,
                //        Channel = context.OilSampleElements.Select(b=>b.ElementsName.ToString().Where(a => a..ElementsId = b.ElementsId)
                //    }
            }
        }
        public static void AddProperty(ExpandoObject expando, string propertyName, object propertyValue)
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