using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.TableUtils
{
    public class TableBuildSimple
    {
        // Pulls data from new (correct) table layout, using Oil sample data as first example
        public static List<dynamic> OilSelect(TestEngContext context, int locId, int? engId)
        {
            List<dynamic> OilSelections = new List<dynamic>();

            if (engId == null)
            {
                engId = 30;
            }

            DateTime _start = context.Eng
                .Where(a => a.EngId == engId)
                .Select(a => a.EngUpdated)
                .FirstOrDefault();

            int _engLoc = context.Eng
                .Where(a => a.EngId == engId)
                .Select(a => a.LocationTypeId)
                .FirstOrDefault();

            List<DateTime> _endList = context.Eng
                .Where(a => a.LocationTypeId == _engLoc)
                .Select(a => a.EngUpdated)
                .ToList();

            DateTime _end = DateTime.Now;
            foreach (DateTime _ends in _endList)
            {
                if (_ends < _end)
                {
                    if (_ends > _start)
                    {
                        _end = _ends.AddDays(-1);
                    }
                }
            }

            // Get test record Ids for engine
            List<int> testRecIds = context.TestRecord
                .Where(a => a.TestRecordUpdated < _start && a.TestRecordUpdated < _end && a.EngId == engId)
                .Select(a => a.TestRecordId)
                .ToList();

            // Get OilMeas Id's from testRecId field
            List<int> oilMeasIds = new List<int>();

            oilMeasIds.Add(1);

            foreach (int testRecId in testRecIds)
            {
                oilMeasIds.Add(context.OilMeas
                    .Where(a => a.TestRecordId == testRecId)
                    .Select(a => a.OilMeasId)
                    .FirstOrDefault());
            }


            foreach (int oilMeasId in oilMeasIds)
            {
                //var query = (from a in context.OilSample
                //             where a.OilMeasId == oilMeasId
                //             join b in context.OilSampleElements on a.ElementsId equals b.ElementsId
                //             join c in context.OilMeas on a.OilMeasId equals c.OilMeasId
                //             select new
                //             {
                //                 c.OilMeasId,
                //                 c.OilId,
                //                 c.OilBottleCode,
                //                 c.OilMeasType,
                //                 c.OilSampleTaken,
                //                 c.OilSampleAnalysed,
                //                 c.OilMeasCellHours,
                //                 c.OilMeasTestNo,
                //                 c.TestRecordId,
                //                 Channel = b.ElementsName.Trim(),
                //                 Value = a.OilsampleValue,

                //             }).ToList();

                var query = (from a in context.OilSample
                             where a.OilMeasId == oilMeasId
                             join b in context.OilSampleElements on a.ElementsId equals b.ElementsId
                             select new
                             {
                                 Channel = b.ElementsName.Trim(),
                                 Value = a.OilsampleValue,

                             }).ToList();

                var query2 = (from a in context.OilSample
                              join b in context.OilMeas on a.OilMeasId equals b.OilMeasId
                              select new
                              {
                                  b.OilMeasId,
                                  b.OilId,
                                  b.OilBottleCode,
                                  b.OilMeasType,
                                  b.OilSampleTaken,
                                  b.OilSampleAnalysed,
                                  b.OilMeasCellHours,
                                  b.OilMeasTestNo,
                                  b.TestRecordId,
                              }).FirstOrDefault();

                foreach (var _chan in query2)
                {

                }

                //  query.Append(query2);

                //var query = (from a in context.OilMeas
                //             where a.OilMeasId == oilMeasId
                //             join b in context.OilSample on a.OilMeasId equals b.OilMeasId
                //             join c in context.OilSampleElements on b.ElementsId equals c.ElementsId
                //             select new
                //             {
                //                 a.OilMeasId,
                //                 a.OilId,
                //                 a.OilBottleCode,
                //                 a.OilMeasType,
                //                 a.OilSampleTaken,
                //                 a.OilSampleAnalysed,
                //                 a.OilMeasCellHours,
                //                 a.OilMeasTestNo,
                //                 a.TestRecordId,
                //                 Values = (from d in context.OilSampleElements
                //                           select new
                //                           {
                //                               Channel = context.OilSampleElements.Where(e => e.ElementsId == b.ElementsId).Select(f => f.ElementsName).FirstOrDefault(),
                //                               Value = context.OilSample.Where(g => g.ElementsId == b.ElementsId).Select(h => h.OilsampleValue).FirstOrDefault()

                //                           }).ToList()
                //             }).ToList();
                OilSelections.Add(query);

                //var query = context.OilSample
                //    .Where(a=>a.OilMeasId==oilMeasId)
                //    .Select(a => new
                //    {
                //        Channel = context.OilSampleElements.Where(b=>b.ElementsId == a.ElementsId).Select(a=>a.ElementsName).FirstOrDefault(),
                //        Value = context.OilSample.Where(c)
                //    })
            }

            return OilSelections;
        }

        // Creates list from tableName to pull SQL data and return as Json-friendly array
        public static List<dynamic> JsonResult(string tableName = null)
        {
            // Instantiate variables
            List<TableColumn> columns = new List<TableColumn>();
            List<dynamic> tableData = new List<dynamic>();

            if (tableName != null)
            {
                if (tableName.Length > 2)
                {
                    tableName = tableName.Substring(0, 3).ToLower();
                }
                columns = TableColumnLists.VariableColumns(tableName);

                // Create SQL select statement
                string select = LINQStringBuilder.BuildSelect(columns);

                tableData = SqlQuery(tableName, select);
            }

            if (tableData.Count == 0)
            {
                tableData.Add("Please call with valid tableName");
            }




            return tableData;
        }

        // Gets data from database via TableSqlQuery
        private static List<dynamic> SqlQuery(string tableName, string select)
        {
            // Instantiate variables
            List<dynamic> tableData = new List<dynamic>();
            switch (tableName)
            {
                case "eng":
                    tableData = TableSqlQuery.QueryBasic<Eng>(select);
                    break;
                case "dyn":
                    tableData = TableSqlQuery.QueryBasic<Dyno>(select);
                    break;
                case "tur":
                    tableData = TableSqlQuery.QueryBasic<Turbo>(select);
                    break;
                case "cam":
                    tableData = TableSqlQuery.QueryBasic<Cam>(select);
                    break;
                case "hea":
                    tableData = TableSqlQuery.QueryBasic<Head>(select);
                    break;
                case "pis":
                    tableData = TableSqlQuery.QueryBasic<Piston>(select);
                    break;
                case "inj":
                    tableData = TableSqlQuery.QueryBasic<Inj>(select);
                    break;
                case "oil":
                    tableData = TableSqlQuery.QueryBasic<OilSample>(select);

                    tableData = EfChannelGetter<OilSampleElements>(tableData);

                    break;
                default:
                    break;
            }
            return tableData;
        }

        private static List<dynamic> EfChannelGetter<T>(List<dynamic> tableData)
        {
            // Instantiate variables
            List<dynamic> _tableData = new List<dynamic>();

            JsonResult stringedData = new JsonResult(tableData);



            foreach (JsonResult chanId in tableData)
            {

            }


            return _tableData;
        }
    }
}
