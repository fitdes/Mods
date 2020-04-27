using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;
using MODS.Utils.TableUtils;

namespace MODS.Utils.TableUtils
{
    public class TableParams
    {
        public string TableName { get; set; }
        public int EngineId { get; set; } = 0;
        public int Days { get; set; } = 0;
    }

    public class TableBuildSimple
    {
        class Engine
        {
            public int Id { get; set; }
            public string EngNo { get; set; }
            public string Description { get; set; }
            public string Project_Code { get; set; }
            public string Engine_Type { get; set; }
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

        public static List<dynamic> StandardTable(string tableName, int engId = 0)
        {
            // Convert to new system
            TableParams tableParams = new TableParams
            {
                TableName = tableName.ToLower(),
                EngineId = engId
            };
            return StandardTable(tableParams);
        }

        public static List<dynamic> StandardTable(TableParams tableParams)
        {
            List<dynamic> tableData = new List<dynamic>();

            switch (tableParams.TableName.ToLower())
            {
                case "boost":
                case "turbo":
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
                case "fuel":
                    tableData = FuelData();
                    break;
                case "dyno":
                    tableData = DynoList();
                    break;
                case "test_record_history":
                    tableData = TestRecordHistory(tableParams.EngineId);
                    break;
                case "oil_service":
                    tableData = OilServiceHistory(tableParams.EngineId);
                    break;
                case "engine_health_checks":
                    tableData = EngineHealthChecks(tableParams.EngineId);
                    break;
                case "oil_samples":
                    tableData = TableSqlQuery.OilSampleQuery(tableParams.EngineId);
                    break;
                case "test_cell_history":
                    tableData = TestCellHistory(tableParams.Days);
                    break;
                case "obi": // Oil Bottle Info
                    tableData = OilBottleInfo();
                    break;
                default:
                    break;
            }
            return tableData;
        }

        //private static List<dynamic> GetProject(int engId, List<dynamic> tableData)
        //{
        //    string project
        //}

        private static List<dynamic> DynoList()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query = context.Dyno
                    .Select(x => new
                    {
                        Id = x.DynoId,
                        Dyno_Updated = x.DynoUpdated,
                        Location = x.LocationTypeId,
                        Serviced = x.DynoServiced,
                        Dyno_Serial_Num = x.DynoType.DynoSn,
                        Manufacturer = x.DynoType.DynoManufacturer,
                        Model = x.DynoType.DynoModel,
                        Max_Power = x.DynoType.DynoMaxPower,
                        Max_Power_Speed = x.DynoType.DynoMaxPowerSpeed,
                        Max_Speed = x.DynoType.DynoMaxSpeed
                    });
                return query.ToList();
            }
        }

        private static List<dynamic> FuelData()
        {
            using (TestEngContext context = new TestEngContext())
            {
                IQueryable<dynamic> query1 = context.FuelType
                    .Select(x => new TableClasses.FuelCombined
                    {
                        Fuel_Tank = x.TankTypeId,
                        Date_Added = x.FuelTypeUpdated,
                        Fuel_Type = x.FuelType1,
                        Fuel_Blend_No = x.FuelBlendNo,
                        RON = x.Ron,
                        MON = x.Mon,
                        Density = x.Density,
                        Sulfur = x.Sulfur,
                        Ethanol = x.Ethanol,
                        Carbon = x.Carbon,
                        Hydrogen = x.Hydrogen,
                        Oxygen = x.Oxygen,
                        Gross_Cal_Val = x.GrossCalVal,
                        Net_Cal_Val = x.NetCalVal,
                        E70 = x.E70,
                        E100 = x.E100,
                        E150 = x.E150,
                        E180 = x.E180,
                        IBP = x.Ibp,
                        _10pc_Vol_Evap = x.VolEvap10,
                        _20pc_Vol_Evap = x.VolEvap20,
                        _30pc_Vol_Evap = x.VolEvap30,
                        _40pc_Vol_Evap = x.VolEvap40,
                        _50pc_Vol_Evap = x.VolEvap50,
                        _60pc_Vol_Evap = x.VolEvap60,
                        _70pc_Vol_Evap = x.VolEvap70,
                        _80pc_Vol_Evap = x.VolEvap80,
                        _90pc_Vol_Evap = x.VolEvap90,
                        _FBP = x.Fbp,
                        Residue = x.Residue,
                        Cetane_No = x.CetaneNo,
                        CFPP = x.Cfpp,
                        FAME_Content = x.FameContent
                    });


                IQueryable<dynamic> query2 = context.TankMeas
                    .Select(x => new TableClasses.FuelCombined
                    {
                        Fuel_Tank = x.TankTypeId,
                        Fuel_Type = x.NominalGrade,
                        RON = (decimal?)x.Ron,
                        MON = (decimal?)x.Mon,
                        Density = (decimal?)x.Density,
                        Sulfur = (decimal.TryParse(x.SulphurContent), out Sulfur),
                        Ethanol = (decimal?)(Convert.ToDouble(x.Ethanol)),
                        Carbon = (decimal?)x.Carbon,
                        Hydrogen = (decimal?)x.Hydrogen,
                        Oxygen = (decimal?)x.OxySubcontracted,
                        Gross_Cal_Val = (decimal?)x.GrossCalValue,
                        Net_Cal_Val = (decimal?)x.NetCalValue,
                        E70 = (decimal?)x.VapEvapPercent70Deg,
                        E100 = (decimal?)x.VapEvapPercent100Deg,
                        E150 = (decimal?)x.VapEvapPercent150Deg,
                        //E180 = (decimal?)(Convert.ToDouble(x.VapEvapPercent180Deg)) || '0',
                        IBP = (decimal?)x.InitialBoilingPoint,
                        _10pc_Vol_Evap = (decimal?)x.VapRecTemp10,
                        _20pc_Vol_Evap = (decimal?)x.VapRecTemp20,
                        _30pc_Vol_Evap = (decimal?)x.VapRecTemp30,
                        _40pc_Vol_Evap = (decimal?)x.VapRecTemp40,
                        _50pc_Vol_Evap = (decimal?)x.VapRecTemp50,
                        _60pc_Vol_Evap = (decimal?)x.VapRecTemp60,
                        _70pc_Vol_Evap = (decimal?)x.VapRecTemp70,
                        _80pc_Vol_Evap = (decimal?)x.VapRecTemp80,
                        _90pc_Vol_Evap = (decimal?)x.VapRecTemp90,
                        _FBP = (decimal?)x.FinalBoilingPoint,
                        Residue = (decimal?)x.Residue,
                        Delivered = (DateTime)x.DropDate,
                        Sampled = (DateTime)x.SampleDate,
                        Recovery = (decimal?)x.Recovery,
                        Nitrogen = (decimal?)(Convert.ToDouble(x.Nitrogen)),
                        Loss = (decimal?)x.Loss
                    });

            var query1List = query1.ToList();
            var query2List = query2.ToList();
            var query3 = query1List.Append(query2List);

            //IQueryable<dynamic> query = query1
            return query3.ToList();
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
                    Engine_Type = x.Project.EngineType,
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

    private static List<dynamic> TestCellHistory(int days = 0)
    {
        if (days == 0)
        {
            days = 9999;
        }
        using (TestEngContext context = new TestEngContext())
        {
            IQueryable<dynamic> query = context.CellChangelogV3
                .Where(x => x.Time > (DateTime.Now.AddDays(-days)))
                .Select(x => new
                {
                    Date = x.Time,
                    Test_Cell = x.LocationType.LocationType1,
                    Engineer = (x.Employee.LastName + ", " + x.Employee.FirstName),
                    Work_Type = x.CellWorkType.CellWorkType1,
                    Cell_Item = x.CellComponent.CellComponent1,
                    Activity = x.CellActivity.CellActivity1,
                    Channel_Number = x.CellChangeChannels.ChannelNumber,
                    Channel_Name = x.CellChangeChannels.ChannelName.ChannelName,
                    Mahle_Name = x.CellChangeChannels.NormName.NormName,
                    Channel_Type = x.CellChangeChannels.ChannelTypes.ChannelTypes1,
                    Channel_Updated = x.CellChangeChannels.Updated,
                    Proportional_Term = x.CellChangePid.Proportional,
                    Integral_Term = x.CellChangePid.Integral,
                    Derivative_Term = x.CellChangePid.Derivative,
                    Derivative_Time_Term = x.CellChangePid.DerivativeT,
                    X_Min_1 = x.CellChangePid.XMin1,
                    X_Max_1 = x.CellChangePid.XMax1,
                    Y_Min_1 = x.CellChangePid.YMin1,
                    Y_Max_1 = x.CellChangePid.YMax1,
                    X_Min_2 = x.CellChangePid.XMin2,
                    X_Max_2 = x.CellChangePid.XMax2,
                    Y_Min_2 = x.CellChangePid.YMin2,
                    Y_Max_2 = x.CellChangePid.YMax2,
                    P_Switch = x.CellChangePid.PidPswitch.PidSwitch1,
                    D_Switch = x.CellChangePid.PidDswitch.PidSwitch1,
                    Description = x.Description
                });
            return query.ToList();
        }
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
                    Oil_Hours = x.OilMeasCellHours,
                    Engine_Num = context.Eng.Where(z => context.TestRecord.Where(y => y.TestRecordId == x.TestRecordId).Select(y => y.EngId).FirstOrDefault() == z.EngId).Select(z => z.EngNumb),
                    Project_Code = context.Project.Where(a => context.Eng.Where(z => context.TestRecord.Where(y => y.TestRecordId == x.TestRecordId).Select(y => y.EngId).FirstOrDefault() == z.EngId).Select(z => z.ProjectId).FirstOrDefault() == a.ProjectId).Select(a => a.ProjectCode),
                    Employee_ID = x.EmployeeId,
                    Test_Record_ID = x.TestRecordId
                });

            return results.ToList();
        }
    }

}
}



