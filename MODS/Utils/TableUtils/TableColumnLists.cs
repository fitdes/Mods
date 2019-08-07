using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
    public static class TableColumnLists
    {
        #region Eng
        public static List<TableColumn> engTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine_Number" },
            new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
			//can concatenate multiple column values together (with strings) in a single value --> add brackets around value, always specify a header name
			new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project_Code" },
            new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date_Updated" },
            new TableColumn { SqlColumnName = "EngType.EngType1", HeaderName = "Engine_Type" },
            new TableColumn { SqlColumnName = "CylNo", HeaderName = "Cylinder_Number" },
            new TableColumn { SqlColumnName = "Capacity" },
            new TableColumn { SqlColumnName = "Bore" },
            new TableColumn { SqlColumnName = "Stroke" },
            new TableColumn { SqlColumnName = "CrankOffset", HeaderName = "Crank_Offset" },
            new TableColumn { SqlColumnName = "CrankThrow", HeaderName = "Crank_Throw" },
            new TableColumn { SqlColumnName = "RodLength", HeaderName = "Rod_Length" },
            new TableColumn { SqlColumnName = "Cr", HeaderName = "Compression_Ratio" }
        };
        public static List<TableColumn> engEditTableColumns = new List<TableColumn>
        {
			//concatenate strings together to incorporate values into html --> make sure to convert int values to string when concatenating
			new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='EngineConfigurationForm/edt/\" + EngId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine_Number" },
            new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project_Code" },
            new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date_Updated" }
        };
        public static List<TableColumn> engUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='EngineConfigurationForm/upd/\" + EngId.ToString() + \"'>Update<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine_Number" },
            new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project_Code" },
            new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date_Updated" }
        };
        #endregion

        #region TestRecord
        public static List<TableColumn> testRecordColumns = new List<TableColumn> {
            new TableColumn { SqlColumnName = "TestTitle", HeaderName = "Title" },
            new TableColumn { SqlColumnName = "TestRecordDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "TestNo", HeaderName = "Test_Number" },
            new TableColumn { SqlColumnName = "WisNo", HeaderName = "WIS_Number" },
            new TableColumn { SqlColumnName = "CellHours", HeaderName = "Cell_Hours" },
            new TableColumn { SqlColumnName = "TestRecordUpdated", HeaderName = "Date" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Engineer" },
			//can do if statements (using ternary operator - condition ? true : false) inside linq queries!
			//QST is placeholder for ?
			new TableColumn { SqlColumnName = "(EngHealth.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Health_ChecksQST" },
            new TableColumn { SqlColumnName = "(OilMeas.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Oil_SamplesQST" },
            new TableColumn { SqlColumnName = "(Oil.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Oil_ServiceQST" }
        };
        public static List<TableColumn> testRecordEngHealthColumns = new List<TableColumn> {
            new TableColumn { SqlColumnName = "EngHealth.First().EngHealthDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "EngHealth.First().EngHealthTestNo", HeaderName = "Test_Number" },
            new TableColumn { SqlColumnName = "EngHealth.First().EngHealthUpdated", HeaderName = "Date" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond1", HeaderName = "Plug_Condition_1" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond2", HeaderName = "Plug_Condition_2" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond3", HeaderName = "Plug_Condition_3" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond4", HeaderName = "Plug_Condition_4" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond5", HeaderName = "Plug_Condition_5" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond6", HeaderName = "Plug_Condition_6" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond7", HeaderName = "Plug_Condition_7" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond8", HeaderName = "Plug_Condition_8" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond9", HeaderName = "Plug_Condition_9" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond10", HeaderName = "Plug_Condition_10" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond11", HeaderName = "Plug_Condition_11" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond12", HeaderName = "Plug_Condition_12" },
			//note that oBRK and cBRK are stand-ins for opening( and closing) brackets --> just using brackets leads to errors, placeholders are replaced after the query is complete
			new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl1", HeaderName = "Comp_Press_1_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl2", HeaderName = "Comp_Press_2_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl3", HeaderName = "Comp_Press_3_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl4", HeaderName = "Comp_Press_4_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl5", HeaderName = "Comp_Press_5_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl6", HeaderName = "Comp_Press_6_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl7", HeaderName = "Comp_Press_7_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl8", HeaderName = "Comp_Press_8_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl9", HeaderName = "Comp_Press_9_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl10", HeaderName = "Comp_Press_10_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl11", HeaderName = "Comp_Press_11_oBRKpsicBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl12", HeaderName = "Comp_Press_12_oBRKpsicBRK" },
			//PCT is placeholder for %
			new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl1", HeaderName = "Cyl_Leakage_1_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl2", HeaderName = "Cyl_Leakage_2_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl3", HeaderName = "Cyl_Leakage_3_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl4", HeaderName = "Cyl_Leakage_4_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl5", HeaderName = "Cyl_Leakage_5_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl6", HeaderName = "Cyl_Leakage_6_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl7", HeaderName = "Cyl_Leakage_7_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl8", HeaderName = "Cyl_Leakage_8_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl9", HeaderName = "Cyl_Leakage_9_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl10", HeaderName = "Cyl_Leakage_10_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl11", HeaderName = "Cyl_Leakage_11_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl12", HeaderName = "Cyl_Leakage_12_oBRKPCTcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap1", HeaderName = "Plug_Gap_1_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap2", HeaderName = "Plug_Gap_2_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap3", HeaderName = "Plug_Gap_3_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap4", HeaderName = "Plug_Gap_4_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap5", HeaderName = "Plug_Gap_5_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap6", HeaderName = "Plug_Gap_6_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap7", HeaderName = "Plug_Gap_7_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap8", HeaderName = "Plug_Gap_8_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap9", HeaderName = "Plug_Gap_9_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap10", HeaderName = "Plug_Gap_10_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap11", HeaderName = "Plug_Gap_11_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap12", HeaderName = "Plug_Gap_12_oBRKmmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque1", HeaderName = "Plug_Fit_Torque_1_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque2", HeaderName = "Plug_Fit_Torque_2_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque3", HeaderName = "Plug_Fit_Torque_3_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque4", HeaderName = "Plug_Fit_Torque_4_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque5", HeaderName = "Plug_Fit_Torque_5_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque6", HeaderName = "Plug_Fit_Torque_6_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque7", HeaderName = "Plug_Fit_Torque_7_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque8", HeaderName = "Plug_Fit_Torque_8_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque9", HeaderName = "Plug_Fit_Torque_9_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque10", HeaderName = "Plug_Fit_Torque_10_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque11", HeaderName = "Plug_Fit_Torque_11_oBRKNmcBRK" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque12", HeaderName = "Plug_Fit_Torque_12_oBRKNmcBRK" }
        };  //it's a big one...
        public static List<TableColumn> testRecordOilSamplesColumns = new List<TableColumn> {
			//cell hours
			new TableColumn { SqlColumnName = "OilMeas.First().OilMeasNo", HeaderName = "Sample_1_No" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasType", HeaderName = "Sample_1_Type" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasTestNo", HeaderName = "Sample_1_Test_No" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasUpdated", HeaderName = "Sample_1_Date" },
            new TableColumn { SqlColumnName = "(OilMeas.First().Employee.LastName + \", \" + OilMeas.First().Employee.FirstName)",
                HeaderName = "Sample_1_Author" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasCellHours", HeaderName = "Sample_1_Cell_Hours_oBRKHourscBRK" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasTimeTaken", HeaderName = "Sample_1_Time_Taken_oBRKHourscBRK" },
			//add conditional check first for second oil sample
			//can use ToList()[n] to access nth element of list of entities --> make sure to check whether n exists before accessing it
			//if you want an empty cell where a value doesn't exist, but type is not nullable --> convert to string and use empty string or null
			new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasNo.ToString() : \"\"", HeaderName = "Sample_2_No" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasType : \"\"", HeaderName = "Sample_2_Type" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasTestNo.ToString() : \"\"", HeaderName = "Sample_2_Test_No" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasUpdated.ToString() : \"\"", HeaderName = "Sample_2_Date" },
			//use .Skip(n) to get nth element in ICollection --> brings through related entities while ToList()[n] doesn't
			//--> avoid using as much as possible because it's very very slow --> only use when accessing related tables/entities
			new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? (OilMeas.Skip(1).First().Employee.LastName + \", \" + " +
                "OilMeas.Skip(1).First().Employee.FirstName) : \"\"", HeaderName = "Sample_2_Author" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasCellHours.ToString() : \"\"",
                HeaderName = "Sample_2_Cell_Hours_oBRKHourscBRK" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasTimeTaken.ToString() : \"\"",
                HeaderName = "Sample_2_Time_Taken_oBRKHourscBRK" }
        };
        public static List<TableColumn> testRecordOilServiceColumns = new List<TableColumn> {
            new TableColumn { SqlColumnName = "Oil.First().OilTestNo", HeaderName = "Test_No" },
            new TableColumn { SqlColumnName = "Oil.First().OilAdded", HeaderName = "Quantity_Added_oBRKgcBRK" },
            new TableColumn { SqlColumnName = "Oil.First().OilRemoved", HeaderName = "Quantity_Removed_oBRKgcBRK" },
            new TableColumn { SqlColumnName = "(Oil.First().Employee.LastName + \", \" + Oil.First().Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "Oil.First().OilCellHours", HeaderName = "Cell_Hours_oBRKHourscBRK" },
        };
        #endregion

        #region Turbo
        public static List<TableColumn> turboEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewBoost/edt/\" + TurbId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "TurbType.BoostingType.BoostingType1", HeaderName = "Boosting_Type" },
            new TableColumn { SqlColumnName = "TurbType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "TurbType.CustomerPn", HeaderName = "Customer_Part_No" },
            new TableColumn { SqlColumnName = "TurbType.ManufacturerPn", HeaderName = "Manufacturer_Part_No" },
            new TableColumn { SqlColumnName = "TurbSn", HeaderName = "Serial_No" },
            new TableColumn { SqlColumnName = "TurbAdded", HeaderName = "Date_Updated" }
        };
        public static List<TableColumn> turboUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewBoost/upd/\" + TurbTypeId.ToString() + \"'>Create<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "BoostingType.BoostingType1", HeaderName = "Boosting_Type" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "CustomerPn", HeaderName = "Customer_Part_No" },
            new TableColumn { SqlColumnName = "ManufacturerPn", HeaderName = "Manufacturer_Part_No" }
        };
        #endregion

        #region Cam
        public static List<TableColumn> camEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewCam/edt/\" + CamId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "CamType.CamType1", HeaderName = "Cam_Type" },
            new TableColumn { SqlColumnName = "CamType.CamTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "CamType.CamPartNo", HeaderName = "Part_No" },
            new TableColumn { SqlColumnName = "CamSn", HeaderName = "Serial_No" },
            new TableColumn { SqlColumnName = "CamAdded", HeaderName = "Date_Updated" }
        };
        public static List<TableColumn> camUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewCam/upd/\" + CamTypeId.ToString() + \"'>Create<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "CamType1", HeaderName = "Cam_Type" },
            new TableColumn { SqlColumnName = "CamTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "CamPartNo", HeaderName = "Part_No" }
        };
        #endregion

        #region Head
        public static List<TableColumn> headEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewHead/edt/\" + HeadId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "HeadType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "HeadType.HeadTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "HeadType.HeadPartNo", HeaderName = "Part_No" },
            new TableColumn { SqlColumnName = "HeadSn", HeaderName = "Serial_No" },
            new TableColumn { SqlColumnName = "HeadAdded", HeaderName = "Date_Updated" }
        };
        public static List<TableColumn> headUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewHead/upd/\" + HeadTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "HeadTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "HeadPartNo", HeaderName = "Part_No" }
        };
        #endregion

        #region Piston
        public static List<TableColumn> pistonEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewPiston/edt/\" + PistonId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "PistonType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "PistonType.PistonTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "PistonType.PistonPartNo", HeaderName = "Part_No" },
            new TableColumn { SqlColumnName = "PistonSn", HeaderName = "Serial_No" },
            new TableColumn { SqlColumnName = "PistonAdded", HeaderName = "Date_Updated" }
        };
        public static List<TableColumn> pistonUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewPiston/upd/\" + PistonTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "PistonTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "PistonPartNo", HeaderName = "Part_No" }
        };
        #endregion

        #region Injector
        public static List<TableColumn> injectorEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewInjector/edt/\" + InjId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "InjType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "InjType.InjType1", HeaderName = "Injector_Type" },
            new TableColumn { SqlColumnName = "InjType.InjPartNo", HeaderName = "Part_No" },
            new TableColumn { SqlColumnName = "InjSn", HeaderName = "Serial_No" },
            new TableColumn { SqlColumnName = "InjAdded", HeaderName = "Date_Updated" }
        };
        public static List<TableColumn> injectorUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewInjector/upd/\" + InjTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "InjType1", HeaderName = "Injector_Type" },
            new TableColumn { SqlColumnName = "InjPartNo", HeaderName = "Part_No" }
        };
        #endregion

        #region Oil
        public static List<TableColumn> oilTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewOil/edt/\" + OilTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "OilManufacturer", HeaderName = "Oil_Manufacturer" },
            new TableColumn { SqlColumnName = "OilRange", HeaderName = "Oil_Range" },
            new TableColumn { SqlColumnName = "OilGrade", HeaderName = "Oil_Grade" }
        };
        #endregion

        #region Fuel
        public static List<TableColumn> fuelTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='FuelData_Selector/upd/\" + FuelTypeId.ToString() + \"'>View<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "tankTypeId", HeaderName= "Fuel_Tank" },
            new TableColumn { SqlColumnName = "fuelTypeUpdated", HeaderName= "Date_Added" },
            new TableColumn { SqlColumnName = "fuelType1", HeaderName= "Fuel_Type" },
            new TableColumn { SqlColumnName = "fuelBlendNo", HeaderName= "Fuel_Blend_No"},
            new TableColumn { SqlColumnName = "ron", HeaderName= "RON"},
            new TableColumn { SqlColumnName = "mon", HeaderName= "MON"},
            new TableColumn { SqlColumnName = "density", HeaderName= "Density"},
            new TableColumn { SqlColumnName = "sulfur", HeaderName= "Sulfur"},
            new TableColumn { SqlColumnName = "ethanol", HeaderName= "Ethanol"},
            new TableColumn { SqlColumnName = "carbon", HeaderName= "Carbon"},
            new TableColumn { SqlColumnName = "hydrogen", HeaderName= "Hydrogen"},
            new TableColumn { SqlColumnName = "oxygen", HeaderName= "Oxygen"},
            new TableColumn { SqlColumnName = "grossCalVal", HeaderName= "Gross_Cal_Val"},
            new TableColumn { SqlColumnName = "netCalVal", HeaderName= "Net_Cal_Val"},
            new TableColumn { SqlColumnName = "e70", HeaderName= "E70"},
            new TableColumn { SqlColumnName = "e100", HeaderName= "E100"},
            new TableColumn { SqlColumnName = "e150", HeaderName= "E150"},
            new TableColumn { SqlColumnName = "e180", HeaderName= "E180"},
            new TableColumn { SqlColumnName = "ibp", HeaderName= "IBP"},
            new TableColumn { SqlColumnName = "volEvap10", HeaderName= "_10pc_Vol_Evap"},
            new TableColumn { SqlColumnName = "volEvap20", HeaderName= "_20pc_Vol_Evap"},
            new TableColumn { SqlColumnName = "volEvap30", HeaderName= "_30pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "volEvap40", HeaderName= "_40pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "volEvap50", HeaderName= "_50pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "volEvap60", HeaderName= "_60pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "volEvap70", HeaderName= "_70pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "volEvap80", HeaderName= "_80pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "volEvap90", HeaderName= "_90pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "fbp", HeaderName= "FBP"},
            new TableColumn { SqlColumnName = "residue", HeaderName= "Residue"},
            new TableColumn { SqlColumnName = "cetaneNo",HeaderName= "Cetane_No" },
            new TableColumn { SqlColumnName = "cfpp", HeaderName= "CFPP"},
            new TableColumn { SqlColumnName = "fameContent",HeaderName= "FAME_Content" }
        };
        #endregion

        #region Coolant
        public static List<TableColumn> coolantTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewCoolant/edt/\" + CoolantTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "CoolantType1", HeaderName = "Coolant_Type" },
            new TableColumn { SqlColumnName = "ProductCode", HeaderName = "Product_Code" }
        };

        public static List<TableColumn> Type { get; internal set; }
        #endregion

        #region Legacy fuel
        public static List<TableColumn> fuelTableColumnsLegacy = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "tankTypeId", HeaderName= "Fuel_Tank" },
            new TableColumn { SqlColumnName = "nominalGrade", HeaderName= "Fuel_Type" },
            new TableColumn { SqlColumnName = "dropDate", HeaderName= "Date_Delivered" },
            new TableColumn { SqlColumnName = "sampleDate", HeaderName= "Date_Sampled" },
            new TableColumn { SqlColumnName = "ron", HeaderName= "RON" },
            new TableColumn { SqlColumnName = "mon", HeaderName= "MON" },
            new TableColumn { SqlColumnName = "carbon", HeaderName= "Carbon" },
            new TableColumn { SqlColumnName = "hydrogen", HeaderName= "Hydrogen" },
            new TableColumn { SqlColumnName = "density", HeaderName= "Density" },
            new TableColumn { SqlColumnName = "initialBoilingPoint", HeaderName= "IBP" },
            new TableColumn { SqlColumnName = "vapRecTemp10", HeaderName= "_10pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp20", HeaderName= "_20pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp30", HeaderName= "_30pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp40", HeaderName= "_40pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp50", HeaderName= "_50pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp60", HeaderName= "_60pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp70", HeaderName= "_70pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp80", HeaderName= "_80pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "vapRecTemp90", HeaderName= "_90pc_Vol_Evap" },
            new TableColumn { SqlColumnName = "finalBoilingPoint", HeaderName= "FBP" },
            new TableColumn { SqlColumnName = "vapEvapPercent70Deg", HeaderName= "E70" },
            new TableColumn { SqlColumnName = "vapEvapPercent100Deg", HeaderName= "E100" },
            new TableColumn { SqlColumnName = "vapEvapPercent150Deg", HeaderName= "E150" },
            new TableColumn { SqlColumnName = "vapEvapPercent180Deg", HeaderName= "E180" },
            new TableColumn { SqlColumnName = "recovery", HeaderName= "Recovery" },
            new TableColumn { SqlColumnName = "residue", HeaderName= "Residue" },
            new TableColumn { SqlColumnName = "loss", HeaderName= "Loss" },
            new TableColumn { SqlColumnName = "oxySubcontracted", HeaderName= "Oxygen" },
            new TableColumn { SqlColumnName = "Nitrogen", HeaderName= "Nitrogen" },
            new TableColumn { SqlColumnName = "Ethanol", HeaderName= "Ethanol" },
            new TableColumn { SqlColumnName = "netCalValue", HeaderName= "Net_Cal_Val" },
            new TableColumn { SqlColumnName = "grossCalValue", HeaderName= "Gross_Cal_Val" },
            new TableColumn { SqlColumnName = "sulphurContent", HeaderName= "Sulfur" }
        };
        #endregion




    }
}