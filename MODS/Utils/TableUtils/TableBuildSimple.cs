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
        // Creates list from tableName to pull SQL data and return as Json-friendly array
        public static List<dynamic> JsonResult(string tableName = null, int? engId = null)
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

                switch (tableName)
                {
                    case "trh":
                        tableData = TestRecordHistory((int)engId);
                        break;
                    case "ehc":
                        tableData = EngineHealthRecords((int)engId);
                        break;
                    case "osp":
                        tableData = TableSqlQuery.OilSampleQuery((int)engId);
                        break;
                    case "obi": // Oil Bottle Info
                        tableData = OilBottleInfo();
                        break;
                    default:
                        columns = TableColumnLists.VariableColumns(tableName);
                        // Create SQL select statement
                        string select = LINQStringBuilder.BuildSelect(columns);

                        tableData = SqlQuery(tableName, select);
                        break;
                };
            }

            if (tableData.Count == 0)
            {
                // tableData.Add("NO DATA");
            }
            return tableData;
        }

        private static List<dynamic> TestRecordHistory(int engId)
        {
            List<dynamic> tableData = new List<dynamic>();

            // If table = Engine Health Record then get testRecordId list from testRecord table using engId
            using (TestEngContext context = new TestEngContext())
            {
                List<int> testRecIds = context.TestRecord
                    .Where(x => x.EngId == engId)
                    .Select(x => x.TestRecordId).ToList();

                IQueryable<dynamic> query = context.TestRecord
                    .Where(x => testRecIds.Contains(x.TestRecordId));

                List<dynamic> results = query.ToList();

                return results;
            }
        }

        private static List<dynamic> EngineHealthRecords(int engId)
        {
            // If table = Engine Health Record then get testRecordId list from testRecord table using engId
            using (TestEngContext context = new TestEngContext())
            {
                List<int> testRecIds = context.TestRecord
                    .Where(x => x.EngId == engId)
                    .Select(x => x.TestRecordId).ToList();

                List<int> engHealthIds = context.EngHealth
                    .Where(x => testRecIds.Contains(x.TestRecordId))
                    .Select(x => x.EngHealthId).ToList();

                IQueryable<dynamic> query = context.EngHealth
                    .Where(x => engHealthIds.Contains(x.EngHealthId));

                List<dynamic> results = query.ToList();

                return results;
            }
        }

        private static List<dynamic> OilBottleInfo()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> results = context.OilMeas
                    .Select(x => new
                    {
                        Analysed = x.OilSampleAnalysed == null ? "NO" : "YES",
                        Bottle_Code = x.OilBottleCode,
                        Test_Type = x.OilMeasType,
                        Oil_ID = x.OilId,
                        Test_No = x.OilMeasTestNo,
                        Date_Taken = x.OilSampleTaken.ToString(),
                        Date_Analysed = x.OilSampleAnalysed.ToString(),
                        Cell_Hours = x.OilMeasCellHours,
                        Employee_ID = x.EmployeeId,
                        Test_Record_ID = x.TestRecordId
                    });

                return results.ToList();
            }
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
                    break;
                case "trh":
                    tableData = TableSqlQuery.QueryBasic<TestRecord>(select);
                    break;
                case "ehc":
                    tableData = TableSqlQuery.QueryBasic<TestRecord>(select);
                    break;
                case "osp":
                    tableData = TableSqlQuery.OilSampleQuery(Convert.ToInt16(select));
                    break;
                case "osv":

                    break;
                default:
                    break;
            }
            return tableData;
        }
    }
}
