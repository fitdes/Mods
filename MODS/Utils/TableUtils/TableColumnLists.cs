using System.Collections.Generic;


namespace MODS.Utils.TableUtils
{
    public static class TableColumnLists
    {
        public static List<TableColumn> VariableColumns(string table)
        {
            // Primarily used for generating residency plot columns
            List<TableColumn> columns = new List<TableColumn>();
            switch (table)
            {
                case "eng":
                case "Engine":
                    columns.AddRange(engResTableColumns);
                    break;
                case "dyn":
                    columns.AddRange(dynoResColumns);
                    break;
                case "turbo":
                case "tur":
                    columns.AddRange(turboResColumns);
                    break;
                case "cam":
                case "Cam":
                    columns.AddRange(camResColumns);
                    break;
                case "head":
                case "hea":
                    columns.AddRange(headResColumns);
                    break;
                case "piston":
                case "pis":
                    columns.AddRange(pistonResColumns);
                    break;
                case "injector":
                case "inj":
                    columns.AddRange(injectorResColumns);
                    break;
                case "oil":
                    columns.AddRange(oilSampleColumns);
                    break;
                case "trh":
                    columns.AddRange(testRecordColumns);
                    columns.Add(ColumnMaker("engId", "Id"));
                    break;
                case "coo":
                    columns.AddRange(coolantTypeColumns);
                    break;
                case "ehc":
                    columns.AddRange(testRecordEngHealthColumnsBasic);
                    //      columns.Add(ColumnMaker("engId", "Id"));
                    break;
                case "osp":

                    columns.Add(ColumnMaker("engId", "Id"));
                    break;
                case "osv":
                    columns.AddRange(testRecordOilServiceColumns);
                    columns.Add(ColumnMaker("engId", "Id"));
                    break;
                default:

                    break;
            }
            return columns;
        }

        #region Column generator
        private static TableColumn ColumnMaker(string SqlColumnName, string HeaderName = null)
        {
            if (HeaderName == null)
            {
                HeaderName = SqlColumnName;
            }
            return new TableColumn { SqlColumnName = SqlColumnName, HeaderName = HeaderName };
        }
        #endregion

        #region Eng
        public static List<TableColumn> engTableColumns = new List<TableColumn>
        {
            ColumnMaker("EngNumb", "Engine Number" ),
            ColumnMaker("EngDesc", "Description" ),
			//can concatenate multiple column values together (with strings) in a single value --> add brackets around value, always specify a header name
			ColumnMaker("(Project.ProjectCode + \" \" + Project.EngineType)", "Project Code" ),
            ColumnMaker("LocationType.LocationType1", "Location" ),
            ColumnMaker("(Employee.LastName + \", \" + Employee.FirstName)", "Author" ),
            ColumnMaker("EngUpdated", "Date Updated" ),
            ColumnMaker("EngType.EngType1", "Engine Type" ),
            ColumnMaker("CylNo", "Cylinder Number" ),
            ColumnMaker("Capacity" ),
            ColumnMaker("Bore" ),
            ColumnMaker("Stroke" ),
            ColumnMaker("CrankOffset", "Crank Offset" ),
            ColumnMaker("CrankThrow", "Crank Throw" ),
            ColumnMaker("RodLength", "Rod Length" ),
            ColumnMaker("Cr", "Compression Ratio" )
        };

        public static List<TableColumn> engEditTableColumns = new List<TableColumn>
        {
			//concatenate strings together to incorporate values into html --> make sure to convert int values to string when concatenating
			ColumnMaker("(\"<a class='formTableLink' href='EngineConfigurationForm/edt/\" + EngId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("EngNumb", "Engine Number" ),
            ColumnMaker("EngDesc", "Description" ),
            ColumnMaker("(Project.ProjectCode + \" \" + Project.EngineType)", "Project Code" ),
            ColumnMaker("LocationType.LocationType1", "Location" ),
            ColumnMaker("(Employee.LastName + \", \" + Employee.FirstName)", "Author" ),
            ColumnMaker("EngUpdated", "Date Updated" )
        };
        public static List<TableColumn> engUpdateTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='EngineConfigurationForm/upd/\" + EngId.ToString() + \"'>Update<a />\")",
                 "Link" ),
            ColumnMaker("EngNumb", "Engine Number" ),
            ColumnMaker("EngDesc", "Description" ),
            ColumnMaker("(Project.ProjectCode + \" \" + Project.EngineType)", "Project Code" ),
            ColumnMaker("LocationType.LocationType1", "Location" ),
            ColumnMaker("(Employee.LastName + \", \" + Employee.FirstName)", "Author" ),
            ColumnMaker("EngUpdated", "Date Updated" )
        };
        public static List<TableColumn> engResTableColumns = new List<TableColumn>
        {
            ColumnMaker("engId", "Id" ),
            ColumnMaker("EngNumb", "Engine Number" ),
            ColumnMaker("EngDesc", "Description" ),
			//can concatenate multiple column values together (with strings) in a single value --> add brackets around value, always specify a header name
			ColumnMaker("(Project.ProjectCode + \" \" + Project.EngineType)", "Project Code" ),
            ColumnMaker("LocationType.LocationType1", "Location" ),
            ColumnMaker("(Employee.LastName + \", \" + Employee.FirstName)", "Author" ),
            ColumnMaker("EngUpdated", "Date Updated" ),
            ColumnMaker("EngType.EngType1", "Engine Type" ),
            ColumnMaker("CylNo", "Cylinder Number" ),
            ColumnMaker("Capacity" ),
            ColumnMaker("Bore" ),
            ColumnMaker("Stroke" ),
            ColumnMaker("CrankOffset", "Crank Offset" ),
            ColumnMaker("CrankThrow", "Crank Throw" ),
            ColumnMaker("RodLength", "Rod Length" ),
            ColumnMaker("Cr", "Compression Ratio" )
        };

        #endregion

        #region TestRecord
        public static List<TableColumn> testRecordColumns = new List<TableColumn> {
            ColumnMaker("TestTitle", "Title" ),
            ColumnMaker("TestRecordDesc", "Description" ),
            ColumnMaker("TestNo", "Test Number" ),
            ColumnMaker("WisNo", "WIS Number" ),
            ColumnMaker("CellHours", "Cell Hours" ),
            ColumnMaker("TestRecordUpdated", "Date" ),
            ColumnMaker("(Employee.LastName + \", \" + Employee.FirstName)", "Engineer" ),
			//can do if statements (using ternary operator - condition ? true : false) inside linq queries!
			//? is placeholder for ?
			ColumnMaker("(EngHealth.Count > 0 ? \"Yes\" : \"No\")", "Health Checks?" ),
            ColumnMaker("(OilMeas.Count > 0 ? \"Yes\" : \"No\")", "Oil Samples?" ),
            ColumnMaker("(Oil.Count > 0 ? \"Yes\" : \"No\")", "Oil Service?" )
        };
        public static List<TableColumn> testRecordEngHealthColumns = new List<TableColumn> {
            ColumnMaker("EngHealth.First().EngHealthDesc", "Description" ),
            ColumnMaker("EngHealth.First().EngHealthTestNo", "Test Number" ),
            ColumnMaker("EngHealth.First().EngHealthUpdated", "Date" ),
            ColumnMaker("EngHealth.First().PlugCond1", "Plug Condition 1" ),
            ColumnMaker("EngHealth.First().PlugCond2", "Plug Condition 2" ),
            ColumnMaker("EngHealth.First().PlugCond3", "Plug Condition 3" ),
            ColumnMaker("EngHealth.First().PlugCond4", "Plug Condition 4" ),
            ColumnMaker("EngHealth.First().PlugCond5", "Plug Condition 5" ),
            ColumnMaker("EngHealth.First().PlugCond6", "Plug Condition 6" ),
            ColumnMaker("EngHealth.First().PlugCond7", "Plug Condition 7" ),
            ColumnMaker("EngHealth.First().PlugCond8", "Plug Condition 8" ),
            ColumnMaker("EngHealth.First().PlugCond9", "Plug Condition 9" ),
            ColumnMaker("EngHealth.First().PlugCond10", "Plug Condition 10" ),
            ColumnMaker("EngHealth.First().PlugCond11", "Plug Condition 11" ),
            ColumnMaker("EngHealth.First().PlugCond12", "Plug Condition 12" ),
			//note that ( and ) are stand-ins for opening( and closing) brackets --> just using brackets leads to errors, placeholders are replaced after the query is complete
			ColumnMaker("EngHealth.First().CompressCyl1", "Comp Press 1 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl2", "Comp Press 2 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl3", "Comp Press 3 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl4", "Comp Press 4 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl5", "Comp Press 5 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl6", "Comp Press 6 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl7", "Comp Press 7 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl8", "Comp Press 8 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl9", "Comp Press 9 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl10", "Comp Press 10 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl11", "Comp Press 11 (psi)" ),
            ColumnMaker("EngHealth.First().CompressCyl12", "Comp Press 12 (psi)" ),
			//% is placeholder for %
			ColumnMaker("EngHealth.First().LeakCyl1", "Cyl Leakage 1 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl2", "Cyl Leakage 2 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl3", "Cyl Leakage 3 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl4", "Cyl Leakage 4 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl5", "Cyl Leakage 5 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl6", "Cyl Leakage 6 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl7", "Cyl Leakage 7 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl8", "Cyl Leakage 8 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl9", "Cyl Leakage 9 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl10", "Cyl Leakage 10 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl11", "Cyl Leakage 11 (%)" ),
            ColumnMaker("EngHealth.First().LeakCyl12", "Cyl Leakage 12 (%)" ),
            ColumnMaker("EngHealth.First().PlugGap1", "Plug Gap 1 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap2", "Plug Gap 2 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap3", "Plug Gap 3 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap4", "Plug Gap 4 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap5", "Plug Gap 5 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap6", "Plug Gap 6 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap7", "Plug Gap 7 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap8", "Plug Gap 8 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap9", "Plug Gap 9 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap10", "Plug Gap 10 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap11", "Plug Gap 11 (mm)" ),
            ColumnMaker("EngHealth.First().PlugGap12", "Plug Gap 12 (mm)" ),
            ColumnMaker("EngHealth.First().PlugTorque1", "Plug Fit Torque 1 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque2", "Plug Fit Torque 2 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque3", "Plug Fit Torque 3 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque4", "Plug Fit Torque 4 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque5", "Plug Fit Torque 5 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque6", "Plug Fit Torque 6 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque7", "Plug Fit Torque 7 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque8", "Plug Fit Torque 8 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque9", "Plug Fit Torque 9 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque10", "Plug Fit Torque 10 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque11", "Plug Fit Torque 11 (Nm)" ),
            ColumnMaker("EngHealth.First().PlugTorque12", "Plug Fit Torque 12 (Nm)" )
        };  //it's a big one...
        public static List<TableColumn> testRecordEngHealthColumnsBasic = new List<TableColumn> {
            ColumnMaker("EngHealthDesc", "Description" ),
            ColumnMaker("EngHealthTestNo", "Test Number" ),
            ColumnMaker("EngHealthUpdated", "Date" ),
            ColumnMaker("PlugCond1", "Plug Condition 1" ),
            ColumnMaker("PlugCond2", "Plug Condition 2" ),
            ColumnMaker("PlugCond3", "Plug Condition 3" ),
            ColumnMaker("PlugCond4", "Plug Condition 4" ),
            ColumnMaker("PlugCond5", "Plug Condition 5" ),
            ColumnMaker("PlugCond6", "Plug Condition 6" ),
            ColumnMaker("PlugCond7", "Plug Condition 7" ),
            ColumnMaker("PlugCond8", "Plug Condition 8" ),
            ColumnMaker("PlugCond9", "Plug Condition 9" ),
            ColumnMaker("PlugCond10", "Plug Condition 10" ),
            ColumnMaker("PlugCond11", "Plug Condition 11" ),
            ColumnMaker("PlugCond12", "Plug Condition 12" ),
			//note that ( and ) are stand-ins for opening( and closing) brackets --> just using brackets leads to errors, placeholders are replaced after the query is complete
			ColumnMaker("CompressCyl1", "Comp Press 1 (psi)" ),
            ColumnMaker("CompressCyl2", "Comp Press 2 (psi)" ),
            ColumnMaker("CompressCyl3", "Comp Press 3 (psi)" ),
            ColumnMaker("CompressCyl4", "Comp Press 4 (psi)" ),
            ColumnMaker("CompressCyl5", "Comp Press 5 (psi)" ),
            ColumnMaker("CompressCyl6", "Comp Press 6 (psi)" ),
            ColumnMaker("CompressCyl7", "Comp Press 7 (psi)" ),
            ColumnMaker("CompressCyl8", "Comp Press 8 (psi)" ),
            ColumnMaker("CompressCyl9", "Comp Press 9 (psi)" ),
            ColumnMaker("CompressCyl10", "Comp Press 10 (psi)" ),
            ColumnMaker("CompressCyl11", "Comp Press 11 (psi)" ),
            ColumnMaker("CompressCyl12", "Comp Press 12 (psi)" ),
			//% is placeholder for %
			ColumnMaker("LeakCyl1", "Cyl Leakage 1 (%)" ),
            ColumnMaker("LeakCyl2", "Cyl Leakage 2 (%)" ),
            ColumnMaker("LeakCyl3", "Cyl Leakage 3 (%)" ),
            ColumnMaker("LeakCyl4", "Cyl Leakage 4 (%)" ),
            ColumnMaker("LeakCyl5", "Cyl Leakage 5 (%)" ),
            ColumnMaker("LeakCyl6", "Cyl Leakage 6 (%)" ),
            ColumnMaker("LeakCyl7", "Cyl Leakage 7 (%)" ),
            ColumnMaker("LeakCyl8", "Cyl Leakage 8 (%)" ),
            ColumnMaker("LeakCyl9", "Cyl Leakage 9 (%)" ),
            ColumnMaker("LeakCyl10", "Cyl Leakage 10 (%)" ),
            ColumnMaker("LeakCyl11", "Cyl Leakage 11 (%)" ),
            ColumnMaker("LeakCyl12", "Cyl Leakage 12 (%)" ),
            ColumnMaker("PlugGap1", "Plug Gap 1 (mm)" ),
            ColumnMaker("PlugGap2", "Plug Gap 2 (mm)" ),
            ColumnMaker("PlugGap3", "Plug Gap 3 (mm)" ),
            ColumnMaker("PlugGap4", "Plug Gap 4 (mm)" ),
            ColumnMaker("PlugGap5", "Plug Gap 5 (mm)" ),
            ColumnMaker("PlugGap6", "Plug Gap 6 (mm)" ),
            ColumnMaker("PlugGap7", "Plug Gap 7 (mm)" ),
            ColumnMaker("PlugGap8", "Plug Gap 8 (mm)" ),
            ColumnMaker("PlugGap9", "Plug Gap 9 (mm)" ),
            ColumnMaker("PlugGap10", "Plug Gap 10 (mm)" ),
            ColumnMaker("PlugGap11", "Plug Gap 11 (mm)" ),
            ColumnMaker("PlugGap12", "Plug Gap 12 (mm)" ),
            ColumnMaker("PlugTorque1", "Plug Fit Torque 1 (Nm)" ),
            ColumnMaker("PlugTorque2", "Plug Fit Torque 2 (Nm)" ),
            ColumnMaker("PlugTorque3", "Plug Fit Torque 3 (Nm)" ),
            ColumnMaker("PlugTorque4", "Plug Fit Torque 4 (Nm)" ),
            ColumnMaker("PlugTorque5", "Plug Fit Torque 5 (Nm)" ),
            ColumnMaker("PlugTorque6", "Plug Fit Torque 6 (Nm)" ),
            ColumnMaker("PlugTorque7", "Plug Fit Torque 7 (Nm)" ),
            ColumnMaker("PlugTorque8", "Plug Fit Torque 8 (Nm)" ),
            ColumnMaker("PlugTorque9", "Plug Fit Torque 9 (Nm)" ),
            ColumnMaker("PlugTorque10", "Plug Fit Torque 10 (Nm)" ),
            ColumnMaker("PlugTorque11", "Plug Fit Torque 11 (Nm)" ),
            ColumnMaker("PlugTorque12", "Plug Fit Torque 12 (Nm)" )
        };  //it's a big one...
        public static List<TableColumn> testRecordOilSamplesColumns = new List<TableColumn> {
			//cell hours
			ColumnMaker("OilMeas.First().OilMeasNo", "Sample 1 No" ),
            ColumnMaker("OilMeas.First().OilMeasType", "Sample 1 Type" ),
            ColumnMaker("OilMeas.First().OilMeasTestNo", "Sample 1 Test No" ),
            ColumnMaker("OilMeas.First().OilMeasUpdated", "Sample 1 Date" ),
            ColumnMaker("(OilMeas.First().Employee.LastName + \", \" + OilMeas.First().Employee.FirstName)",
                 "Sample 1 Author" ),
            ColumnMaker("OilMeas.First().OilMeasCellHours", "Sample 1 Cell Hours (Hours)" ),
            ColumnMaker("OilMeas.First().OilMeasTimeTaken", "Sample 1 Time Taken (Hours)" ),
			//add conditional check first for second oil sample
			//can use ToList()[n] to access nth element of list of entities --> make sure to check whether n exists before accessing it
			//if you want an empty cell where a value doesn't exist, but type is not nullable --> convert to string and use empty string or null
			ColumnMaker("OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasNo.ToString() : \"\"", "Sample 2 No" ),
            ColumnMaker("OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasType : \"\"", "Sample 2 Type" ),
            ColumnMaker("OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasTestNo.ToString() : \"\"", "Sample 2 Test No" ),
            ColumnMaker("OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasUpdated.ToString() : \"\"", "Sample 2 Date" ),
			//use .Skip(n) to get nth element in ICollection --> brings through related entities while ToList()[n] doesn't
			//--> avoid using as much as possible because it's very very slow --> only use when accessing related tables/entities
			ColumnMaker("OilMeas.Count > 1 ? (OilMeas.Skip(1).First().Employee.LastName + \", \" + " +
                "OilMeas.Skip(1).First().Employee.FirstName) : \"\"", "Sample 2 Author" ),
            ColumnMaker("OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasCellHours.ToString() : \"\"",
                 "Sample 2 Cell Hours (Hours)" ),
            ColumnMaker("OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasTimeTaken.ToString() : \"\"",
                 "Sample 2 Time Taken (Hours)" )
        };
        public static List<TableColumn> testRecordOilSamplesColumnsQR = new List<TableColumn> {
			//cell hours
            ColumnMaker("OilMeas.First().OilId","Oil Id"),
            ColumnMaker("OilMeas.First().OilMeasType","Meas Type"),
            ColumnMaker("OilMeas.First().OilMeasTestNo","Test No"),
            ColumnMaker("OilMeas.First().OilSampleTaken","Date Taken"),
            ColumnMaker("OilMeas.First().OilSampleAnalysed","Date Analysed"),
            ColumnMaker("OilMeas.First().OilBottleCode","QR Code"),
            ColumnMaker("OilMeas.First().OilMeasCellHours","Cell Hours (Hours)"),
            ColumnMaker("OilMeas.First().employeeId","Employee ID")
        };
        public static List<TableColumn> testRecordOilServiceColumns = new List<TableColumn> {
            ColumnMaker("Oil.First().OilTestNo", "Test No" ),
            ColumnMaker("Oil.First().OilAdded", "Quantity Added (g)" ),
            ColumnMaker("Oil.First().OilRemoved", "Quantity Removed (g)" ),
            ColumnMaker("(Oil.First().Employee.LastName + \", \" + Oil.First().Employee.FirstName)", "Author" ),
            ColumnMaker("Oil.First().OilCellHours", "Cell Hours (Hours)" ),
        };

        #endregion

        #region Turbo
        public static List<TableColumn> turboColumns = new List<TableColumn>
        {
            ColumnMaker("TurbType.BoostingType.BoostingType1", "Boosting Type" ),
            ColumnMaker("TurbType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("TurbType.CustomerPn", "Customer Part No" ),
            ColumnMaker("TurbType.ManufacturerPn", "Manufacturer Part No" ),
            ColumnMaker("TurbSn", "Serial No" ),
            ColumnMaker("TurbAdded", "Date Updated" )
        };
        public static List<TableColumn> turboEditTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewBoost/edt/\" + TurbId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("TurbType.BoostingType.BoostingType1", "Boosting Type" ),
            ColumnMaker("TurbType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("TurbType.CustomerPn", "Customer Part No" ),
            ColumnMaker("TurbType.ManufacturerPn", "Manufacturer Part No" ),
            ColumnMaker("TurbSn", "Serial No" ),
            ColumnMaker("TurbAdded", "Date Updated" )
        };
        public static List<TableColumn> turboUpdateTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewBoost/upd/\" + TurbTypeId.ToString() + \"'>Create<a />\")",
                 "Link" ),
            ColumnMaker("BoostingType.BoostingType1", "Boosting Type" ),
            ColumnMaker("Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("CustomerPn", "Customer Part No" ),
            ColumnMaker("ManufacturerPn", "Manufacturer Part No" )
        };
        public static List<TableColumn> turboResColumns = new List<TableColumn>
        {
            ColumnMaker("turbId", "Id"),
            ColumnMaker("TurbType.BoostingType.BoostingType1", "Boosting Type" ),
            ColumnMaker("TurbType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("TurbType.CustomerPn", "Customer Part No" ),
            ColumnMaker("TurbType.ManufacturerPn", "Manufacturer Part No" ),
            ColumnMaker("TurbSn", "Serial No" ),
            ColumnMaker("TurbAdded", "Date Updated" )
        };
        #endregion

        #region Cam
        public static List<TableColumn> camColumns = new List<TableColumn>
        {
            ColumnMaker("CamType.CamType1", "Cam Type" ),
            ColumnMaker("CamType.CamTypeDesc", "Description" ),
            ColumnMaker("CamType.CamPartNo", "Part No" ),
            ColumnMaker("CamSn", "Serial No" ),
            ColumnMaker("CamAdded", "Date Updated" )
        };
        public static List<TableColumn> camEditTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewCam/edt/\" + CamId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("CamType.CamType1", "Cam Type" ),
            ColumnMaker("CamType.CamTypeDesc", "Description" ),
            ColumnMaker("CamType.CamPartNo", "Part No" ),
            ColumnMaker("CamSn", "Serial No" ),
            ColumnMaker("CamAdded", "Date Updated" )
        };
        public static List<TableColumn> camUpdateTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewCam/upd/\" + CamTypeId.ToString() + \"'>Create<a />\")",
                 "Link" ),
            ColumnMaker("CamType1", "Cam Type" ),
            ColumnMaker("CamTypeDesc", "Description" ),
            ColumnMaker("CamPartNo", "Part No" )
        };
        public static List<TableColumn> camResColumns = new List<TableColumn>
        {
            ColumnMaker("CamId","Id"),
            ColumnMaker("CamType.CamType1", "Cam Type" ),
            ColumnMaker("CamType.CamTypeDesc", "Description" ),
            ColumnMaker("CamType.CamPartNo", "Part No" ),
            ColumnMaker("CamSn", "Serial No" ),
            ColumnMaker("CamAdded", "Date Updated" )
        };
        #endregion

        #region Head
        public static List<TableColumn> headColumns = new List<TableColumn>
        {
            ColumnMaker("HeadType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("HeadType.HeadTypeDesc", "Description" ),
            ColumnMaker("HeadType.HeadPartNo", "Part No" ),
            ColumnMaker("HeadSn", "Serial No" ),
            ColumnMaker("HeadAdded", "Date Updated" )
        };
        public static List<TableColumn> headEditTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewHead/edt/\" + HeadId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("HeadType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("HeadType.HeadTypeDesc", "Description" ),
            ColumnMaker("HeadType.HeadPartNo", "Part No" ),
            ColumnMaker("HeadSn", "Serial No" ),
            ColumnMaker("HeadAdded", "Date Updated" )
        };
        public static List<TableColumn> headUpdateTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewHead/upd/\" + HeadTypeId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("HeadTypeDesc", "Description" ),
            ColumnMaker("HeadPartNo", "Part No" )
        };
        public static List<TableColumn> headResColumns = new List<TableColumn>
        {
            ColumnMaker("headId", "Id" ),
            ColumnMaker("HeadType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("HeadType.HeadTypeDesc", "Description" ),
            ColumnMaker("HeadType.HeadPartNo", "Part No" ),
            ColumnMaker("HeadSn", "Serial No" ),
            ColumnMaker("HeadAdded", "Date Updated" )
        };
        #endregion

        #region Piston
        public static List<TableColumn> pistonColumns = new List<TableColumn>
        {
            ColumnMaker("PistonType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("PistonType.PistonTypeDesc", "Description" ),
            ColumnMaker("PistonType.PistonPartNo", "Part No" ),
            ColumnMaker("PistonSn", "Serial No" ),
            ColumnMaker("PistonAdded", "Date Updated" )
        };
        public static List<TableColumn> pistonEditTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewPiston/edt/\" + PistonId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("PistonType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("PistonType.PistonTypeDesc", "Description" ),
            ColumnMaker("PistonType.PistonPartNo", "Part No" ),
            ColumnMaker("PistonSn", "Serial No" ),
            ColumnMaker("PistonAdded", "Date Updated" )
        };
        public static List<TableColumn> pistonUpdateTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewPiston/upd/\" + PistonTypeId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("PistonTypeDesc", "Description" ),
            ColumnMaker("PistonPartNo", "Part No" )
        };
        public static List<TableColumn> pistonResColumns = new List<TableColumn>
        {
            ColumnMaker("pistonId", "Id"),
            ColumnMaker("PistonType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("PistonType.PistonTypeDesc", "Description" ),
            ColumnMaker("PistonType.PistonPartNo", "Part No" ),
            ColumnMaker("PistonSn", "Serial No" ),
            ColumnMaker("PistonAdded", "Date Updated" )
        };
        #endregion

        #region Injector
        public static List<TableColumn> injectorColumns = new List<TableColumn>
        {
            ColumnMaker("InjType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("InjType.InjType1", "Injector Type" ),
            ColumnMaker("InjType.InjPartNo", "Part No" ),
            ColumnMaker("InjSn", "Serial No" ),
            ColumnMaker("InjAdded", "Date Updated" )
        };
        public static List<TableColumn> injectorEditTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewInjector/edt/\" + InjId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("InjType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("InjType.InjType1", "Injector Type" ),
            ColumnMaker("InjType.InjPartNo", "Part No" ),
            ColumnMaker("InjSn", "Serial No" ),
            ColumnMaker("InjAdded", "Date Updated" )
        };
        public static List<TableColumn> injectorUpdateTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewInjector/upd/\" + InjTypeId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("InjType1", "Injector Type" ),
            ColumnMaker("InjPartNo", "Part No" )
        };
        public static List<TableColumn> injectorResColumns = new List<TableColumn>
        {
            ColumnMaker("injId", "Id" ),
            ColumnMaker("InjType.Manufacturer.Manufacturer1", "Manufacturer" ),
            ColumnMaker("InjType.InjType1", "Injector Type" ),
            ColumnMaker("InjType.InjPartNo", "Part No" ),
            ColumnMaker("InjSn", "Serial No" ),
            ColumnMaker("InjAdded", "Date Updated" )
        };
        #endregion

        #region Oil
        public static List<TableColumn> oilTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewOil/edt/\" + OilTypeId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("OilManufacturer", "Oil Manufacturer" ),
            ColumnMaker("OilRange", "Oil Range" ),
            ColumnMaker("OilGrade", "Oil Grade" )
        };

        public static List<TableColumn> oilSampleColumns = new List<TableColumn>
        {
            ColumnMaker("OilMeasID","Oil Measure Id"),
            ColumnMaker("ElementsId", "Element Id"),
            ColumnMaker("OilsampleValue", "Value")
        };

        #endregion

        #region Coolant
        public static List<TableColumn> coolantTableColumns = new List<TableColumn>
        {
            ColumnMaker("(\"<a class='formTableLink' href='NewCoolant/edt/\" + CoolantTypeId.ToString() + \"'>Edit<a />\")",
                 "Link" ),
            ColumnMaker("CoolantType1", "Coolant Type" ),
            ColumnMaker("ProductCode", "Product Code" )
        };
        public static List<TableColumn> coolantTypeColumns = new List<TableColumn>
        {

            ColumnMaker("CoolantType1", "Coolant Type" ),
            ColumnMaker("CoolantRatio", "Coolant Ratio" ),
            ColumnMaker("ProductCode", "Product Code" )
        };
        public static List<TableColumn> Type { get; internal set; }
        #endregion



        #region Fuel
        public static List<TableColumn> fuelTableColumns = new List<TableColumn>
        {
            //ColumnMaker("(\"<a class='formTableLink' href='FuelData Selector/upd/\" + FuelTypeId.ToString() + \"'>View<a />\")",
            //     "Link" ),
            ColumnMaker("tankTypeId","Fuel Tank" ),
            ColumnMaker("fuelTypeUpdated","Date Added" ),
            ColumnMaker("fuelType1","Fuel Type" ),
            ColumnMaker("fuelBlendNo","Fuel Blend No"),
            ColumnMaker("ron","RON"),
            ColumnMaker("mon","MON"),
            ColumnMaker("density","Density"),
            ColumnMaker("sulfur","Sulfur"),
            ColumnMaker("ethanol","Ethanol"),
            ColumnMaker("carbon","Carbon"),
            ColumnMaker("hydrogen","Hydrogen"),
            ColumnMaker("oxygen","Oxygen"),
            ColumnMaker("grossCalVal","Gross Cal Val"),
            ColumnMaker("netCalVal","Net Cal Val"),
            ColumnMaker("e70","E70"),
            ColumnMaker("e100","E100"),
            ColumnMaker("e150","E150"),
            ColumnMaker("e180","E180"),
            ColumnMaker("ibp","IBP"),
            ColumnMaker("volEvap10"," 10pc Vol Evap"),
            ColumnMaker("volEvap20"," 20pc Vol Evap"),
            ColumnMaker("volEvap30"," 30pc Vol Evap"),
            ColumnMaker("volEvap40"," 40pc Vol Evap"),
            ColumnMaker("volEvap50"," 50pc Vol Evap"),
            ColumnMaker("volEvap60"," 60pc Vol Evap"),
            ColumnMaker("volEvap70"," 70pc Vol Evap"),
            ColumnMaker("volEvap80"," 80pc Vol Evap"),
            ColumnMaker("volEvap90"," 90pc Vol Evap"),
            ColumnMaker("fbp","FBP"),
            ColumnMaker("residue","Residue"),
            ColumnMaker("cetaneNo","Cetane No"),
            ColumnMaker("cfpp","CFPP"),
            ColumnMaker("fameContent","FAME Content")
        };
        #endregion

        #region Legacy fuel
        public static List<TableColumn> fuelTableColumnsLegacy = new List<TableColumn>
        {
            ColumnMaker("tankTypeId","Fuel Tank"),
            ColumnMaker("nominalGrade","Fuel Type"),
            ColumnMaker("dropDate","Date Delivered"),
            ColumnMaker("sampleDate","Date Sampled"),
            ColumnMaker("ron","RON"),
            ColumnMaker("mon","MON"),
            ColumnMaker("carbon","Carbon"),
            ColumnMaker("hydrogen","Hydrogen"),
            ColumnMaker("density","Density"),
            ColumnMaker("initialBoilingPoint","IBP"),
            ColumnMaker("vapRecTemp10"," 10pc Vol Evap"),
            ColumnMaker("vapRecTemp20"," 20pc Vol Evap"),
            ColumnMaker("vapRecTemp30"," 30pc Vol Evap"),
            ColumnMaker("vapRecTemp40"," 40pc Vol Evap"),
            ColumnMaker("vapRecTemp50"," 50pc Vol Evap"),
            ColumnMaker("vapRecTemp60"," 60pc Vol Evap"),
            ColumnMaker("vapRecTemp70"," 70pc Vol Evap"),
            ColumnMaker("vapRecTemp80"," 80pc Vol Evap"),
            ColumnMaker("vapRecTemp90"," 90pc Vol Evap"),
            ColumnMaker("finalBoilingPoint","FBP"),
            ColumnMaker("vapEvapPercent70Deg","E70"),
            ColumnMaker("vapEvapPercent100Deg","E100"),
            ColumnMaker("vapEvapPercent150Deg","E150"),
            ColumnMaker("vapEvapPercent180Deg","E180"),
            ColumnMaker("recovery","Recovery"),
            ColumnMaker("residue","Residue"),
            ColumnMaker("loss","Loss"),
            ColumnMaker("oxySubcontracted","Oxygen"),
            ColumnMaker("Nitrogen","Nitrogen"),
            ColumnMaker("Ethanol","Ethanol"),
            ColumnMaker("netCalValue","Net Cal Val"),
            ColumnMaker("grossCalValue","Gross Cal Val"),
            ColumnMaker("sulphurContent","Sulfur")
        };
        #endregion

        #region Dyno
        public static List<TableColumn> dynoColumns = new List<TableColumn>
        {
            ColumnMaker("dynoUpdated","Dyno Updated"),
            ColumnMaker("locationTypeId","Location"),
            ColumnMaker("dynoServiced","Serviced"),
            ColumnMaker("DynoType.dynoSn","Dyno Serial Num"),
            ColumnMaker("DynoType.dynoManufacturer","Manufacturer"),
            ColumnMaker("DynoType.dynoModel", "Model"),
            ColumnMaker("DynoType.dynoMaxPower","Max Power"),
            ColumnMaker("DynoType.dynoMaxPowerSpeed","Max Power Speed"),
            ColumnMaker("DynoType.dynoMaxSpeed","Max Speed")
        };
        public static List<TableColumn> dynoResColumns = new List<TableColumn>
        {
            ColumnMaker("dynoId","Id"),
            ColumnMaker("dynoUpdated","Dyno Updated"),
            ColumnMaker("locationTypeId","Location"),
            ColumnMaker("dynoServiced","Serviced"),
            ColumnMaker("DynoType.dynoSn","Dyno Serial Num"),
            ColumnMaker("DynoType.dynoManufacturer","Manufacturer"),
            ColumnMaker("DynoType.dynoModel", "Model"),
            ColumnMaker("DynoType.dynoMaxPower","Max Power"),
            ColumnMaker("DynoType.dynoMaxPowerSpeed","Max Power Speed"),
            ColumnMaker("DynoType.dynoMaxSpeed","Max Speed")
        };
        #endregion

        #region Testcell changelog
        public static List<TableColumn> testCellChangelog = new List<TableColumn>
        {
            ColumnMaker("time","Date"),
            ColumnMaker("locationType.locationType1","Test Cell"),
            ColumnMaker("(Employee.LastName + \", \" + Employee.FirstName)","Engineer"),
            ColumnMaker("cellWorkType.cellWorkType1","Work Type"),
            ColumnMaker("cellComponent.cellComponent1","Cell Item"),
            ColumnMaker("cellActivity.cellActivity1","Activity"),
            ColumnMaker("cellChangeChannels.channelNumber","Channel Number"),
            ColumnMaker("cellChangeChannels.channelName.channelName", "Channel Name"),
            ColumnMaker("cellChangeChannels.normName.normName", "Mahle Name"),
            ColumnMaker("cellChangeChannels.channelTypes.channelTypes1", "Channel Type"),
            ColumnMaker("cellChangeChannels.updated", "Channel Updated"),
            ColumnMaker("cellChangePID.proportional","Proportional Term"),
            ColumnMaker("cellChangePID.integral","Integral Term"),
            ColumnMaker("cellChangePID.derivative","Derivative Term"),
            ColumnMaker("cellChangePID.derivativeT","Derivative Time Term"),
            ColumnMaker("cellChangePID.xMin1", "xMin1"),
            ColumnMaker("cellChangePID.xMax1", "xMax1"),
            ColumnMaker("cellChangePID.yMin1", "yMin1"),
            ColumnMaker("cellChangePID.yMax1", "yMax1"),
            ColumnMaker("cellChangePID.xMin2", "xMin2"),
            ColumnMaker("cellChangePID.xMax2", "xMax2"),
            ColumnMaker("cellChangePID.yMin2", "yMin2"),
            ColumnMaker("cellChangePID.yMax2", "yMax2"),
            ColumnMaker("cellChangePID.pidPSwitch.pidSwitch1","P Switch"),
            ColumnMaker("cellChangePID.pidDSwitch.pidSwitch1","D Switch"),
            ColumnMaker("description","Description")
        };
        #endregion
    }
}