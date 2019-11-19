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
        public static List<dynamic> JsonResult(string tableName = null)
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
                columns = TableColumnLists.VariableColumns(tableName);

                // Create SQL select statement
                string select = LINQStringBuilder.BuildSelect(columns);

                tableData = SqlQuery(tableName, select);
            }

            if (tableData.Count == 0)
            {
                tableData.Add("Please call with valid tableName");
            }




            return tableData;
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

                    tableData = EfChannelGetter<OilSampleElements>(tableData);

                    break;
                default:
                    break;
            }
            return tableData;
        }

        private static List<dynamic> EfChannelGetter<T>(List<dynamic> tableData)
        {
            // Instantiate variables
            List<dynamic> _tableData = new List<dynamic>();

            JsonResult stringedData = new JsonResult(tableData);



            foreach (JsonResult chanId in tableData)
            {

            }


            return _tableData;
        }
    }
}
