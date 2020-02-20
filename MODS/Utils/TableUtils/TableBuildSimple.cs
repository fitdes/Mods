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

        public static List<dynamic> StandardTable(string tableName)
        {
            // Instantiate variables

            List<dynamic> tableData = new List<dynamic>();

            // Component Menu items:
            // var tables = ["boost", "cam", "piston", "head", "injector", "oil", "coolant"];
            switch (tableName)
            {
                case "boost":
                    //    IQueryable<dynamic> query = context.TurbType
                    //.Select(x => x);
                    //    tableData = query.ToList();
                    //tableData = JsonResult("tur");
                    tableData = Component_TurboTable();
                    // cols:
                    //ColumnMaker("turbId", "Id"),
                    //ColumnMaker("TurbType.BoostingType.BoostingType1", "Boosting Type"),
                    //ColumnMaker("TurbType.Manufacturer.Manufacturer1", "Manufacturer"),
                    //ColumnMaker("TurbType.CustomerPn", "Customer Part No"),
                    //ColumnMaker("TurbType.ManufacturerPn", "Manufacturer Part No"),
                    //ColumnMaker("TurbSn", "Serial No"),
                    //ColumnMaker("TurbAdded", "Date Updated")

                    break;
                default:
                    break;

                    //tableData = Component_TurboTypeTable(); // JsonResult("tur");
            }
            return tableData;
        }

        class TurboComponent
        {
            public int Id { get; set; }
            public int Type_Id { get; set; }
            public string Manufacturer { get; set; }
            public string Style { get; set; }
            public string Manufacturer_Part_No { get; set; }
            public string Cust_Part_No { get; set; }
            public string Serial_No { get; set; }
            public DateTime Turbo_Added { get; set; }
        }


        private static List<dynamic> Component_TurboTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Turbo
                    .Select(x => new TurboComponent
                    {
                        Id = x.TurbId,
                        Type_Id = (int)x.TurbTypeId,
                        Manufacturer = x.TurbType.Manufacturer.Manufacturer1,
                        Style = x.TurbType.BoostingType.BoostingType1,
                        Manufacturer_Part_No = x.TurbType.ManufacturerPn,
                        Cust_Part_No = x.TurbType.CustomerPn,
                        Serial_No = x.TurbSn,
                        Turbo_Added = x.TurbAdded
                    });

                return query.ToList();
            }
        }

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
            List<dynamic> tableData = new List<dynamic>();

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
                case "coo":
                    tableData = TableSqlQuery.QueryBasic<CoolantType>(select);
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
