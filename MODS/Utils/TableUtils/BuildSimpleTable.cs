using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.FormsTablesLib;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.TableUtils
{
    public class BuildSimpleTable
    {
        // Creates list from tableName to pull SQL data and return as Json-friendly array
        public static List<dynamic> JsonResult(string tableName = null)
        {
            // Instantiate variables
            List<TableColumn> rows = new List<TableColumn>();
            List<dynamic> tableData = new List<dynamic>();

            if (tableName != null)
            {
                if (tableName.Length > 2)
                {
                    tableName = tableName.Substring(0, 3).ToLower();
                }

                rows = TableColumnLists.VariableColumns(tableName);
                string select = LINQStringBuilder.BuildSelect(rows);


                // **** testing using string to define Type

                // https://stackoverflow.com/questions/11107536/convert-string-to-type-in-c-sharp

                //string typeDefinition = $"TestEngDb.TestEngContext, {tableName}";
                //var objectType = Type.GetType(typeDefinition);
                //dynamic instantiatedObject = Activator.CreateInstance(objectType) as TestEngContext;

                //var instanceOfClass = new TestEngContext();
                //Type type = typeof(TestEngContext).GetNestedType(tableName);

                // https://stackoverflow.com/questions/52721697/dynamically-get-a-dbsett-by-entity-class-name
                //Type type = Type.GetType(tableName);

                //using (TestEngContext context = new TestEngContext())
                //{

                //    var tableSet = context.Set(type);

                //}
                //tableData = TableSqlQuery.QueryBasic<type>(select);

                // **** testing using string to define Type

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
                default:
                    break;
            }
            return tableData;
        }
    }
}
