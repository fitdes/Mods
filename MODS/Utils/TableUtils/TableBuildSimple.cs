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

        public static List<dynamic> StandardTable(string tableName, int? engId = null)
        {
            // Instantiate variables

            List<dynamic> tableData = new List<dynamic>();

            switch (tableName)
            {
                case "boost":
                    tableData = Component_TurboTable();
                    break;
                case "cam":
                    tableData = Component_CamTable();
                    break;
                case "piston":
                    tableData = Component_PistonTable();
                    break;
                case "head":
                    tableData = Component_HeadTable();
                    break;
                case "injector":
                    tableData = Component_InjectorTable();
                    break;
                case "oil":
                    tableData = Component_OilTable();
                    break;
                case "coolant":
                    tableData = Component_CoolantTable();
                    break;
                case "engine":
                    tableData = Projects_Engine();
                    break;
                case "test_record_history":
                    tableData = TestRecordHistory((int)engId);
                    break;
                case "oil_service":
                    tableData = OilServiceHistory((int)engId);
                    break;
                case "engine_health_checks":
                    tableData = EngineHealthChecks((int)engId);
                    break;
                case "oil_samples":
                    tableData = OilSamples((int)engId);
                    break;
                default:
                    break;
            }
            return tableData;
        }

        class OilSample
        {

        }


        private static List<dynamic> OilSamples(int engId)
        {
            using (TestEngContext context = new TestEngContext())
            {
                List<int> testRecIds = context.TestRecord
                    .Where(a => a.EngId == engId)
                    .Select(a => a.TestRecordId)
                    .ToList();

                List<int> oilMeasId = context.OilMeas
                    .Where(x => testRecIds.Contains(x.TestRecordId))
                    .Select(x => x.OilMeasId)
                    .ToList();

                IQueryable<dynamic> testA = context.OilMeas
                    .Where(x => testRecIds.Contains(x.TestRecordId))
                    .Select(x => new
                    {
                        Oil_Meas_Type = x.OilMeasType,
                        Oil_Bottle_Code = x.OilBottleCode,
                        Sampled = x.OilSampleTaken,
                        Analysed = x.OilSampleAnalysed,
                        Cell_Hours = x.OilMeasCellHours,
                        Author = context.Employees.Where(e => e.EmployeeId == x.EmployeeId).Select(e => e.LastName + ", " + e.FirstName),
                        Value = context.OilSample.Where(c => c.OilMeasId == x.OilMeasId).Select(c => c.OilsampleValue),
                        Continue here on Monday 24 / 2 / 2020
                    });

                //IQueryable<dynamic> queryA = context.OilSample
                //    .Where(x => oilMeasId.Contains(x.OilMeasId))
                //    .Select(x => new
                //    {
                //        x.
                //    });

                IQueryable<dynamic> query = context.OilSampleElements
                    .Where(x => x.)

                return query.ToList();
            }
        }

        private static List<dynamic> EngineHealthChecks(int engId)
        {
            using (TestEngContext context = new TestEngContext())
            {
                List<int> testRecIds = context.TestRecord
                    .Where(x => x.EngId == engId)
                    .Select(x => x.TestRecordId)
                    .ToList();

                IQueryable<dynamic> query = context.EngHealth
                    .Where(x => testRecIds.Contains(x.TestRecordId))
                    .Select(x => x);

                return query.ToList();
            }
        }

        private static List<dynamic> OilServiceHistory(int engId)
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Oil
                    .Where(x => x.EngId == engId)
                    .Select(x => new
                    {
                        Test_No = x.OilTestNo,
                        Added_Grams = x.OilAdded,
                        Removed_Grams = x.OilRemoved,
                        Author = (x.Employee.LastName + ", " + x.Employee.FirstName),
                        Cell_Hours = x.OilCellHours
                    });
                return query.ToList();
            }
        }

        class Engine
        {
            public int Id { get; set; }
            public string EngNo { get; set; }
            public string Description { get; set; }
            public string Project_Code { get; set; }
            public int Location { get; set; }
            public string Author { get; set; }
            public DateTime Updated { get; set; }
            public string Type { get; set; }
            public int Cylinders { get; set; }
            public decimal Capacity { get; set; }
            public decimal Bore { get; set; }
            public decimal Stroke { get; set; }
            public decimal Crank_Offset { get; set; }
            public decimal? Crank_Throw { get; set; } = 0;
            public decimal Rod_Length { get; set; }
            public decimal? Comp_Ratio { get; set; } = 0;
        }

        private static List<dynamic> Projects_Engine()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Eng
                    .Select(x => new Engine
                    {
                        Id = x.EngId,
                        EngNo = x.EngNumb,
                        Description = x.EngDesc,
                        Project_Code = x.Project.ProjectCode,
                        Location = x.LocationTypeId,
                        Author = (x.Employee.LastName + ", " + x.Employee.FirstName),
                        Updated = x.EngUpdated,
                        Type = x.EngType.EngType1,
                        Cylinders = x.CylNo,
                        Capacity = x.Capacity,
                        Bore = x.Bore,
                        Stroke = x.Stroke,
                        Crank_Offset = x.CrankOffset,
                        Crank_Throw = x.CrankThrow,
                        Rod_Length = x.RodLength,
                        Comp_Ratio = x.Cr
                    });
                return query.ToList();
            }
        }

        class Component
        {
            public int Id { get; set; }
            public int Type_Id { get; set; }
            public DateTime Added { get; set; }
            public string Serial_No { get; set; }
            public string Man_Part_No { get; set; }
        }

        class TurboComp : Component
        {
            public string Cust_Part_No { get; set; }
            public string Style { get; set; }
            public string Manufacturer { get; set; }
        }

        class CamComp : Component
        {
            public string Description { get; set; }
            public string Type { get; set; }
        }

        class PistonComp : Component
        {
            public string Description { get; set; }
            public string Manufacturer { get; set; }
        }

        class HeadComp : Component
        {
            public string Manufacturer { get; set; }
            public string Description { get; set; }
        }

        class InjectorComp : Component
        {
            public string Manufacturer { get; set; }
            public string Type { get; set; }
        }

        private static List<dynamic> Component_CoolantTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.CoolantType
                    .Select(x => new
                    {
                        Id = x.CoolantTypeId,
                        Type = x.CoolantType1,
                        Product_Code = x.ProductCode,
                        Ratio = x.CoolantRatio
                    });
                return query.ToList();
            }
        }

        private static List<dynamic> Component_TurboTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Turbo
                    .Select(x => new TurboComp
                    {
                        Id = x.TurbId,
                        Type_Id = (int)x.TurbTypeId,
                        Manufacturer = x.TurbType.Manufacturer.Manufacturer1,
                        Style = x.TurbType.BoostingType.BoostingType1,
                        Man_Part_No = x.TurbType.ManufacturerPn,
                        Cust_Part_No = x.TurbType.CustomerPn,
                        Serial_No = x.TurbSn,
                        Added = x.TurbAdded
                    });
                return query.ToList();
            }
        }

        private static List<dynamic> Component_CamTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Cam
                    .Select(x => new CamComp
                    {
                        Id = x.CamId,
                        Type_Id = x.CamType.CamTypeId,
                        Type = x.CamType.CamType1,
                        Description = x.CamType.CamTypeDesc,
                        Man_Part_No = x.CamType.CamPartNo,
                        Serial_No = x.CamSn,
                        Added = x.CamAdded
                    });
                return query.ToList();
            }
        }

        private static List<dynamic> Component_PistonTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Piston
                    .Select(x => new PistonComp
                    {
                        Id = x.PistonId,
                        Type_Id = x.PistonType.PistonTypeId,
                        Manufacturer = x.PistonType.Manufacturer.Manufacturer1,
                        Description = x.PistonType.PistonTypeDesc,
                        Man_Part_No = x.PistonType.PistonPartNo,
                        Serial_No = x.PistonSn,
                        Added = x.PistonAdded
                    });
                return query.ToList();
            }
        }

        private static List<dynamic> Component_HeadTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Head
                    .Select(x => new HeadComp
                    {
                        Id = x.HeadId,
                        Type_Id = x.HeadType.HeadTypeId,
                        Manufacturer = x.HeadType.Manufacturer.Manufacturer1,
                        Description = x.HeadType.HeadTypeDesc,
                        Serial_No = x.HeadSn,
                        Man_Part_No = x.HeadType.HeadPartNo,
                        Added = x.HeadAdded
                    });
                return query.ToList();
            }
        }
        private static List<dynamic> Component_InjectorTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Inj
                    .Select(x => new InjectorComp
                    {
                        Id = x.InjId,
                        Type_Id = x.InjType.InjTypeId,
                        Manufacturer = x.InjType.Manufacturer.Manufacturer1,
                        Type = x.InjType.InjType1,
                        Serial_No = x.InjSn,
                        Man_Part_No = x.InjType.InjPartNo,
                        Added = x.InjAdded
                    });
                return query.ToList();
            }
        }

        private static List<dynamic> Component_OilTable()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.OilType
                    .Select(x => new
                    {
                        Id = x.OilTypeId,
                        Manufacturer = x.OilManufacturer,
                        Oil_Range = x.OilRange,
                        Oil_Grade = x.OilGrade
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

            return tableData;
        }

        private static List<dynamic> TestRecordHistory(int engId)
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.TestRecord
                    .Where(x => x.EngId == engId)
                    .Select(x => x);
                return query.ToList();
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
