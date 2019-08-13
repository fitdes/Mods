using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.TableUtils
{
    public static class BuildTable
    {
        public static (string, string) Build(string tableType, string editUpdate, string sortFilter = null, string column = null, string value = null)
        {
            string select = null;
            string sort = null;
            string filter = null;
            string display = null;
            List<TableColumn> tableColumns = new List<TableColumn>();
            List<dynamic> tableData = new List<dynamic>();

            //massive case statement --> sorry lads
            switch (tableType)
            {
                case "Eng":
                    if (editUpdate == "edit")
                    {
                        tableColumns = TableColumnLists.engEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineConfig_enterMenu", editUpdate, sortFilter,
                            column, value, "engUpdated", "DESC");
                        tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
                    }
                    else if (editUpdate == "update")
                    {
                        tableColumns = TableColumnLists.engUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "engineConfig_enterMenu", editUpdate, sortFilter,
                            column, value, "engUpdated", "DESC");
                        tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
                    }
                    else
                    {
                        tableColumns = TableColumnLists.engTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "dataViewer", editUpdate, sortFilter,
                            column, value, "engUpdated", "DESC");
                        tableData = TableSqlQuery.Query<Eng>(select, sort, filter);
                    }
                    break;
                case "TestRecord":
                    //test record specific --> hardcode filter/where string as it's the same every time
                    filter = "EngId = \"" + value + "\"";
                    if (editUpdate == "Test Records Only")  //use editUpdate input (unused for test record) as tableType --> changes what data gets loaded
                    {
                        //change editUpdate
                        editUpdate = "single";
                        tableColumns = TableColumnLists.testRecordColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
                            column, value, "testRecordUpdated", "ASC");
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    else if (editUpdate == "Engine Health Checks")
                    {
                        editUpdate = "single";
                        tableColumns = TableColumnLists.testRecordEngHealthColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
                            column, value, "EngHealth.First().EngHealthUpdated", "ASC");
                        filter += " AND EngHealth.Count > 0";
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    else if (editUpdate == "Oil Samples")
                    {
                        editUpdate = "single";
                        tableColumns = TableColumnLists.testRecordOilSamplesColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
                            column, value, "OilMeas.First().OilMeasUpdated", "ASC");
                        filter += " AND OilMeas.Count > 0";
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    else
                    {
                        editUpdate = "single";
                        tableColumns = TableColumnLists.testRecordOilServiceColumns;
                        (select, sort, _, display) = LINQStringBuilder.BuildAll(tableColumns, "engineTestRecord", editUpdate, sortFilter,
                            column, value, "testRecordUpdated", "ASC");
                        filter += " AND Oil.Count > 0";
                        tableData = TableSqlQuery.Query<TestRecord>(select, sort, filter);
                    }
                    break;
                case "Turbo":
                    if (editUpdate == "edit")
                    {
                        tableColumns = TableColumnLists.turboEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newBoost_enterMenu", editUpdate, sortFilter,
                            column, value, "turbAdded", "DESC");
                        tableData = TableSqlQuery.Query<Turbo>(select, sort, filter);
                    }
                    else if (editUpdate == "update")
                    {
                        tableColumns = TableColumnLists.turboUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newBoost_enterMenu", editUpdate, sortFilter,
                            column, value, "turbTypeId", "DESC");
                        tableData = TableSqlQuery.Query<TurbType>(select, sort, filter);
                    }
                    break;
                case "Cam":
                    if (editUpdate == "edit")
                    {
                        tableColumns = TableColumnLists.camEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newCam_enterMenu", editUpdate, sortFilter,
                            column, value, "camAdded", "DESC");
                        tableData = TableSqlQuery.Query<Cam>(select, sort, filter);
                    }
                    else if (editUpdate == "update")
                    {
                        tableColumns = TableColumnLists.camUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newCam_enterMenu", editUpdate, sortFilter,
                            column, value, "camTypeId", "DESC");
                        tableData = TableSqlQuery.Query<CamType>(select, sort, filter);
                    }
                    break;
                case "Head":
                    if (editUpdate == "edit")
                    {
                        tableColumns = TableColumnLists.headEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newHead_enterMenu", editUpdate, sortFilter,
                            column, value, "headAdded", "DESC");
                        tableData = TableSqlQuery.Query<Head>(select, sort, filter);
                    }
                    else if (editUpdate == "update")
                    {
                        tableColumns = TableColumnLists.headUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newHead_enterMenu", editUpdate, sortFilter,
                            column, value, "headTypeId", "DESC");
                        tableData = TableSqlQuery.Query<HeadType>(select, sort, filter);
                    }
                    break;
                case "Piston":
                    if (editUpdate == "edit")
                    {
                        tableColumns = TableColumnLists.pistonEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newPiston_enterMenu", editUpdate, sortFilter,
                            column, value, "pistonAdded", "DESC");
                        tableData = TableSqlQuery.Query<Piston>(select, sort, filter);
                    }
                    else if (editUpdate == "update")
                    {
                        tableColumns = TableColumnLists.pistonUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newPiston_enterMenu", editUpdate, sortFilter,
                            column, value, "pistonTypeId", "DESC");
                        tableData = TableSqlQuery.Query<PistonType>(select, sort, filter);
                    }
                    break;
                case "Injector":
                    if (editUpdate == "edit")
                    {
                        tableColumns = TableColumnLists.injectorEditTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newInjector_enterMenu", editUpdate, sortFilter,
                            column, value, "injAdded", "DESC");
                        tableData = TableSqlQuery.Query<Inj>(select, sort, filter);
                    }
                    else if (editUpdate == "update")
                    {
                        tableColumns = TableColumnLists.injectorUpdateTableColumns;
                        (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newInjector_enterMenu", editUpdate, sortFilter,
                            column, value, "injTypeId", "DESC");
                        tableData = TableSqlQuery.Query<InjType>(select, sort, filter);
                    }
                    break;
                case "Oil":
                    tableColumns = TableColumnLists.oilTableColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newOil_enterMenu", editUpdate, sortFilter,
                        column, value, "oilTypeId", "DESC");
                    tableData = TableSqlQuery.Query<OilType>(select, sort, filter);
                    break;
                case "Coolant":
                    tableColumns = TableColumnLists.coolantTableColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "newCoolant_enterMenu", editUpdate, sortFilter,
                        column, value, "coolantTypeId", "DESC");
                    filter += " AND CoolantRatio = \"50:50\"";
                    tableData = TableSqlQuery.Query<CoolantType>(select, sort, filter);
                    break;
                case "Fuel":
                    tableColumns = TableColumnLists.fuelTableColumns;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "fuelData_selector", editUpdate, sortFilter,
                        column, value, "FuelTypeId", "DESC");
                    tableData = TableSqlQuery.Query<FuelType>(select, sort, filter);
                    break;
                case "FuelLegacy":
                    tableColumns = TableColumnLists.fuelTableColumnsLegacy;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "fuelDataLegacy_selector", editUpdate, sortFilter,
                        column, value, "SampleId", "DESC");
                    tableData = TableSqlQuery.Query<TankMeas>(select, sort, filter);
                    break;
                case "CellChangelog":
                    tableColumns = TableColumnLists.testCellChangelog;
                    (select, sort, filter, display) = LINQStringBuilder.BuildAll(tableColumns, "testCellChangelog", editUpdate, sortFilter,
                        column, value, "Time", "DESC");
                    tableData = TableSqlQuery.Query<CellChangelog>(select, sort, filter);
                    break;
                default:
                    break;
            }
            return (HtmlBuilder.BuildTable(tableData), display);    //return table html string and filter/sort display string
        }
    }
}