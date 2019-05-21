using Microsoft.AspNetCore.Http;
using MODS.FormsTablesLib;
using MODS.Utils.SessionUtils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace MODS.Tools
{
    public class SqlQueries
    {
        //collection of methods and classes allowing user to build modular, parameterized sql queries using lists of objects

        #region fixed queries - general
        public static readonly string End = ";";
        #endregion
        #region fixed queries - engineConfig
        //declare commands --> variables and tables
        public static readonly string Declare_engId_engineConfig_new = "DECLARE @engId_newtable TABLE(engId INT); DECLARE @engId_new INT; ";
        public static readonly string Output_engId_engineConfig_new = "OUTPUT INSERTED.engId INTO @engId_newtable ";
        public static readonly string Select_engId_engineConfig_new = "SELECT @engId_new = engId FROM @engId_newtable; ";
        public static readonly string Declare_turbId_engineConfig_new = "DECLARE @turbId1 int, @turbId2 int, @turbId3 int, @turbId4 int;";
        #endregion
        #region fixed queries - newBoost
        public static readonly string Declare_turbTypeId_newBoost_new = "DECLARE @turbTypeId_table TABLE(turbTypeId INT); DECLARE @turbTypeId_new INT;";
        public static readonly string Output_turbTypeId_newBoost_new = "OUTPUT INSERTED.turbTypeId INTO @turbTypeId_table ";
        public static readonly string Select_turbTypeId_newBoost_new = "SELECT @turbTypeId_new = turbTypeId FROM @turbTypeId_table;";
        public static readonly string Declare_turbTypeId_newBoost_existing = "DECLARE @turbTypeId_existing INT;";
        #endregion
        #region fixed queries - newCam
        public static readonly string Declare_camTypeId_newCam_new = "DECLARE @camTypeId_table TABLE(camTypeId INT); DECLARE @camTypeId_new INT;";
        public static readonly string Output_camTypeId_newCam_new = "OUTPUT INSERTED.camTypeId INTO @camTypeId_table ";
        public static readonly string Select_camTypeId_newCam_new = "SELECT @camTypeId_new = camTypeId FROM @camTypeId_table;";
        public static readonly string Declare_camTypeId_newCam_existing = "DECLARE @camTypeId_existing INT;";
        #endregion
        #region fixed queries - newHead
        public static readonly string Declare_headId_newHead = "DECLARE @headId_table TABLE(headId INT); DECLARE @headId_new INT;";
        public static readonly string Output_headId_newHead = "OUTPUT INSERTED.headId INTO @headId_table ";
        public static readonly string Select_headId_newHead = "SELECT @headId_new = headId FROM @headId_table;";
        #endregion
        #region fixed queries - newInjector
        public static readonly string Declare_injTypeId_newInjector_new = "DECLARE @injTypeId_table TABLE(injTypeId INT); DECLARE @injTypeId_new INT;";
        public static readonly string Output_injTypeId_newInjector_new = "OUTPUT INSERTED.injTypeId INTO @injTypeId_table ";
        public static readonly string Select_injTypeId_newInjector_new = "SELECT @injTypeId_new = injTypeId FROM @injTypeId_table;";
        public static readonly string Declare_injTypeId_newInjector_existing = "DECLARE @injTypeId_existing INT;";
        #endregion
        #region fixed queries - newPiston
        public static readonly string Declare_pistonId_newPiston = "DECLARE @pistonId_table TABLE(pistonId INT); DECLARE @pistonId_new INT;";
        public static readonly string Output_pistonId_newPiston = "OUTPUT INSERTED.pistonId INTO @pistonId_table ";
        public static readonly string Select_pistonId_newPiston = "SELECT @pistonId_new = pistonId FROM @pistonId_table;";
        #endregion
        #region fixed queries - newOil
        #endregion
        #region fixed queries - newCoolant 
        #endregion

        //##### query building functions #####
        public string Select(List<SqlColumn> columns, string selector = null)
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
                else if (columns[i].FromFunction != null)
                {
                    select += columns[i].FromFunction;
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
                    else if (columns[i].ParameterName != null)
                    {
                        select += columns[i].ParameterName;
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

        public string Insert(List<SqlColumn> columns, string table)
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

        public string Update(List<SqlColumn> columns, string table)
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

        public string From(List<SqlTable> tables)
        {
            string from = "FROM ";
            for (int i = 0; i < tables.Count; i++)
            {
                //add same number of opening braces as inner joins
                if (tables[i].Joins != null)
                {
                    from += new string('(', tables[i].Joins.Count);
                }
                from += "dbo." + tables[i].Name + " ";
                if (tables[i].Alias != null)
                {
                    from += "AS " + tables[i].Alias;
                }
                if (tables[i].Joins != null)
                {
                    for (int u = 0; u < tables[i].Joins.Count; u++)
                    {
                        if (u == 0)
                        {
                            from += " ";
                        }
                        from += tables[i].Joins[u].Type;
                        from += " JOIN dbo." + tables[i].Joins[u].Table;
                        from += " AS " + tables[i].Joins[u].AliasB;
                        from += " ON " + tables[i].Joins[u].AliasA + "." + tables[i].Joins[u].ColumnA;
                        from += " = " + tables[i].Joins[u].AliasB + ".";
                        if (tables[i].Joins[u].ColumnB != null)    //if name has been provided for both columns
                        {
                            from += tables[i].Joins[u].ColumnB;
                        }
                        else    //most of the time, name is the same --> use the ColumnA so ColumnB can be left blank
                        {
                            from += tables[i].Joins[u].ColumnA;
                        }
                        from += ")";
                    }
                }
                if (i < tables.Count - 1)
                {
                    from += ",";
                }
            }
            from += " ";
            return from;
        }
        public string Where(List<SqlFilter> filters, string clear = null)
        {
            //##### add functionality for (filterA OR filterB) AND filterC etc? #####

            string where = null;
            for (int i = 0; i < filters.Count; i++) //if filter list is empty, count = 0 --> return null string
            {
                if (i == 0)
                {
                    if (filters[i].Type == "default")
                    {
                        ClearSession.Table(clear);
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

                        ClearSession.Table(clear);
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
            return where;
        }
        public string Order(List<SqlSort> sorts, string clear = null)
        {
            string order = null;
            for (int i = 0; i < sorts.Count; i++)
            {
                if (sorts[i].Type == "default") //if any sort is default, return no sort query
                {
                    ClearSession.Table(clear);
                    return "";
                }
                else
                {
                    if (i == 0)
                    {
                        order += "ORDER BY ";
                    }
                    else
                    {
                        order += ", ";
                    }
                    if (sorts[i].Join != null)
                    {
                        order += sorts[i].Join + ".";
                    }
                    order += sorts[i].Type + " " + sorts[i].Order;
                    if (i == sorts.Count - 1)
                    {
                        order += ";";   //semicolon as order is last line of query
                    }
                }
            }
            return order;
        }

        //##### sql connection setup #####
        public void Connect(SqlConnection con)
        {
            con.ConnectionString = "Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;";
        }

        //##### query execution functions #####
        public void ExecuteVoid(SqlConnection con, string query, List<SqlColumn> columns, List<SqlFilter> filters = null)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            Parameterize(cmd, columns, filters);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public List<string> ExecuteList(SqlConnection con, string query, List<SqlColumn> columns,
            List<SqlFilter> filters = null, string sessionArea = null, List<string> sessionVariables = null)    //execute query and return string list of values
        {
            List<string> data = new List<string>();

            //instantiate query
            SqlCommand cmd = new SqlCommand(query, con);

            //parameterize query --> method below
            Parameterize(cmd, columns, filters);

            //open connection
            con.Open();

            //read data using data reader object
            SqlDataReader rdr = cmd.ExecuteReader();
            //instantiate httpcontext accessor to store data in session
            HttpContextAccessor access = new HttpContextAccessor();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    if (!string.IsNullOrEmpty(rdr.GetValue(i).ToString()))  //if string is not null
                    {
                        //add all data to a list
                        data.Add(rdr.GetValue(i).ToString());
                    }
                    if (sessionArea != null)    //store data in session if required
                    {
                        access.HttpContext.Session.SetString(sessionArea + "_" + sessionVariables[i], rdr.GetValue(i).ToString()); //store all data irrespective of null to pass to form
                    }
                }
            }
            //close reader and connection
            rdr.Close();
            con.Close();

            //return data list and column/row values
            return data;
        }
        public List<TableRow> ExecuteTable(SqlConnection con, string query, List<SqlColumn> sqlColumns,
            List<SqlFilter> sqlFilters)
        {
            //execute sql query and return a list of table rows such that they can be passed to html table building function
            List<TableRow> tableRows = new List<TableRow>();
            List<List<TableColumn>> tableColumns = new List<List<TableColumn>>();

            //instantiate query
            SqlCommand cmd = new SqlCommand(query, con);

            //parameterize query --> method below
            Parameterize(cmd, sqlColumns, sqlFilters);

            //open connection
            con.Open();

            //read data using data reader object
            SqlDataReader rdr = cmd.ExecuteReader();
            int rowNo = 0;
            while (rdr.Read())
            {
                tableRows.Add(new TableRow());
                tableColumns.Add(new List<TableColumn>());
                if (rowNo == 0)
                {
                    tableRows.Add(new TableRow());                  //add another row and columns list to store both headings and first row values
                    tableColumns.Add(new List<TableColumn>());
                }
                for (int i = 0; i < rdr.FieldCount; i++)    //body
                {
                    if (rowNo == 0)
                    {
                        tableColumns[rowNo].Add(new TableColumn { Value = rdr.GetName(i).ToString() }); //headings
                        tableColumns[rowNo + 1].Add(new TableColumn { Value = rdr.GetValue(i).ToString() });//data
                    }
                    else
                    {
                        tableColumns[rowNo].Add(new TableColumn { Value = rdr.GetValue(i).ToString() });//data
                    }
                }
                tableRows[rowNo].Columns = tableColumns[rowNo];
                rowNo++;
                if (rowNo == 1)
                {
                    tableRows[rowNo].Columns = tableColumns[rowNo]; //set first set of values to row
                    rowNo++;    //increment twice as have added two rows --> headers and first value row
                }
            }

            //close reader and connection
            rdr.Close();
            con.Close();

            return tableRows;
        }
        public bool ExecuteBool(SqlConnection con, string query, List<SqlColumn> columns, List<SqlFilter> filters)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            Parameterize(cmd, columns, filters);
            con.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            bool check = false;
            while (rdr.Read())
            {
                check = true;   //if data is returned by query, set true --> function used to check if given data exists
            }
            rdr.Close();
            con.Close();
            return check;
        }

        //##### query parameterization #####
        public void Parameterize(SqlCommand cmd, List<SqlColumn> columns, List<SqlFilter> filters = null)
        {
            //as parameters are added to query, also add to list --> compare each new column/filter to list to ensure parameters can't get
            //added more than once
            List<string> added_parameters = new List<string>();

            //add parameters for all columns where "parameterized" attribute is true
            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].Parameterized)   //if column needs a parameter
                {
                    if (added_parameters.Contains(columns[i].Name) && columns[i].ParameterName == null)    //skip adding parameter if it has already been added unless it has a unique param name
                    {
                        if (i < columns.Count - 1)  //skip to next value
                        {
                            continue;   //go to next iteration of loop
                        }
                        else    //or exit loop if last index --> avoids index out of range error
                        {
                            break;
                        }
                    }
                    else
                    {
                        added_parameters.Add(columns[i].Name);  //otherwise add new value to list
                    }
                    if (columns[i].ParameterName != null)
                    {
                        if (columns[i].Value == null || columns[i].Value == "")
                        {
                            cmd.Parameters.AddWithValue("@" + columns[i].ParameterName, DBNull.Value);
                        }
                        else
                        {
                            if (columns[i].ByteArray)   //convert to byte array to store in db
                            {
                                cmd.Parameters.AddWithValue("@" + columns[i].ParameterName, Encoding.ASCII.GetBytes(columns[i].Value));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@" + columns[i].ParameterName, columns[i].Value);
                            }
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
                            if (columns[i].ByteArray)
                            {
                                cmd.Parameters.AddWithValue("@" + columns[i].Name, Encoding.ASCII.GetBytes(columns[i].Value));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@" + columns[i].Name, columns[i].Value);
                            }
                        }
                    }
                }
            }
            if (filters != null)
            {
                for (int i = 0; i < filters.Count; i++)
                {
                    if (added_parameters.Contains(filters[i].Type) && filters[i].ParameterName == null) //still add param if alternative name specified
                    {
                        if (i < filters.Count - 1)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        added_parameters.Add(filters[i].Type);
                    }
                    if (filters[i].ParameterName != null)
                    {
                        if (filters[i].Value == null || filters[i].Value == "")
                        {
                            cmd.Parameters.AddWithValue("@" + filters[i].ParameterName, DBNull.Value);
                        }
                        else
                        {
                            if (filters[i].ByteArray)
                            {
                                cmd.Parameters.AddWithValue("@" + filters[i].ParameterName, Encoding.ASCII.GetBytes(filters[i].Value));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@" + filters[i].ParameterName, filters[i].Value);
                            }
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
                            if (filters[i].ByteArray)
                            {
                                cmd.Parameters.AddWithValue("@" + filters[i].Type, Encoding.ASCII.GetBytes(filters[i].Value));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@" + filters[i].Type, filters[i].Value);
                            }
                        }
                    }
                }
            }
        }
    }

    //custom data types for data input to functions
    public class SqlColumn
    {
        public string Name { get; set; }                     //column name
        public string Alias = null;             //nickname e.g. SELECT Name AS 'Alias' etc.
        public string ToVariable = null;        //select value TO a sql variable in SELECT statement e.g SELECT @ToVariable = Name
        public string FromVariable = null;      //select value FROM a variable e.g INSERT INTO (table) (Name) SELECT @FromVariable
        public string FromFunction = null;      //select value from sql function
        public bool Parameterized = false;      //if being used in INSERT INTO ... SELECT --> then selecting a value from a parameter
        public string ParameterName = null;     //if parameter name is different from column name (e.g. in a loop), otherwise same as column
        public string Value = null;             //value for parameter --> need to be used for INSERT and UPDATE queries
        public bool ByteArray = false;      //if value is byte array --> converts parameter to byte[]
        public string Join = null;              //if selecting from joined table e.g. SELECT Join.Name FROM table INNER JOIN etc.
        public string JoinName = null;          //if name of column in joined table is different to main table, otherwise same
                                                //columns can only be one of the three of joined, parameterized, or variablized
    }
    public class SqlTable
    {
        public string Name;
        public string Alias = null;                 //alias for joins e.g. ...FROM Name AS Alias INNER JOIN etc.
        public List<SqlJoin> Joins = null;      //list of inner joins related to this table
    }
    public class SqlJoin
    {
        public string Type;             //type of join e.g. INNER, LEFT etc.
        public string Table;            //table to join
        public string AliasA;           //name given to target table --> not necessarily main table which (can be a join on a join)
        public string AliasB;           //name given to joined table
        public string ColumnA;          //column to join on main table
        public string ColumnB = null;   //column to join on joined table --> null because column name is usually the same for both tables --> use A
                                        //e.g. Type JOIN dbo.Table AS AliasB ON AliasA.ColumnA = AliasB.ColumnB
    }
    public class SqlFilter
    {
        public string Type;
        public string ParameterName = null; //if parameter has a different name to column (e.g in a loop) --> otherwise same as column
        public string Value = null;         //parameter value
        public bool ByteArray = false;  //if parameter value is byte array (e.g storing pdf)
        public string Variable = null;      //read value from sql variable e.g. WHERE type = @sql_variable --> doesn't add parameter
        public bool Or = false;             //replace AND with OR
        public string Join = null;          //for if table is from a joined table (optional)
                                            //e.g. WHERE Join.Name = @Name
                                            //value is used to set parameters --> command.Parameters.AddWithValue(@Name, Value)
    }
    public class SqlSort
    {
        public string Type;
        public string Order;
        public string Join = null;      //if sorting by a column from another column joined to the main table
    }
}