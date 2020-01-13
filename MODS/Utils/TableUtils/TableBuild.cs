using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
    public static class TableBuild
    {
        public static (string, string) Build(string tableName, string tableType, string sortFilter = null, string column = null, string[] values = null)
        {
            string select = null;
            string sort = null;
            string filter = null;
            string display = null;
            List<TableColumn> tableColumns = new List<TableColumn>();
            List<dynamic> tableData = new List<dynamic>();

            //massive case statement --> sorry lads
            switch (tableName)
            {
                case "Eng":
                case "eng":
                case "Engine":
                    if (tableType == "edit")
                    {
                        //get list of columns for the table
                        tableColumns = TableColumnLists.engEditTableColumns;
                        //build linq sql queries
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineConfig_enterMenu", tableType, sortFilter,
                            column, values, "engUpdated", "DESC");
                        //get table data from database using linq queries
                        tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
                        //then build into html table and return (below)
                    }
                    else if (tableType == "update")
                    {
                        tableColumns = TableColumnLists.engUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineConfig_enterMenu", tableType, sortFilter,
                            column, values, "engUpdated", "DESC");
                        tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.engTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                            column, values, "engUpdated", "DESC");
                        tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
                    }
                    break;
                case "TestRecord":
                    //test record specific --> hardcode filter/where string as it's the same every time
                    filter = "(EngId = \"" + values[0] + "\"";
                    if (values.Length > 1)
                    {
                        for (int i = 1; i < values.Length; i ++)
                        {
                            filter += " OR ";
                            filter += "EngId = \"" + values[i] + "\"";
                        }
                    }
                    filter += ")";
                    //filter = "EngId = \"" + values[0] + "\" || EngId = \"43\"";
                    if (tableType == "Test Records Only")  //use editUpdate input (unused for test record) as tableType --> changes what data gets loaded
                    {
                        //change editUpdate
                        tableType = "single";
                        tableColumns = TableColumnLists.testRecordColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", tableType, sortFilter,
                            column, values, "testRecordUpdated", "ASC");
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    else if (tableType == "Engine Health Checks")
                    {
                        tableType = "single";
                        tableColumns = TableColumnLists.testRecordEngHealthColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", tableType, sortFilter,
                            column, values, "EngHealth.First().EngHealthUpdated", "ASC");
                        filter += " AND EngHealth.Count > 0";
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    else if (tableType == "Oil Samples")
                    {
                        tableType = "single";
                        tableColumns = TableColumnLists.testRecordOilSamplesColumnsQR;
                        //(select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", tableName, sortFilter,
                        //    column, values, "OilMeas.First().OilSampleTaken", "ASC");
                        //filter += " AND OilMeas.Count > 0";
                        //tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                        tableData = TableSqlQuery.OilSampleQuery(values);
                        return (HtmlBuilder.BuildOilSampleTable(tableData), display);
                    }
                    else
                    {
                        tableType = "single";
                        tableColumns = TableColumnLists.testRecordOilServiceColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", tableType, sortFilter,
                            column, values, "testRecordUpdated", "ASC");
                        filter += " AND Oil.Count > 0";
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    break;
                case "Turbo":
                    if (tableType == "edit")
                    {
                        tableColumns = TableColumnLists.turboEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newBoost_enterMenu", tableType, sortFilter,
                            column, values, "turbAdded", "DESC");
                        tableData = TableSqlQuery.Query<Turbo>(select, sort, filter);
                    }
                    else if (tableType == "update")
                    {
                        tableColumns = TableColumnLists.turboUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newBoost_enterMenu", tableType, sortFilter,
                            column, values, "turbTypeId", "DESC");
                        tableData = TableSqlQuery.Query<TurbType>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.VariableColumns("tur");
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                            column, values, "turbAdded", "DESC");
                        tableData = TableSqlQuery.Query<Turbo>(select, sort, filter);
                    }
                    break;
                case "cam":
                case "Cam":
                    if (tableType == "edit")
                    {
                        tableColumns = TableColumnLists.camEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newCam_enterMenu", tableType, sortFilter,
                            column, values, "camAdded", "DESC");
                        tableData = TableSqlQuery.Query<Cam>(select, sort, filter);
                    }
                    else if (tableType == "update")
                    {
                        tableColumns = TableColumnLists.camUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newCam_enterMenu", tableType, sortFilter,
                            column, values, "camTypeId", "DESC");
                        tableData = TableSqlQuery.Query<CamType>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.VariableColumns("cam");
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                            column, values, "CamAdded", "DESC");
                        tableData = TableSqlQuery.Query<Cam>(select, sort, filter);
                    }
                    break;
                case "Head":
                case "hea":
                    if (tableType == "edit")
                    {
                        tableColumns = TableColumnLists.headEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newHead_enterMenu", tableType, sortFilter,
                            column, values, "headAdded", "DESC");
                        tableData = TableSqlQuery.Query<Head>(select, sort, filter);
                    }
                    else if (tableType == "update")
                    {
                        tableColumns = TableColumnLists.headUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newHead_enterMenu", tableType, sortFilter,
                            column, values, "headTypeId", "DESC");
                        tableData = TableSqlQuery.Query<HeadType>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.VariableColumns("hea");
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                            column, values, "headTypeId", "DESC");
                        tableData = TableSqlQuery.Query<Head>(select, sort, filter);
                    }
                    break;
                case "Piston":
                case "pis":
                    if (tableType == "edit")
                    {
                        tableColumns = TableColumnLists.pistonEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newPiston_enterMenu", tableType, sortFilter,
                            column, values, "pistonAdded", "DESC");
                        tableData = TableSqlQuery.Query<Piston>(select, sort, filter);
                    }
                    else if (tableType == "update")
                    {
                        tableColumns = TableColumnLists.pistonUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newPiston_enterMenu", tableType, sortFilter,
                            column, values, "pistonTypeId", "DESC");
                        tableData = TableSqlQuery.Query<PistonType>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.VariableColumns("pis");
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                            column, values, "pistonAdded", "DESC");
                        tableData = TableSqlQuery.Query<Piston>(select, sort, filter);
                    }
                    break;
                case "Injector":
                case "inj":
                    if (tableType == "edit")
                    {
                        tableColumns = TableColumnLists.injectorEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newInjector_enterMenu", tableType, sortFilter,
                            column, values, "injAdded", "DESC");
                        tableData = TableSqlQuery.Query<Inj>(select, sort, filter);
                    }
                    else if (tableType == "update")
                    {
                        tableColumns = TableColumnLists.injectorUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newInjector_enterMenu", tableType, sortFilter,
                            column, values, "injTypeId", "DESC");
                        tableData = TableSqlQuery.Query<InjType>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.VariableColumns("inj");
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                            column, values, "injTypeId", "DESC");
                        tableData = TableSqlQuery.Query<Inj>(select, sort, filter);
                    }
                    break;
                case "Oil":
                    tableColumns = TableColumnLists.oilTableColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newOil_enterMenu", tableType, sortFilter,
                        column, values, "oilTypeId", "DESC");
                    tableData = TableSqlQuery.Query<OilType>(select, sort, filter);
                    break;
                case "OilSample":

                    break;
                case "Coolant":
                    tableColumns = TableColumnLists.coolantTableColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newCoolant_enterMenu", tableType, sortFilter,
                        column, values, "coolantTypeId", "DESC");
                    filter += " AND CoolantRatio = \"50:50\"";
                    tableData = TableSqlQuery.Query<CoolantType>(select, sort, filter);
                    break;
                case "Fuel":
                    tableColumns = TableColumnLists.fuelTableColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "fuelData_selector", tableType, sortFilter,
                        column, values, "FuelTypeId", "DESC");
                    tableData = TableSqlQuery.Query<FuelType>(select, sort, filter);
                    break;
                case "FuelLegacy":
                    tableColumns = TableColumnLists.fuelTableColumnsLegacy;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "fuelDataLegacy_selector", tableType, sortFilter,
                        column, values, "SampleId", "DESC");
                    tableData = TableSqlQuery.Query<TankMeas>(select, sort, filter);
                    break;
                case "CellChangelog":
                case "CellChangelogV3":
                    tableColumns = TableColumnLists.testCellChangelog;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "CellChangelogV3", tableType, sortFilter,
                        column, values, "Time", "DESC");
                    tableData = TableSqlQuery.Query<CellChangelogV3>(select, sort, filter);
                    break;
                case "Dyno":
                case "dyn":
                    tableColumns = TableColumnLists.dynoColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", tableType, sortFilter,
                        column, values, "dynoUpdated", "DESC");
                    tableData = TableSqlQuery.Query<Dyno>(select, sort, filter);
                    break;
                default:
                    break;
            }
            return (HtmlBuilder.BuildTable(tableData), display);    //return table html string and filter/sort display string
        }
    }
}