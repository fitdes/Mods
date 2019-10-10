using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
    public static class TableColumnLists
    {
        public static List<TableColumn> VariableColumns(string table)
        {
            List<TableColumn> columns = new List<TableColumn>();
            switch (table)
            {
                case "eng":
                case "Engine":
                    columns.AddRange(engTableColumns);
                    break;
                case "turbo":
                    columns.AddRange(turboColumns);
                    break;
                case "cam":
                case "Cam":
                    columns.AddRange(camColumns);
                    break;
                case "head":
                    columns.AddRange(headColumns);
                    break;
                case "piston":
                    columns.AddRange(pistonColumns);
                    break;
                case "injector":
                    columns.AddRange(injectorColumns);
                    break;
                default:

                    break;
            }
            //columns.Insert(0, new TableColumn
            //{
            //    SqlColumnName = "(\"<a class='formTableLink' href='EngineConfigurationForm/upd/\" + EngId.ToString() + \"'>Update<a />\")",
            //    HeaderName = "Plot"
            //});
            return columns;
        }

        #region Eng
        public static List<TableColumn> engTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine Number" },
            new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
			//can concatenate multiple column values together (with strings) in a single value --> add brackets around value, always specify a header name
			new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project Code" },
            new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date Updated" },
            new TableColumn { SqlColumnName = "EngType.EngType1", HeaderName = "Engine Type" },
            new TableColumn { SqlColumnName = "CylNo", HeaderName = "Cylinder Number" },
            new TableColumn { SqlColumnName = "Capacity" },
            new TableColumn { SqlColumnName = "Bore" },
            new TableColumn { SqlColumnName = "Stroke" },
            new TableColumn { SqlColumnName = "CrankOffset", HeaderName = "Crank Offset" },
            new TableColumn { SqlColumnName = "CrankThrow", HeaderName = "Crank Throw" },
            new TableColumn { SqlColumnName = "RodLength", HeaderName = "Rod Length" },
            new TableColumn { SqlColumnName = "Cr", HeaderName = "Compression Ratio" }
        };
        public static List<TableColumn> engEditTableColumns = new List<TableColumn>
        {
			//concatenate strings together to incorporate values into html --> make sure to convert int values to string when concatenating
			new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='EngineConfigurationForm/edt/\" + EngId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine Number" },
            new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project Code" },
            new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> engUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='EngineConfigurationForm/upd/\" + EngId.ToString() + \"'>Update<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "EngNumb", HeaderName = "Engine Number" },
            new TableColumn { SqlColumnName = "EngDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "(Project.ProjectCode + \" \" + Project.EngineType)", HeaderName = "Project Code" },
            new TableColumn { SqlColumnName = "LocationType.LocationType1", HeaderName = "Location" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "EngUpdated", HeaderName = "Date Updated" }
        };
        #endregion

        #region TestRecord
        public static List<TableColumn> testRecordColumns = new List<TableColumn> {
            new TableColumn { SqlColumnName = "TestTitle", HeaderName = "Title" },
            new TableColumn { SqlColumnName = "TestRecordDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "TestNo", HeaderName = "Test Number" },
            new TableColumn { SqlColumnName = "WisNo", HeaderName = "WIS Number" },
            new TableColumn { SqlColumnName = "CellHours", HeaderName = "Cell Hours" },
            new TableColumn { SqlColumnName = "TestRecordUpdated", HeaderName = "Date" },
            new TableColumn { SqlColumnName = "(Employee.LastName + \", \" + Employee.FirstName)", HeaderName = "Engineer" },
			//can do if statements (using ternary operator - condition ? true : false) inside linq queries!
			//? is placeholder for ?
			new TableColumn { SqlColumnName = "(EngHealth.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Health Checks?" },
            new TableColumn { SqlColumnName = "(OilMeas.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Oil Samples?" },
            new TableColumn { SqlColumnName = "(Oil.Count > 0 ? \"Yes\" : \"No\")", HeaderName = "Oil Service?" }
        };
        public static List<TableColumn> testRecordEngHealthColumns = new List<TableColumn> {
            new TableColumn { SqlColumnName = "EngHealth.First().EngHealthDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "EngHealth.First().EngHealthTestNo", HeaderName = "Test Number" },
            new TableColumn { SqlColumnName = "EngHealth.First().EngHealthUpdated", HeaderName = "Date" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond1", HeaderName = "Plug Condition 1" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond2", HeaderName = "Plug Condition 2" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond3", HeaderName = "Plug Condition 3" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond4", HeaderName = "Plug Condition 4" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond5", HeaderName = "Plug Condition 5" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond6", HeaderName = "Plug Condition 6" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond7", HeaderName = "Plug Condition 7" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond8", HeaderName = "Plug Condition 8" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond9", HeaderName = "Plug Condition 9" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond10", HeaderName = "Plug Condition 10" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond11", HeaderName = "Plug Condition 11" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugCond12", HeaderName = "Plug Condition 12" },
			//note that ( and ) are stand-ins for opening( and closing) brackets --> just using brackets leads to errors, placeholders are replaced after the query is complete
			new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl1", HeaderName = "Comp Press 1 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl2", HeaderName = "Comp Press 2 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl3", HeaderName = "Comp Press 3 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl4", HeaderName = "Comp Press 4 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl5", HeaderName = "Comp Press 5 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl6", HeaderName = "Comp Press 6 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl7", HeaderName = "Comp Press 7 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl8", HeaderName = "Comp Press 8 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl9", HeaderName = "Comp Press 9 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl10", HeaderName = "Comp Press 10 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl11", HeaderName = "Comp Press 11 (psi)" },
            new TableColumn { SqlColumnName = "EngHealth.First().CompressCyl12", HeaderName = "Comp Press 12 (psi)" },
			//% is placeholder for %
			new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl1", HeaderName = "Cyl Leakage 1 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl2", HeaderName = "Cyl Leakage 2 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl3", HeaderName = "Cyl Leakage 3 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl4", HeaderName = "Cyl Leakage 4 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl5", HeaderName = "Cyl Leakage 5 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl6", HeaderName = "Cyl Leakage 6 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl7", HeaderName = "Cyl Leakage 7 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl8", HeaderName = "Cyl Leakage 8 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl9", HeaderName = "Cyl Leakage 9 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl10", HeaderName = "Cyl Leakage 10 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl11", HeaderName = "Cyl Leakage 11 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().LeakCyl12", HeaderName = "Cyl Leakage 12 (%)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap1", HeaderName = "Plug Gap 1 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap2", HeaderName = "Plug Gap 2 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap3", HeaderName = "Plug Gap 3 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap4", HeaderName = "Plug Gap 4 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap5", HeaderName = "Plug Gap 5 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap6", HeaderName = "Plug Gap 6 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap7", HeaderName = "Plug Gap 7 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap8", HeaderName = "Plug Gap 8 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap9", HeaderName = "Plug Gap 9 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap10", HeaderName = "Plug Gap 10 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap11", HeaderName = "Plug Gap 11 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugGap12", HeaderName = "Plug Gap 12 (mm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque1", HeaderName = "Plug Fit Torque 1 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque2", HeaderName = "Plug Fit Torque 2 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque3", HeaderName = "Plug Fit Torque 3 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque4", HeaderName = "Plug Fit Torque 4 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque5", HeaderName = "Plug Fit Torque 5 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque6", HeaderName = "Plug Fit Torque 6 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque7", HeaderName = "Plug Fit Torque 7 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque8", HeaderName = "Plug Fit Torque 8 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque9", HeaderName = "Plug Fit Torque 9 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque10", HeaderName = "Plug Fit Torque 10 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque11", HeaderName = "Plug Fit Torque 11 (Nm)" },
            new TableColumn { SqlColumnName = "EngHealth.First().PlugTorque12", HeaderName = "Plug Fit Torque 12 (Nm)" }
        };  //it's a big one...
        public static List<TableColumn> testRecordOilSamplesColumns = new List<TableColumn> {
			//cell hours
			new TableColumn { SqlColumnName = "OilMeas.First().OilMeasNo", HeaderName = "Sample 1 No" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasType", HeaderName = "Sample 1 Type" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasTestNo", HeaderName = "Sample 1 Test No" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasUpdated", HeaderName = "Sample 1 Date" },
            new TableColumn { SqlColumnName = "(OilMeas.First().Employee.LastName + \", \" + OilMeas.First().Employee.FirstName)",
                HeaderName = "Sample 1 Author" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasCellHours", HeaderName = "Sample 1 Cell Hours (Hours)" },
            new TableColumn { SqlColumnName = "OilMeas.First().OilMeasTimeTaken", HeaderName = "Sample 1 Time Taken (Hours)" },
			//add conditional check first for second oil sample
			//can use ToList()[n] to access nth element of list of entities --> make sure to check whether n exists before accessing it
			//if you want an empty cell where a value doesn't exist, but type is not nullable --> convert to string and use empty string or null
			new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasNo.ToString() : \"\"", HeaderName = "Sample 2 No" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasType : \"\"", HeaderName = "Sample 2 Type" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasTestNo.ToString() : \"\"", HeaderName = "Sample 2 Test No" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasUpdated.ToString() : \"\"", HeaderName = "Sample 2 Date" },
			//use .Skip(n) to get nth element in ICollection --> brings through related entities while ToList()[n] doesn't
			//--> avoid using as much as possible because it's very very slow --> only use when accessing related tables/entities
			new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? (OilMeas.Skip(1).First().Employee.LastName + \", \" + " +
                "OilMeas.Skip(1).First().Employee.FirstName) : \"\"", HeaderName = "Sample 2 Author" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasCellHours.ToString() : \"\"",
                HeaderName = "Sample 2 Cell Hours (Hours)" },
            new TableColumn { SqlColumnName = "OilMeas.Count > 1 ? OilMeas.ToList()[1].OilMeasTimeTaken.ToString() : \"\"",
                HeaderName = "Sample 2 Time Taken (Hours)" }
        };
        public static List<TableColumn> testRecordOilServiceColumns = new List<TableColumn> {
            new TableColumn { SqlColumnName = "Oil.First().OilTestNo", HeaderName = "Test No" },
            new TableColumn { SqlColumnName = "Oil.First().OilAdded", HeaderName = "Quantity Added (g)" },
            new TableColumn { SqlColumnName = "Oil.First().OilRemoved", HeaderName = "Quantity Removed (g)" },
            new TableColumn { SqlColumnName = "(Oil.First().Employee.LastName + \", \" + Oil.First().Employee.FirstName)", HeaderName = "Author" },
            new TableColumn { SqlColumnName = "Oil.First().OilCellHours", HeaderName = "Cell Hours (Hours)" },
        };
        #endregion

        #region Turbo
        public static List<TableColumn> turboColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "TurbType.BoostingType.BoostingType1", HeaderName = "Boosting Type" },
            new TableColumn { SqlColumnName = "TurbType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "TurbType.CustomerPn", HeaderName = "Customer Part No" },
            new TableColumn { SqlColumnName = "TurbType.ManufacturerPn", HeaderName = "Manufacturer Part No" },
            new TableColumn { SqlColumnName = "TurbSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "TurbAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> turboEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewBoost/edt/\" + TurbId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "TurbType.BoostingType.BoostingType1", HeaderName = "Boosting Type" },
            new TableColumn { SqlColumnName = "TurbType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "TurbType.CustomerPn", HeaderName = "Customer Part No" },
            new TableColumn { SqlColumnName = "TurbType.ManufacturerPn", HeaderName = "Manufacturer Part No" },
            new TableColumn { SqlColumnName = "TurbSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "TurbAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> turboUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewBoost/upd/\" + TurbTypeId.ToString() + \"'>Create<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "BoostingType.BoostingType1", HeaderName = "Boosting Type" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "CustomerPn", HeaderName = "Customer Part No" },
            new TableColumn { SqlColumnName = "ManufacturerPn", HeaderName = "Manufacturer Part No" }
        };
        #endregion

        #region Cam
        public static List<TableColumn> camColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "CamType.CamType1", HeaderName = "Cam Type" },
            new TableColumn { SqlColumnName = "CamType.CamTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "CamType.CamPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "CamSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "CamAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> camEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewCam/edt/\" + CamId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "CamType.CamType1", HeaderName = "Cam Type" },
            new TableColumn { SqlColumnName = "CamType.CamTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "CamType.CamPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "CamSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "CamAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> camUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewCam/upd/\" + CamTypeId.ToString() + \"'>Create<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "CamType1", HeaderName = "Cam Type" },
            new TableColumn { SqlColumnName = "CamTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "CamPartNo", HeaderName = "Part No" }
        };
        #endregion

        #region Head
        public static List<TableColumn> headColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "HeadType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "HeadType.HeadTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "HeadType.HeadPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "HeadSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "HeadAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> headEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewHead/edt/\" + HeadId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "HeadType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "HeadType.HeadTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "HeadType.HeadPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "HeadSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "HeadAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> headUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewHead/upd/\" + HeadTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "HeadTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "HeadPartNo", HeaderName = "Part No" }
        };
        #endregion

        #region Piston
        public static List<TableColumn> pistonColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "PistonType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "PistonType.PistonTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "PistonType.PistonPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "PistonSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "PistonAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> pistonEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewPiston/edt/\" + PistonId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "PistonType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "PistonType.PistonTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "PistonType.PistonPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "PistonSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "PistonAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> pistonUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewPiston/upd/\" + PistonTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "PistonTypeDesc", HeaderName = "Description" },
            new TableColumn { SqlColumnName = "PistonPartNo", HeaderName = "Part No" }
        };
        #endregion

        #region Injector
        public static List<TableColumn> injectorColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "InjType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "InjType.InjType1", HeaderName = "Injector Type" },
            new TableColumn { SqlColumnName = "InjType.InjPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "InjSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "InjAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> injectorEditTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewInjector/edt/\" + InjId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "InjType.Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "InjType.InjType1", HeaderName = "Injector Type" },
            new TableColumn { SqlColumnName = "InjType.InjPartNo", HeaderName = "Part No" },
            new TableColumn { SqlColumnName = "InjSn", HeaderName = "Serial No" },
            new TableColumn { SqlColumnName = "InjAdded", HeaderName = "Date Updated" }
        };
        public static List<TableColumn> injectorUpdateTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewInjector/upd/\" + InjTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "Manufacturer.Manufacturer1", HeaderName = "Manufacturer" },
            new TableColumn { SqlColumnName = "InjType1", HeaderName = "Injector Type" },
            new TableColumn { SqlColumnName = "InjPartNo", HeaderName = "Part No" }
        };
        #endregion

        #region Oil
        public static List<TableColumn> oilTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewOil/edt/\" + OilTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "OilManufacturer", HeaderName = "Oil Manufacturer" },
            new TableColumn { SqlColumnName = "OilRange", HeaderName = "Oil Range" },
            new TableColumn { SqlColumnName = "OilGrade", HeaderName = "Oil Grade" }
        };
        #endregion

        #region Coolant
        public static List<TableColumn> coolantTableColumns = new List<TableColumn>
        {
            new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='NewCoolant/edt/\" + CoolantTypeId.ToString() + \"'>Edit<a />\")",
                HeaderName = "Link" },
            new TableColumn { SqlColumnName = "CoolantType1", HeaderName = "Coolant Type" },
            new TableColumn { SqlColumnName = "ProductCode", HeaderName = "Product Code" }
        };

        public static List<TableColumn> Type { get; internal set; }
        #endregion

        #region Fuel
        public static List<TableColumn> fuelTableColumns = new List<TableColumn>
        {
            //new TableColumn { SqlColumnName = "(\"<a class='formTableLink' href='FuelData Selector/upd/\" + FuelTypeId.ToString() + \"'>View<a />\")",
            //    HeaderName = "Link" },
            new TableColumn { SqlColumnName = "tankTypeId", HeaderName= "Fuel Tank" },
            new TableColumn { SqlColumnName = "fuelTypeUpdated", HeaderName= "Date Added" },
            new TableColumn { SqlColumnName = "fuelType1", HeaderName= "Fuel Type" },
            new TableColumn { SqlColumnName = "fuelBlendNo", HeaderName= "Fuel Blend No"},
            new TableColumn { SqlColumnName = "ron", HeaderName= "RON"},
            new TableColumn { SqlColumnName = "mon", HeaderName= "MON"},
            new TableColumn { SqlColumnName = "density", HeaderName= "Density"},
            new TableColumn { SqlColumnName = "sulfur", HeaderName= "Sulfur"},
            new TableColumn { SqlColumnName = "ethanol", HeaderName= "Ethanol"},
            new TableColumn { SqlColumnName = "carbon", HeaderName= "Carbon"},
            new TableColumn { SqlColumnName = "hydrogen", HeaderName= "Hydrogen"},
            new TableColumn { SqlColumnName = "oxygen", HeaderName= "Oxygen"},
            new TableColumn { SqlColumnName = "grossCalVal", HeaderName= "Gross Cal Val"},
            new TableColumn { SqlColumnName = "netCalVal", HeaderName= "Net Cal Val"},
            new TableColumn { SqlColumnName = "e70", HeaderName= "E70"},
            new TableColumn { SqlColumnName = "e100", HeaderName= "E100"},
            new TableColumn { SqlColumnName = "e150", HeaderName= "E150"},
            new TableColumn { SqlColumnName = "e180", HeaderName= "E180"},
            new TableColumn { SqlColumnName = "ibp", HeaderName= "IBP"},
            new TableColumn { SqlColumnName = "volEvap10", HeaderName= " 10pc Vol Evap"},
            new TableColumn { SqlColumnName = "volEvap20", HeaderName= " 20pc Vol Evap"},
            new TableColumn { SqlColumnName = "volEvap30", HeaderName= " 30pc Vol Evap" },
            new TableColumn { SqlColumnName = "volEvap40", HeaderName= " 40pc Vol Evap" },
            new TableColumn { SqlColumnName = "volEvap50", HeaderName= " 50pc Vol Evap" },
            new TableColumn { SqlColumnName = "volEvap60", HeaderName= " 60pc Vol Evap" },
            new TableColumn { SqlColumnName = "volEvap70", HeaderName= " 70pc Vol Evap" },
            new TableColumn { SqlColumnName = "volEvap80", HeaderName= " 80pc Vol Evap" },
            new TableColumn { SqlColumnName = "volEvap90", HeaderName= " 90pc Vol Evap" },
            new TableColumn { SqlColumnName = "fbp", HeaderName= "FBP"},
            new TableColumn { SqlColumnName = "residue", HeaderName= "Residue"},
            new TableColumn { SqlColumnName = "cetaneNo",HeaderName= "Cetane No" },
            new TableColumn { SqlColumnName = "cfpp", HeaderName= "CFPP"},
            new TableColumn { SqlColumnName = "fameContent",HeaderName= "FAME Content" }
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

        #region Column generator
        private static TableColumn ColumnMaker(string SqlColumnName, string HeaderName)
        {
            return new TableColumn { SqlColumnName = SqlColumnName, HeaderName = HeaderName };
        }
        #endregion
    }
}