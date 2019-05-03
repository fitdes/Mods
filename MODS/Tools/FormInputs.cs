using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace MODS.Tools
{
    public class FormInputs
    {
        public JsonResult FormInputsMain(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            string result = "";
            if (componentNo > maxComponentNo)   //check
            {
                return new JsonResult("");
            }
            switch (type)
            {
                case "autoFill":
                    result = AutoFills(target, condition1, componentNo);
                    break;
                case "dropDown":
                    result = DropDowns(target, condition1, condition2, condition3, componentNo);
                    break;
                default:
                    break;
            }
            return new JsonResult(result);
        }
        public string AutoFills(string target, string condition1 = null, int componentNo = 0)
        {
            HttpContextAccessor access = new HttpContextAccessor();

            List<SqlColumn> columns = new List<SqlColumn>();
            List<SqlTable> tables = new List<SqlTable>();
            List<SqlFilter> filters = new List<SqlFilter>();

            switch (target)
            {
                //head
                case "engineConfig_head_description":
                    columns.Add(new SqlColumn { Name = "headTypeDesc" });
                    tables.Add(new SqlTable { Name = "headType" });
                    filters.Add(new SqlFilter { Type = "headPartNo", Value = condition1 });
                    break;
                //cam
                case "engineConfig_cam_description":
                    columns.Add(new SqlColumn { Name = "camTypeDesc" });
                    tables.Add(new SqlTable { Name = "camType" });
                    filters.Add(new SqlFilter { Type = "camPartNo", Value = condition1 });
                    break;
                //piston
                case "engineConfig_piston_description":
                    columns.Add(new SqlColumn { Name = "pistonTypeDesc" });
                    tables.Add(new SqlTable { Name = "pistonType" });
                    filters.Add(new SqlFilter { Type = "pistonPartNo", Value = condition1 });
                    break;
                //boost
                case "engineConfig_boost_manufacturerPartNo":
                    columns.Add(new SqlColumn { Name = "manufacturerPn" });
                    tables.Add(new SqlTable { Name = "turbType" });
                    filters.Add(new SqlFilter { Type = "customerPn", Value = condition1 });
                    break;
                //newBoost form
                case "newBoost_manufacturerPn":
                    columns.Add(new SqlColumn { Name = "manufacturerPn" });
                    tables.Add(new SqlTable { Name = "turbType" });
                    filters.Add(new SqlFilter { Type = "customerPn", Value = condition1 });
                    break;
                default:
                    break;
            }

            SqlQueries sql = new SqlQueries();
            string query = sql.Select(columns) + sql.From(tables) + sql.Where(filters) + SqlQueries.End;

            using (SqlConnection newBoostDropdownCon = new SqlConnection())
            {
                sql.Connect(newBoostDropdownCon);
                List<string> autoFillValues = sql.ExecuteList(newBoostDropdownCon, query, columns, filters);
                string autoFillValue = null;//""?
                if (autoFillValues.Count > 0)
                {
                    autoFillValue = autoFillValues[0];
                }
                return autoFillValue;
            }
        }
        public string DropDowns(string target, string condition1 = null, string condition2 = null, string condition3 = null, int componentNo = 0)
        {
            HttpContextAccessor access = new HttpContextAccessor();

            string selectedValue = null;
            string selector = null;
            List<SqlColumn> columns = new List<SqlColumn>();
            List<SqlTable> tables = new List<SqlTable>();
            List<SqlFilter> filters = new List<SqlFilter>();
            List<SqlSort> sorts = new List<SqlSort>();

            switch (target)
            {
                //engine config (general)
                case "engineConfig_location":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_location");
                    columns.Add(new SqlColumn { Name = "locationType" });
                    tables.Add(new SqlTable { Name = "locationType" });
                    break;
                case "engineConfig_project":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_project");
                    columns.Add(new SqlColumn { Name = "(projectCode + ' ' + engineType)" });
                    tables.Add(new SqlTable { Name = "project" });
                    break;
                case "engineConfig_engineType":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_engineType");
                    columns.Add(new SqlColumn { Name = "engType" });
                    tables.Add(new SqlTable { Name = "engType" });
                    break;
                //engine config (oil)
                case "engineConfig_oil_manufacturer":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_oil_manufacturer");
                    selector = "DISTINCT";
                    columns.Add(new SqlColumn { Name = "oilManufacturer" });
                    tables.Add(new SqlTable { Name = "oilType" });
                    break;
                case "engineConfig_oil_range":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_oil_range");
                    columns.Add(new SqlColumn { Name = "oilRange" });
                    tables.Add(new SqlTable { Name = "oilType" });
                    filters.Add(new SqlFilter { Type = "oilManufacturer", Value = condition1 });
                    sorts.Add(new SqlSort { Type = "oilRange", Order = "ASC" });
                    break;
                case "engineConfig_oil_grade":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_oil_grade");
                    columns.Add(new SqlColumn { Name = "oilGrade" });
                    tables.Add(new SqlTable { Name = "oilType" });
                    filters.AddRange(new List<SqlFilter> {
                        new SqlFilter { Type = "oilManufacturer", Value = condition1 },
                        new SqlFilter { Type = "oilRange", Value = condition2 },
                    });
                    sorts.Add(new SqlSort { Type = "oilGrade", Order = "ASC" });
                    break;
                //engine config (coolant)
                case "engineConfig_coolant_type":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_coolant_type");
                    selector = "DISTINCT";
                    columns.Add(new SqlColumn { Name = "coolantType" });
                    tables.Add(new SqlTable { Name = "coolantType" });
                    break;
                case "engineConfig_coolant_ratio":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_coolant_ratio");
                    columns.Add(new SqlColumn { Name = "coolantRatio" });
                    tables.Add(new SqlTable { Name = "coolantType" });
                    filters.Add(new SqlFilter { Type = "coolantType", Value = condition1 });
                    sorts.Add(new SqlSort { Type = "coolantRatio", Order = "ASC" });
                    break;
                //engine config (head)
                case "engineConfig_head_manufacturer":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_head_manufacturer" + componentNo);
                    columns.Add(new SqlColumn { Name = "manufacturer" });
                    tables.Add(new SqlTable { Name = "manufacturer" });
                    break;
                case "engineConfig_head_partNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_head_partNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "headPartNo" });
                    tables.Add(new SqlTable
                    {
                        Name = "headType",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "b", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.Add(new SqlFilter { Type = "manufacturer", Join = "b", Value = condition1 });
                    break;
                case "engineConfig_head_serialNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_head_serialNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "headSn" });
                    tables.Add(new SqlTable
                    {
                        Name = "head",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "headType", AliasA = "a", AliasB = "b", ColumnA = "headTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "b", AliasB = "c", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "manufacturer", Join = "c", Value = condition1 },
                        new SqlFilter { Type = "headPartNo", Join = "b", Value = condition2 }
                    });
                    break;
                //engine config (cam)
                case "engineConfig_cam_type":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_cam_type" + componentNo);
                    selector = "DISTINCT";
                    columns.Add(new SqlColumn { Name = "camType" });
                    tables.Add(new SqlTable { Name = "camType" });
                    sorts.Add(new SqlSort { Type = "camType", Order = "DESC" });    //intake first
                    break;
                case "engineConfig_cam_partNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_cam_partNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "camPartNo" });
                    tables.Add(new SqlTable { Name = "camType" });
                    filters.Add(new SqlFilter { Type = "camType", Value = condition1 });
                    break;
                case "engineConfig_cam_serialNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_cam_serialNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "camSn" });
                    tables.Add(new SqlTable
                    {
                        Name = "cam",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "camType", AliasA = "a", AliasB = "b", ColumnA = "camTypeId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "camType", Join = "b", Value = condition1 },
                        new SqlFilter { Type = "camPartNo", Join = "b", Value = condition2 }
                    });
                    sorts.Add(new SqlSort { Type = "camAdded", Order = "DESC" });
                    break;
                //engine config (piston)
                case "engineConfig_piston_manufacturer":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_piston_manufacturer" + componentNo);
                    columns.Add(new SqlColumn { Name = "manufacturer" });
                    tables.Add(new SqlTable { Name = "manufacturer" });
                    break;
                case "engineConfig_piston_partNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_piston_partNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "pistonPartNo" });
                    tables.Add(new SqlTable
                    {
                        Name = "pistonType",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "b", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.Add(new SqlFilter { Type = "manufacturer", Join = "b", Value = condition1 });
                    break;
                case "engineConfig_piston_serialNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_piston_serialNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "pistonSn" });
                    tables.Add(new SqlTable
                    {
                        Name = "piston",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "pistonType", AliasA = "a", AliasB = "b", ColumnA = "pistonTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "b", AliasB = "c", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "manufacturer", Join = "c", Value = condition1 },
                        new SqlFilter { Type = "pistonPartNo", Join = "b", Value = condition2 }
                    });
                    break;
                //engine config (injector)
                case "engineConfig_injector_type":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_injector_type");
                    selector = "DISTINCT";
                    columns.Add(new SqlColumn { Name = "injType" });
                    tables.Add(new SqlTable { Name = "injType" });
                    sorts.Add(new SqlSort { Type = "injType", Order = "DESC" });    //PFI first
                    break;
                case "engineConfig_injector_manufacturer":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_injector_manufacturer" + componentNo);
                    columns.Add(new SqlColumn { Name = "manufacturer" });
                    tables.Add(new SqlTable { Name = "manufacturer" });
                    break;
                case "engineConfig_injector_partNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_injector_partNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "injPartNo" });
                    tables.Add(new SqlTable
                    {
                        Name = "injType",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "b", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "injType", Value = condition1 },
                        new SqlFilter { Type = "manufacturer", Join = "b", Value = condition2 }
                    });
                    break;
                case "engineConfig_injector_serialNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_injector_serialNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "injSn" });
                    tables.Add(new SqlTable
                    {
                        Name = "inj",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                        {
                            new SqlJoin { Type = "INNER", Table = "injType", AliasA = "a", AliasB = "b", ColumnA = "injTypeId" },
                            new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "b", AliasB = "c", ColumnA = "manufacturerId" }
                        }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "injType", Join = "b", Value = condition1 },
                        new SqlFilter { Type = "manufacturer", Join = "c", Value = condition2 },
                        new SqlFilter { Type = "injPartNo", Join = "b", Value = condition3 }
                    });
                    break;
                //engine config (boost)
                case "engineConfig_boost_type":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_boost_type" + componentNo);
                    columns.Add(new SqlColumn { Name = "boostingType" });
                    tables.Add(new SqlTable { Name = "boostingType" });
                    break;
                case "engineConfig_boost_manufacturer":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_boost_manufacturer" + componentNo);
                    columns.Add(new SqlColumn { Name = "manufacturer" });
                    tables.Add(new SqlTable { Name = "manufacturer" });
                    break;
                case "engineConfig_boost_customerPartNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_boost_customerPartNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "customerPn" });
                    tables.Add(new SqlTable
                    {
                        Name = "turbType",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = "a", AliasB = "b", ColumnA = "boostingTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "c", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "boostingType", Join = "b", Value = condition1 },
                        new SqlFilter { Type = "manufacturer", Join = "c", Value = condition2 }
                    });
                    break;
                case "engineConfig_boost_serialNo":
                    selectedValue = access.HttpContext.Session.GetString("engineConfig_boost_serialNo" + componentNo);
                    columns.Add(new SqlColumn { Name = "turbSn" });
                    tables.Add(new SqlTable
                    {
                        Name = "turbo",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "turbType", AliasA = "a", AliasB = "b", ColumnA = "turbTypeId" },
                        new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = "b", AliasB = "c", ColumnA = "boostingTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "b", AliasB = "d", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter> {
                        new SqlFilter { Type = "boostingType", Join = "c", Value = condition1 },
                        new SqlFilter { Type = "manufacturer", Join = "d", Value = condition2 },
                        new SqlFilter { Type = "customerPn", Join = "b", Value = condition3 }
                    });
                    break;
                //new boost form
                case "newBoost_type":
                    columns.Add(new SqlColumn { Name = "boostingType" });
                    tables.Add(new SqlTable { Name = "boostingType" });
                    break;
                case "newBoost_manufacturer":
                    columns.Add(new SqlColumn { Name = "manufacturer" });
                    tables.Add(new SqlTable { Name = "manufacturer" });
                    break;
                case "newBoost_customerPn":
                    columns.Add(new SqlColumn { Name = "customerPn" });
                    tables.Add(new SqlTable
                    {
                        Name = "turbType",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = "a", AliasB = "b", ColumnA = "boostingTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = "a", AliasB = "c", ColumnA = "manufacturerId" }
                    }
                    });
                    filters.AddRange(new List<SqlFilter>
                    {
                        new SqlFilter { Type = "boostingType", Join = "b", Value = condition1 },
                        new SqlFilter { Type = "manufacturer", Join = "c", Value = condition2 }
                    });
                    break;
                default:
                    return "";
            }

            SqlQueries sql = new SqlQueries();
            string query = sql.Select(columns, selector) + sql.From(tables);
            if (filters != null) { query += sql.Where(filters); }
            if (sorts != null) { query += sql.Order(sorts); }
            query += SqlQueries.End;

            using (SqlConnection dropdownCon = new SqlConnection())
            {
                sql.Connect(dropdownCon);
                List<string> dropdownOptions = sql.ExecuteList(dropdownCon, query, columns, filters);
                HtmlBuilder html = new HtmlBuilder();
                string dropdownHTML = html.BuildDropdown(dropdownOptions, selectedValue);
                return dropdownHTML;
            }
        }
    }
}
