using System.Collections.Generic;
using System.Data.SqlClient;

namespace MODS.Services
{
    public class SqlQueries
    {
        //collection of methods and classes allowing user to build modular, parameterized sql queries using lists of objects

        #region fixed queries
        //declare commands --> variables and tables
        public static readonly string Declare_engId = "DECLARE @engId_newtable TABLE(engId INT); DECLARE @engId_new INT;";
        public static readonly string Output_engId = "OUTPUT INSERTED.engId INTO @engId_newtable;";
        public static readonly string Select_engId = "SELECT @engId_new = @engId FROM @engId_newtable;";
        public static readonly string Declare_turbId = "DECLARE @turbId1 int, @turbId2 int, @turbId3 int, @turbId4 int;";
        public static readonly string Delete_turbConfig = "DELETE FROM turbConfig WHERE engId = @engId;";
        #endregion

        //##### query building functions #####
        public string Select(List<Column> columns, string selector = null)
        {
            //optional selector input is for select query modifiers e.g. DISTINCT or TOP 1 etc.

            //build select string
            string select = "SELECT ";
            if (selector != null)   //add selector if present
            {
                select += selector + " ";
            }
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].Variable != null)    //select into sql variable e.g. @sql_variable = column
                {
                    select += "@" + columns[i].Variable + " = ";
                }
                if (columns[i].Parameterized)   //if column is parameterized --> need to make sure there is a matching parameter with same name
                {
                    select += "@";
                }
                if (columns[i].Join != null)    //if column is involved in inner join
                {
                    select += columns[i].Join + ".";
                }
                select += columns[i].Name;  //add column name
                if (columns[i].Alias != null)   //add alias if not null
                {
                    select += " AS '" + columns[i].Alias + "'";
                }
                if (i < columns.Count - 1)  //for all but last column in list add a comma, else add a space
                {
                    select += ", ";
                }
                else
                {
                    select += " ";
                }
            }
            return select;
        }

        public string Insert(List<Column> columns, string table)
        {
            string insert = "INSERT INTO " + table + " (";
            for (int i = 0; i < columns.Count; i++) //add all column names
            {
                insert += columns[i].Name;
                if (i < columns.Count - 1)  //add a comma for all but last column
                {
                    insert += ", ";
                }
            }
            insert += ") ";
            return insert;
        }
        /*public string Values(List<Column> columns)
        {

        }*/

        //update/set





        public string From(List<Table> tables)
        {
            string from = "FROM ";
            for (int i = 0; i < tables.Count; i++)
            {
                //add same number of opening braces as inner joins
                if (tables[i].InnerJoins != null)
                {
                    from += new string('(', tables[i].InnerJoins.Count);
                }
                from += tables[i].Name + " ";
                if (tables[i].Alias != null)
                {
                    from += "AS " + tables[i].Alias + " ";
                }
                if (tables[i].InnerJoins != null)
                {
                    for (int u = 0; u < tables[i].InnerJoins.Count; u++)
                    {
                        from += "INNER JOIN dbo." + tables[i].InnerJoins[u].Table;
                        from += " AS " + tables[i].InnerJoins[u].AliasB;
                        from += " ON " + tables[i].InnerJoins[u].AliasA + "." + tables[i].InnerJoins[u].ColumnA;
                        from += " = " + tables[i].InnerJoins[u].AliasB + ".";
                        if (tables[i].InnerJoins[u].ColumnB != null)    //if name has been provided for both columns
                        {
                            from += tables[i].InnerJoins[u].ColumnB;
                        }
                        else    //most of the time, name is the same --> use the ColumnA so ColumnB can be left blank
                        {
                            from += tables[i].InnerJoins[u].ColumnA;
                        }
                        from += ")";
                    }
                }
                if (i != tables.Count - 1)
                {
                    from += ", ";
                }
                else
                {
                    from += " ";
                }
            }
            return from;
        }
        public string Where(List<Filter> filters, string clear)
        {
            //##### add functionality for (filterA OR filterB) AND filterC etc? #####

            Session ss = new Session(); //created class to clear variables for table sorting/filtering
            string where = null;
            if (filters != null)    //otherwise just return no filter string
            {
                for (int i = 0; i < filters.Count; i++)
                {
                    if (i == 0)
                    {
                        if (filters[i].Type == "default")
                        {
                            ss.ClearTable(clear);
                            return ""; //reset filters if no filtering selected
                        }
                        else
                        {
                            where += "WHERE ";
                        }
                    }
                    else
                    {
                        if (filters[i].Type == "default")
                        {

                            ss.ClearTable(clear);
                            return "";  //reset filters
                        }
                        else
                        {
                            if (filters[i].Or)  //if filter is or
                            {
                                where += "OR ";
                            }
                            else
                            {
                                where += "AND ";
                            }
                        }
                    }
                    if (filters[i].Join != null)    //if filtered column is part of a joined table
                    {
                        where += filters[i].Join + ".";
                    }
                    if (filters[i].Variable != null)    //if getting value from sql variable
                    {
                        where += filters[i].Type + " = @" + filters[i].Variable + " ";
                    }
                    else    //if getting value from parameter as normal
                    {
                        where += filters[i].Type + " = @" + filters[i].Type + " ";
                    }
                }
            }
            return where;
        }
        public string Order(Sort sort, string clear)
        {
            Session ss = new Session();
            string order = null;
            if (sort != null)
            {
                if (sort.Type == "default") //no sort --> reset sort
                {
                    ss.ClearTable(clear);
                    return "";
                }
                else
                {
                    order = "ORDER BY ";
                    if (sort.Join != null)
                    {
                        order += sort.Join + ".";
                    }
                    order += sort.Type + " " + sort.Order + ";";    //add semicolon as order by is always last line of command
                }
            }
            return order;
        }

        //##### query execution functions #####
        public void ExecuteNoReturn(string query)
        {

        }
        public List<string> ExecuteList(string query)
        {
            return new List<string>();
        }
        public string ExecuteTable(string query)
        {
            return "";
        }
        public string ExecuteDropdown(string query)
        {
            return "";
        }

        //##### query parameterization #####
        public void Parameterize(SqlCommand command, List<string> parameters, List<string> values)
        {

        }
    }

    //custom data types for data input to functions
    public class Column
    {
        public string Name;
        public string Alias = null; //default to no alias
        public string Variable = null;  //allows to select value into sql variable
        public bool Parameterized = false;  //default to no parameter
        public string Join = null;  //for selecting columns from joined tables --> default to no join
    }
    public class Table
    {
        public string Name;
        public string Alias = null; //alias for joins
        public List<InnerJoin> InnerJoins = null;
    }
    public class InnerJoin
    {
        public string Table;            //table to join
        public string AliasA;           //name given to target table --> not necessarily main table which (can be a join on a join)
        public string AliasB;           //name given to joined table
        public string ColumnA;          //column to join on main table
        public string ColumnB = null;   //column to join on joined table --> null because column name is usually the same for both tables --> use A
                                        //e.g. INNER JOIN dbo.Table AS AliasB ON AliasA.ColumnA = AliasB.ColumnB
    }
    public class Filter
    {
        public string Type;
        public string Value;
        public string Variable = null;  //read value from sql variable e.g. WHERE type = @sql_variable --> no need to add parameter
        public bool Or = false;         //replace AND with OR
        public string Join = null;      //for if table is from a joined table (optional)
                                        //e.g. WHERE Join.Name = @Name
                                        //value is used to set parameters --> command.Parameters.AddWithValue(@Name, Value)
    }
    public class Sort
    {
        public string Type;
        public string Order;
        public string Join = null;
    }
}