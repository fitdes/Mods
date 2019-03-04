using System;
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
        public static readonly string Output_engId = "OUTPUT INSERTED.engId INTO @engId_newtable ";
        public static readonly string Select_engId = "SELECT @engId_new = engId FROM @engId_newtable;";
        public static readonly string Declare_turbId = "DECLARE @turbId1 int, @turbId2 int, @turbId3 int, @turbId4 int;";
        public static readonly string Delete_turbConfig = "DELETE FROM turbConfig WHERE engId = @engId;";
        public static readonly string End = ";";
        #endregion

        //##### query building functions #####
        public string Select(List<Column> columns, string selector = null)
        {
            //build select string
            string select = "SELECT ";
            if (selector != null)   //add selector if present e.g DISTINCT or TOP 1
            {
                select += selector + " ";
            }
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].FromVariable != null)    //select from a variable (INSERT) e.g INSERT (column) SELECT @Variable
                {
                    select += "@" + columns[i].FromVariable;
                }
                else
                {
                    //before column name
                    if (columns[i].ToVariable != null)    //select into sql variable e.g SELECT @Variable = Column
                    {
                        select += "@" + columns[i].ToVariable + " = ";
                    }
                    if (columns[i].Parameterized)   //if column is parameterized e.g. SELECT @Parameter (params have same name as columns)
                    {
                        select += "@";
                    }
                    if (columns[i].Join != null)    //if column is involved in inner join e.g. SELECT a.Column
                    {
                        select += columns[i].Join + ".";
                    }
                    //columnname
                    if (columns[i].JoinName != null)    //if joined column has different name in joined table than in main table
                    {
                        select += columns[i].JoinName;
                    }
                    else
                    {
                        select += columns[i].Name;  //add column name
                    }
                    //after column name
                    if (columns[i].Alias != null)   //add alias if not null
                    {
                        select += " AS '" + columns[i].Alias + "'";
                    }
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
            //note on INSERT statements:
            //always use INSERT INTO table SELECT (columns/variables) FROM other table WHERE etc.
            //instead of INSERT INTO table VALUES (values)
            //much more versatile and easier to read
        }

        public string Update(List<Column> columns, string table)
        {
            string update = "UPDATE " + table + " SET ";
            for (int i = 0; i < columns.Count; i++)
            {
                update += columns[i].Name + " = ";
                if (columns[i].Join != null)
                {
                    update += columns[i].Join + "." + columns[i].Name;
                }
                else
                {
                    update += "@";
                    if (columns[i].ToVariable != null)
                    {
                        update += columns[i].ToVariable;
                    }
                    else //parameterized
                    {
                        update += columns[i].Name;   //also need to add a parameter to query of same name
                    }
                }
                if (i < columns.Count - 1)
                {
                    update += ", ";
                }
                else
                {
                    update += " ";
                }
            }
            return update;
        }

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
                from += "dbo." + tables[i].Name + " ";
                if (tables[i].Alias != null)
                {
                    from += "AS " + tables[i].Alias;
                }
                if (tables[i].InnerJoins != null)
                {
                    for (int u = 0; u < tables[i].InnerJoins.Count; u++)
                    {
                        from += " INNER JOIN dbo." + tables[i].InnerJoins[u].Table;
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
                if (i < tables.Count - 1)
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
        public string Where(List<Filter> filters, string clear = null)
        {
            //##### add functionality for (filterA OR filterB) AND filterC etc? #####

            ClearSession ss = new ClearSession(); //created class to clear variables for table sorting/filtering
            string where = null;
            if (filters != null)    //otherwise just return no filter string
            {
                for (int i = 0; i < filters.Count; i++)
                {
                    if (i == 0)
                    {
                        if (filters[i].Type == "default")
                        {
                            ss.Table(clear);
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

                            ss.Table(clear);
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
                    else if (filters[i].ParameterName != null)
                    {
                        where += filters[i].Type + " = @" + filters[i].ParameterName + " ";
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
            ClearSession ss = new ClearSession();
            string order = null;
            if (sort != null)
            {
                if (sort.Type == "default") //no sort --> reset sort
                {
                    ss.Table(clear);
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

        //##### sql connection setup #####
        public void Connect()
        {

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
        public void Parameterize(SqlCommand cmd, List<Column> columns, List<Filter> filters)
        {
            //token to ensure engId parameter (often in multiple queries) only gets added once --> can add similar tokens for
            //other often repeated parameter values
            bool engId_token = false;
            //add parameters for all columns where "parameterized" attribute is true
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].Parameterized)
                {
                    if (columns[i].ParameterName != null)
                    {
                        if (columns[i].Value == null || columns[i].Value == "")
                        {
                            cmd.Parameters.AddWithValue("@" + columns[i].ParameterName, DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@" + columns[i].ParameterName, columns[i].Value);
                        }
                    }
                    else
                    {
                        if (columns[i].Value == null || columns[i].Value == "")
                        {
                            cmd.Parameters.AddWithValue("@" + columns[i].Name, DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@" + columns[i].Name, columns[i].Value);
                        }
                    }
                }
            }
            for (int i = 0; i < filters.Count; i++)
            {
                if (!engId_token)
                {
                    if (filters[i].ParameterName != null)
                    {
                        if (filters[i].Value == null || filters[i].Value == "")
                        {
                            cmd.Parameters.AddWithValue("@" + filters[i].ParameterName, DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@" + filters[i].ParameterName, filters[i].Value);
                        }
                    }
                    else
                    {
                        if (filters[i].Value == null || filters[i].Value == "")
                        {
                            cmd.Parameters.AddWithValue("@" + filters[i].Type, DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@" + filters[i].Type, filters[i].Value);
                        }
                    }
                }
                if (filters[i].Type == "engId")
                {
                    engId_token = true;
                }
            }
        }
    }

    //custom data types for data input to functions
    public class Column
    {
        public string Name;                     //column name
        public string Alias = null;             //nickname e.g. SELECT Name AS 'Alias' etc.
        public string ToVariable = null;        //select value TO a sql variable in SELECT statement e.g SELECT @ToVariable = Name
        public string FromVariable = null;      //select value FROM a variable e.g INSERT INTO (table) (Name) SELECT @FromVariable
        public bool Parameterized = false;      //if being used in INSERT INTO ... SELECT --> then selecting a value from a parameter
        public string ParameterName = null;     //if parameter name is different from column name (e.g. in a loop), otherwise same as column
        public string Value = null;             //value for parameter --> need to be used for INSERT and UPDATE queries
        public string Join = null;              //if selecting from joined table e.g. SELECT Join.Name FROM table INNER JOIN etc.
        public string JoinName = null;          //if name of column in joined table is different to main table, otherwise same
        //columns can only be one of the three of joined, parameterized, or variablized
    }
    public class Table
    {
        public string Name;
        public string Alias = null;                 //alias for joins e.g. ...FROM Name AS Alias INNER JOIN etc.
        public List<InnerJoin> InnerJoins = null;   //list of inner joins related to this table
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
        public string ParameterName = null; //if parameter has a different name to column (e.g in a loop) --> otherwise same as column
        public string Value = null;         //parameter value
        public string Variable = null;      //read value from sql variable e.g. WHERE type = @sql_variable --> doesn't add parameter
        public bool Or = false;             //replace AND with OR
        public string Join = null;          //for if table is from a joined table (optional)
                                            //e.g. WHERE Join.Name = @Name
                                            //value is used to set parameters --> command.Parameters.AddWithValue(@Name, Value)
    }
    public class Sort
    {
        public string Type;
        public string Order;
        public string Join = null;      //if sorting by a column from another column joined to the main table
    }
}