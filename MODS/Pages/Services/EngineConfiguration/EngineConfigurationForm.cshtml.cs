using System;
using System.Reflection;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using MODS.Tools;
using MODS.Services;

namespace MODS.Pages.Services.EngineConfiguration
{
    public class EngineConfigurationFormModel : PageModel
    {
        //bind form data to server-side properties --> "FormData" class must be defined for every page
        [BindProperty]
        public EngineData Engine_Data { get; set; }
        [BindProperty]
        public BoostRequired Boost_Required { get; set; }
        [BindProperty]
        public OilData Oil_Data { get; set; }
        [BindProperty]
        public CoolantData Coolant_Data { get; set; }
        [BindProperty]
        public BlockGeometry Block_Geometry { get; set; }
        [BindProperty]
        public BoostNo Boost_No { get; set; }
        [BindProperty]
        public BoostUnitData Boost1 { get; set; }
        [BindProperty]
        public BoostUnitData Boost2 { get; set; }
        [BindProperty]
        public BoostUnitData Boost3 { get; set; }
        [BindProperty]
        public BoostUnitData Boost4 { get; set; }

        //load saved data if previously saved form is being updated/edited
        public int LoadData()
        {
            //replace with session.clearform
            //clear session variables first to avoid previous values being loaded into form
            HttpContext.Session.Remove("engineconfig_project");
            HttpContext.Session.Remove("engineconfig_location");
            HttpContext.Session.Remove("engineconfig_enginetype");
            HttpContext.Session.Remove("engineconfig_oilmanufacturer");
            HttpContext.Session.Remove("engineconfig_oiltype");
            HttpContext.Session.Remove("engineconfig_oilgrade");
            HttpContext.Session.Remove("engineconfig_clttype");
            HttpContext.Session.Remove("engineconfig_cltratio");
            for (int i = 1; i <= 4; i++)
            {
                HttpContext.Session.Remove("engineconfig_boost" + i + "type");
                HttpContext.Session.Remove("engineconfig_boost" + i + "cust");
                HttpContext.Session.Remove("engineconfig_boost" + i + "sn");
                HttpContext.Session.Remove("engineconfig_boost" + i + "loc");
            }
            HttpContext.Session.Remove("engineconfig_boostno");

            //use page url to determine form type and unique engine id
            string form_type = RouteData.Values["text"].ToString();
            int engine_id = Convert.ToInt32(RouteData.Values["id"]);

            if (form_type == "new")	//exit if form is new --> no data to load
            {
                return 0;
            }
            //otherwise load data from sql db

            SqlQueries sql = new SqlQueries();  //instantiate sql queries class

            //set filter (engId), same for all queries --> do first
            List<Filter> filters = new List<Filter>
            {
                new Filter { Type = "engId", Value = engine_id.ToString() }
            };

            //##### engine query #####
            List<Column> eng_columns = new List<Column>
            {
                new Column { Name = "engNumb" },
                new Column { Name = "engDesc" },
                new Column { Name = "(projectCode + ' ' + engineType)" },
                new Column { Name = "locationType" },
                new Column { Name = "engType" },
                new Column { Name = "cylNo" },
                new Column { Name = "capacity" },
                new Column { Name = "bore" },
                new Column { Name = "stroke" },
                new Column { Name = "crankOffset" },
                new Column { Name = "rodLength" },
                new Column { Name = "cr" },
                new Column { Name = "crankThrow" },
                new Column { Name = "pinOffset" }
            };
            List<Table> eng_tables = new List<Table>
            {
                new Table { Name = "eng", Alias = "a", InnerJoins = new List<InnerJoin>
                {
                    new InnerJoin { Table = "locationType", AliasA = "a", AliasB = "b", ColumnA = "locationTypeId" },
                    new InnerJoin { Table = "project", AliasA = "a", AliasB = "c", ColumnA = "projectId" },
                    new InnerJoin { Table = "engType", AliasA = "a", AliasB = "d", ColumnA = "engTypeId" }
                }}
            };
            string eng_query = sql.Select(eng_columns) +
                sql.From(eng_tables) +
                sql.Where(filters, null);

            //##### oil query #####
            List<Column> oil_columns = new List<Column>
            {
                new Column { Name = "oilManufacturer" },
                new Column { Name = "oilRange" },
                new Column { Name = "oilGrade" }
            };
            List<Table> oil_tables = new List<Table>
            {
                new Table { Name = "oil", Alias = "a", InnerJoins = new List<InnerJoin>
                {
                    new InnerJoin { Table = "oilType", AliasA = "a", AliasB = "b", ColumnA = "oilTypeId" }
                }}
            };
            string oil_query = sql.Select(oil_columns) +
                sql.From(oil_tables) +
                sql.Where(filters, null);

            //##### coolant query #####
            List<Column> clt_columns = new List<Column>
            {
                new Column { Name = "coolantType" },
                new Column { Name = "coolantRatio" }
            };
            List<Table> clt_tables = new List<Table>
            {
                new Table { Name = "coolant", Alias = "a", InnerJoins = new List<InnerJoin>
                {
                    new InnerJoin { Table = "coolantType", AliasA = "a", AliasB = "b", ColumnA = "coolantTypeId" }
                }}
            };
            string clt_query = sql.Select(clt_columns) +
                sql.From(clt_tables) +
                sql.Where(filters, null);

            //##### turbo queries #####

            //##### location #####
            List<Column> turbloc_columns = new List<Column>();
            for (int i = 1; i <= 4; i++)
            {
                turbloc_columns.Add(new Column { Name = "turbLoc" + i });
            }
            List<Table> turbloc_tables = new List<Table>
            {
                new Table { Name = "turbConfig" }
            };
            string turbloc_query = sql.Select(turbloc_columns) +
                sql.From(turbloc_tables) +
                sql.Where(filters, null);

            //##### data #####
            List<Column> turbconfig_columns = new List<Column>();
            for (int i = 1; i <= 4; i++)
            {
                turbconfig_columns.Add(new Column { Name = "turbId" + i, Variable = "turbId" + i });    //@turbId_ = turbId_
            }
            List<Table> turbconfig_tables = new List<Table>
            {
                new Table { Name = "turbConfig" }
            };
            List<Column> turbdata_columns = new List<Column>
            {
                new Column { Name = "boostingType" },
                new Column { Name = "customerPn" },
                new Column { Name = "turbSn" }
            };
            List<Table> turbdata_tables = new List<Table>
            {
                new Table { Name = "turbo", Alias = "a", InnerJoins = new List<InnerJoin>
                {
                    new InnerJoin { Table = "turbType", AliasA = "a", AliasB = "b", ColumnA = "turbTypeId" },
                    new InnerJoin { Table = "boostingType", AliasA = "b", AliasB = "c", ColumnA = "boostingTypeId" }
                }}
            };
            List<Filter> turbdata_filters = new List<Filter>();
            for (int i = 1; i <= 4; i++)
            {
                turbdata_filters.Add(new Filter { Type = "turbId", Value = null, Variable = "turbId" + i, Or = true }); //make equal to sql variable values
            }
            string turb_query = SqlQueries.Declare_turbId +  //declare variables
                sql.Select(turbconfig_columns, "TOP 1") +   //select turbid values into variables
                sql.From(turbconfig_tables) +               //from turbconfig table
                sql.Where(filters, null) +                  //where engid matches form
                sql.Order(new Sort { Type = "turbConfigUpdated", Order = "DESC" }, null) +  //sort by most recent
                sql.Select(turbdata_columns) +              //now get turbo data
                sql.From(turbdata_tables) +                 //from turbo table joined to turbType and boostingType
                sql.Where(turbdata_filters, null) +         //where turbId = variable values
                sql.Order(new Sort { Type = "turbAdded", Order = "ASC" }, null);            //sort by most recent again

            using (SqlConnection engineconfig_load_con = new SqlConnection())
            {
                //sql command executor --> pass list of queries and return types to function which sets up connection and then 
                //executes all queries in order
                //also pass a list of columns (with parameterized field) to parameterize queries
                engineconfig_load_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                //query engine table
                SqlCommand engineconfig_engload_cmd = new SqlCommand(eng_query, engineconfig_load_con);

                //parameterise id --> comes from url which can be edited by user
                engineconfig_engload_cmd.Parameters.AddWithValue("@engId", engine_id);

                engineconfig_load_con.Open();

                //instantiate lists to hold data for comparison later
                List<string> eng_list = new List<string>(); //for engine, oil and coolant data --> stores data on load
                List<string> turbloc_list = new List<string>();
                List<string> turb_list = new List<string>();    //for boost unit data

                SqlDataReader engineconfig_engload_rdr = engineconfig_engload_cmd.ExecuteReader();
                while (engineconfig_engload_rdr.Read())
                {
                    //for values in textboxes --> viewdata containers
                    //for dropdown boxes/radio buttons --> session variables

                    //##### CHANGE ALL VD to SESSION #####
                    ViewData["enginenumber"] = engineconfig_engload_rdr.GetValue(0);
                    ViewData["description"] = engineconfig_engload_rdr.GetValue(1);
                    HttpContext.Session.SetString("engineconfig_project", engineconfig_engload_rdr.GetValue(2).ToString());	//session variables used to select correct dropdown option --> dropdown function runs on page load
                    HttpContext.Session.SetString("engineconfig_location", engineconfig_engload_rdr.GetValue(3).ToString());
                    HttpContext.Session.SetString("engineconfig_enginetype", engineconfig_engload_rdr.GetValue(4).ToString());
                    ViewData["cylinders"] = engineconfig_engload_rdr.GetValue(5);
                    ViewData["capacitynominal"] = engineconfig_engload_rdr.GetValue(6);
                    ViewData["bore"] = engineconfig_engload_rdr.GetValue(7);
                    ViewData["stroke"] = engineconfig_engload_rdr.GetValue(8);
                    ViewData["crankoffset"] = engineconfig_engload_rdr.GetValue(9);
                    ViewData["rodlength"] = engineconfig_engload_rdr.GetValue(10);
                    ViewData["compressionratio"] = engineconfig_engload_rdr.GetValue(11);
                    ViewData["crankthrow"] = engineconfig_engload_rdr.GetValue(12);
                    ViewData["pinoffset"] = engineconfig_engload_rdr.GetValue(13);

                    for (int i = 0; i < engineconfig_engload_rdr.FieldCount; i++)
                    {
                        eng_list.Add(engineconfig_engload_rdr.GetValue(i).ToString());
                    }
                }
                engineconfig_engload_rdr.Close();
                engineconfig_load_con.Close();

                //query oil table
                SqlCommand engineconfig_oilload_cmd = new SqlCommand(oil_query, engineconfig_load_con);

                engineconfig_oilload_cmd.Parameters.AddWithValue("@engId", engine_id);

                engineconfig_load_con.Open();

                SqlDataReader engineconfig_oilload_rdr = engineconfig_oilload_cmd.ExecuteReader();
                while (engineconfig_oilload_rdr.Read())
                {
                    HttpContext.Session.SetString("engineconfig_oilmanufacturer", engineconfig_oilload_rdr.GetValue(0).ToString());
                    HttpContext.Session.SetString("engineconfig_oiltype", engineconfig_oilload_rdr.GetValue(1).ToString());
                    HttpContext.Session.SetString("engineconfig_oilgrade", engineconfig_oilload_rdr.GetValue(2).ToString());

                    for (int i = 0; i < engineconfig_oilload_rdr.FieldCount; i++)
                    {
                        eng_list.Add(engineconfig_oilload_rdr.GetValue(i).ToString());
                    }
                }
                engineconfig_oilload_rdr.Close();
                engineconfig_load_con.Close();

                //query coolant table
                SqlCommand engineconfig_cltload_cmd = new SqlCommand(clt_query, engineconfig_load_con);

                engineconfig_cltload_cmd.Parameters.AddWithValue("@engId", engine_id);

                engineconfig_load_con.Open();

                SqlDataReader engineconfig_cltload_rdr = engineconfig_cltload_cmd.ExecuteReader();
                while (engineconfig_cltload_rdr.Read())
                {
                    HttpContext.Session.SetString("engineconfig_clttype", engineconfig_cltload_rdr.GetValue(0).ToString());
                    HttpContext.Session.SetString("engineconfig_cltratio", engineconfig_cltload_rdr.GetValue(1).ToString());

                    for (int i = 0; i < engineconfig_cltload_rdr.FieldCount; i++)
                    {
                        eng_list.Add(engineconfig_cltload_rdr.GetValue(i).ToString());
                    }
                }
                engineconfig_cltload_rdr.Close();
                engineconfig_load_con.Close();

                //query turbConfig table to get turbo location strings
                SqlCommand engineconfig_turblocload_cmd = new SqlCommand(turbloc_query, engineconfig_load_con);

                engineconfig_turblocload_cmd.Parameters.AddWithValue("@engId", engine_id);

                engineconfig_load_con.Open();

                SqlDataReader engineconfig_turblocload_rdr = engineconfig_turblocload_cmd.ExecuteReader();
                while (engineconfig_turblocload_rdr.Read())
                {
                    ViewData["boost1location"] = engineconfig_turblocload_rdr.GetValue(0).ToString();
                    ViewData["boost2location"] = engineconfig_turblocload_rdr.GetValue(1).ToString();
                    ViewData["boost3location"] = engineconfig_turblocload_rdr.GetValue(2).ToString();
                    ViewData["boost4location"] = engineconfig_turblocload_rdr.GetValue(3).ToString();

                    for (int i = 0; i < engineconfig_turblocload_rdr.FieldCount; i++)
                    {
                        turbloc_list.Add(engineconfig_turblocload_rdr.GetValue(i).ToString());
                    }
                }
                engineconfig_turblocload_rdr.Close();
                engineconfig_load_con.Close();

                //query turbo table (get turbo id's from turbConfig table first)
                SqlCommand engineconfig_turbload_cmd = new SqlCommand(turb_query, engineconfig_load_con);

                engineconfig_turbload_cmd.Parameters.AddWithValue("@engId", engine_id);

                engineconfig_load_con.Open();

                SqlDataReader engineconfig_turbload_rdr = engineconfig_turbload_cmd.ExecuteReader();
                int boostno = 0;
                while (engineconfig_turbload_rdr.Read())
                {
                    boostno++;
                    HttpContext.Session.SetString("engineconfig_boost" + boostno + "type", engineconfig_turbload_rdr.GetValue(0).ToString());
                    HttpContext.Session.SetString("engineconfig_boost" + boostno + "cust", engineconfig_turbload_rdr.GetValue(1).ToString());
                    HttpContext.Session.SetString("engineconfig_boost" + boostno + "sn", engineconfig_turbload_rdr.GetValue(2).ToString());

                    for (int i = 0; i < engineconfig_turbload_rdr.FieldCount; i++)
                    {
                        turb_list.Add(engineconfig_turbload_rdr.GetValue(i).ToString());
                    }
                    turb_list.Add(turbloc_list[boostno - 1]);   //add location from previous query too
                }
                HttpContext.Session.SetInt32("engineconfig_boostno", boostno);
                engineconfig_turbload_rdr.Close();
                engineconfig_load_con.Close();

                //store value lists in session for access when saving
                HttpContext.Session.SetObject("engineconfig_englist", eng_list);
                HttpContext.Session.SetObject("engineconfig_turblist", turb_list);
                //add other lists as required

                return boostno;
            }
        }
        //save data to sql db
        public void SaveData()
        {
            //page data
            string form_type = RouteData.Values["text"].ToString();
            int engine_id = Convert.ToInt32(RouteData.Values["id"]);

            //get data from initial load from session --> for comparison
            List<string> eng_list_load = new List<string>();
            List<string> turb_list_load = new List<string>();
            eng_list_load = HttpContext.Session.GetObject<List<string>>("engineconfig_englist");
            turb_list_load = HttpContext.Session.GetObject<List<string>>("engineconfig_turblist");

            //get entered values --> engine data
            List<string> eng_list_current = new List<string>();
            List<object> eng_object = new List<object>
            {
                Engine_Data, Block_Geometry, Oil_Data, Coolant_Data
            };
            foreach (object obj in eng_object)
            {
                foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    eng_list_current.Add(Convert.ToString(prop.GetValue(obj)));
                }
            }
            //turbo data
            List<string> turb_list_current = new List<string>();
            List<object> turb_object = new List<object>
            {
                Boost1, Boost2, Boost3, Boost4
            };
            foreach (object obj in turb_object)
            {
                foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (prop.GetValue(obj) != null) //inputs not nullable so if value is null it's because the turbo doesn't exist on the form
                    {
                        turb_list_current.Add(Convert.ToString(prop.GetValue(obj)));
                    }
                }
            }
            //now pass lists to comparison function and get tokens as output --> use to build query
            ListComparison lc = new ListComparison();
            bool eng_token = false;
            bool turb_token = false;
            if (form_type != "new") //no comparison if form is new --> no values on load so no list of values
            {
                eng_token = lc.Compare(eng_list_load, eng_list_current);
                if (turb_list_load.Count != turb_list_current.Count)
                {
                    turb_token = true;  //if count has changed --> number of turbos must have changed (inputs not nullable)
                }
                else
                {
                    turb_token = lc.Compare(turb_list_load, turb_list_current);
                }
            }

            //create building blocks of sql queries
            string query = null;

            //##### eng insert and update queries #####
            List<Column> eng_columns = new List<Column>
            {
                new Column { Name = "locationTypeId", Join = "a" },
                new Column { Name = "engNumb", Parameterized = true },
                new Column { Name = "projectId", Join = "b" },
                new Column { Name = "engTypeId", Join = "c" },
                new Column { Name = "capacity", Parameterized = true },
                new Column { Name = "cylNo", Parameterized = true },
                new Column { Name = "employeeId", Join = "d" },
                new Column { Name = "bore", Parameterized = true },
                new Column { Name = "stroke", Parameterized = true },
                new Column { Name = "crankOffset", Parameterized = true },
                new Column { Name = "rodLength", Parameterized = true },
                new Column { Name = "cr", Parameterized = true },
                new Column { Name = "crankThrow", Parameterized = true },
                new Column { Name = "pinOffset", Parameterized = true },
                new Column { Name = "engDesc", Parameterized = true }
            };
            List<Table> eng_tables = new List<Table>
            {
                new Table { Name = "locationType", Alias = "a" },
                new Table { Name = "project", Alias = "b" },
                new Table { Name = "engType", Alias = "c" },
                new Table { Name = "employees", Alias = "d" }
            };
            List<Filter> eng_filters = new List<Filter>
            {
                new Filter { Type = "" }
            };

            SqlQueries sql = new SqlQueries();
            string eng_insert = SqlQueries.Declare_engId +      //declare table + variable to store engId value
                sql.Insert(eng_columns, "eng") +                //insert into listed columns in eng table
                SqlQueries.Output_engId +                       //output new engId into variable
                sql.Select(eng_columns) +                       //select columns
                sql.From(eng_tables);// +                          //from tables


            string eng_new2 =
                "WHERE a.locationType = @locationType AND b.projectCode = @projectCode AND b.engineType = @projectEng AND " +
                "c.engType = @engType AND d.userName = @userName;" +
                "SELECT @engId_new = engId FROM @engId_newtable;";
            string oil_new2 = "INSERT INTO oil (engId, oilQuantity, oilTypeId) " +
                "SELECT @engId_new, @oilQuantity, a.oilTypeId " +
                "FROM dbo.oilType AS a " +
                "WHERE a.oilManufacturer = @oilMan AND a.oilRange = @oilRange AND a.oilGrade = @oilGrade;";
            string clt_new2 = "INSERT INTO coolant (coolantQuantity, coolantTypeId, engId) " +
                "SELECT @cltQuantity, a.coolantTypeId, @engId_new " +
                "FROM dbo.coolantType AS a " +
                "WHERE a.coolantType = @cltType AND a.coolantRatio = @cltRatio;";

            //command to upate existing entries
            string eng_existing = "UPDATE eng " +
                "SET locationTypeId = a.locationTypeId, engNumb = @engNumb, projectId = b.projectId, engTypeId = c.engTypeId, " +
                "capacity = @capacity, cylNo = @cylNo, employeeId = d.employeeId, engEdited = @engEdited, bore = @bore, stroke = @stroke, " +
                "crankOffset = @crankOffset, rodLength = @rodLength, cr = @cr, crankThrow = @crankThrow, pinOffset = @pinOffset, " +
                "engDesc = @engDesc " +
                "FROM dbo.locationType AS a, dbo.project AS b, dbo.engType AS c, dbo.employees AS d " +
                "WHERE engId = @engId AND a.locationType = @locationType AND b.projectCode = @projectCode AND b.engineType = @projectEng " +
                "AND c.engType = @engType AND d.userName = @userName;";
            string oil_existing = "UPDATE oil " +
                "SET oilQuantity = @oilQuantity, oilTypeId = a.oilTypeId " +
                "FROM dbo.oilType AS a " +
                "WHERE engId = @engId AND a.oilManufacturer = @oilMan AND a.oilRange = @oilRange AND a.oilGrade = @oilGrade;";
            string clt_existing = "UPDATE coolant " +
                "SET coolantQuantity = @cltQuantity, coolantTypeId = a.coolantTypeId " +
                "FROM dbo.coolantType AS a " +
                "WHERE engId = @engId AND a.coolantType = @cltType AND a.coolantRatio = @cltRatio;";

            //turbo queries --> create based on number of turbos defined by user
            string turb_query = null;
            char tc = 'a';  //use a character not a string to be able to increment/decrement
            string turb_insert = "INSERT INTO turbConfig (engId, ";
            string turb_update = "UPDATE turbConfig ";
            string turb_select = null;
            if (form_type == "upd" && !eng_token && turb_token) //if only updating turbo data
            {
                turb_select = "SELECT @engId, ";
            }
            else
            {
                turb_select = "SELECT @engId_new, ";
            }
            string turb_set = "SET ";
            string turb_from = "FROM ";
            string turb_where = "WHERE ";
            if (form_type == "edt")
            {
                turb_where += "engId = @engId AND ";
            }

            for (int i = 1; i <= Boost_No.Number; i++)  //build each part of string iteratively
            {
                turb_insert += "turbId" + i + ", turbLoc" + i;
                turb_select += tc + ".turbId, @turbLoc" + i;
                turb_set += "turbId" + i + " = " + tc + ".turbId, turbLoc" + i + " = @turbLoc" + i;
                turb_from += "((turbo AS " + tc +
                    " INNER JOIN dbo.turbType AS " + tc + tc + " ON " + tc + ".turbTypeId = " + tc + tc + ".turbTypeId)" +
                    " INNER JOIN dbo.boostingType AS " + tc + tc + tc + " ON " + tc + tc + ".boostingTypeId = " + tc + tc + tc + ".boostingTypeId)";
                turb_where += tc + ".turbSn = @turbSn" + i +
                    " AND " + tc + tc + ".customerPn = @customerPn" + i +
                    " AND " + tc + tc + tc + ".boostingType = @boostingType" + i;
                if (i < Boost_No.Number)    //add commas to string if more variables are to be added to list
                {
                    turb_insert += ", ";
                    turb_select += ", ";
                    turb_set += ", ";
                    turb_from += ", ";
                    turb_where += " AND ";
                }
                else
                {
                    turb_insert += ") ";    //else close braces/add a space before next command
                    turb_select += " ";
                    turb_set += " ";
                    turb_from += " ";
                    turb_where += ";";
                }
                tc++;   //increment table letter a --> b --> c etc.
            }
            if (form_type == "edt") //if editing turbo data
            {
                turb_query = turb_update + turb_set + turb_from + turb_where;
            }
            else
            {
                turb_query = turb_insert + turb_select + turb_from + turb_where;
            }

            string turb_delete = "DELETE FROM turbConfig WHERE engId = @engId;";

            //method to set the list pass it all parts of query new + existing
            //choose list row based on form type
            //choose element in that row using if tokens

            //now build the query
            /*switch (form_type)
            {
                case "new":
                    //new engine --> new engId
                    query += eng_insert + oil_new + clt_new;
                    if (turb_list_current.Count != 0)
                    {
                        //new turbConfigId but only if required
                        query += turb_query;
                    }
                    break;
                case "upd":
                    if (eng_token && turb_token)
                    {
                        //update, engine and turbo data changed --> new engId and turbConfigId
                        query += eng_insert + oil_new + clt_new + turb_query;
                    }
                    else if (eng_token)
                    {
                        //update, only engine changed --> new engId and turbConfigId (to correspond to new engId)
                        query += eng_insert + oil_new + clt_new;
                        if (turb_list_current.Count != 0)   //add a new turbConfigId if turbo data exists
                        {
                            query += turb_query;
                        }
                    }
                    else if (turb_token)
                    {
                        //update, only turbo changed --> new turbConfigId relating to old engId
                        query += turb_query;
                    }
                    else
                    {
                        //no changes
                        return;
                    }
                    break;
                case "edt":
                    if (eng_token && turb_token)
                    {
                        //edit --> update both engine and turbConfig entries
                        query += eng_existing + oil_existing + clt_existing + turb_query;
                    }
                    else if (eng_token)
                    {
                        //edit --> only engine
                        query += eng_existing + oil_existing + clt_existing;
                        if (turb_list_current.Count != 0)
                        {
                            query += turb_query;
                        }
                    }
                    else if (turb_token)
                    {
                        //edit --> only turbo
                        if (turb_list_load.Count > 0 && turb_list_current.Count == 0)
                        {
                            query += turb_delete;   //if engine previously had turbos and doesn't anymore
                        }
                        else
                        {
                            query += turb_query;
                        }
                    }
                    else
                    {
                        return;
                    }
                    break;
                default:
                    return;
            }*/

            //query sql db
            using (SqlConnection engineconfig_save_con = new SqlConnection())
            {
                engineconfig_save_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                //query --> all queries concatenated together because otherwise sql local variables don't work properly
                SqlCommand engineconfig_save_cmd = new SqlCommand(query, engineconfig_save_con);

                //parameterize queries --> parameters used only in "edit" mode
                engineconfig_save_cmd.Parameters.AddWithValue("@engId", engine_id);
                engineconfig_save_cmd.Parameters.AddWithValue("@engEdited", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                //parameterize engine query --> use form values to assign values to parameters
                engineconfig_save_cmd.Parameters.AddWithValue("@engNumb", Engine_Data.EngineNo);
                engineconfig_save_cmd.Parameters.AddWithValue("@capacity", Block_Geometry.Capacity);
                engineconfig_save_cmd.Parameters.AddWithValue("@cylNo", Engine_Data.CylinderNo);
                engineconfig_save_cmd.Parameters.AddWithValue("@bore", Block_Geometry.Bore);
                engineconfig_save_cmd.Parameters.AddWithValue("@stroke", Block_Geometry.Stroke);
                engineconfig_save_cmd.Parameters.AddWithValue("@crankOffset", Block_Geometry.CrankOffset);
                engineconfig_save_cmd.Parameters.AddWithValue("@rodLength", Block_Geometry.RodLength);
                if (Block_Geometry.CRNominal == null)	//for nullable inputs
                {
                    engineconfig_save_cmd.Parameters.AddWithValue("@cr", DBNull.Value);
                }
                else
                {
                    engineconfig_save_cmd.Parameters.AddWithValue("@cr", Block_Geometry.CRNominal);
                }
                if (Block_Geometry.CrankThrow == null)
                {
                    engineconfig_save_cmd.Parameters.AddWithValue("@crankThrow", DBNull.Value);
                }
                else
                {
                    engineconfig_save_cmd.Parameters.AddWithValue("@crankThrow", Block_Geometry.CrankThrow);
                }
                if (Block_Geometry.PinOffset == null)
                {
                    engineconfig_save_cmd.Parameters.AddWithValue("@pinOffset", DBNull.Value);
                }
                else
                {
                    engineconfig_save_cmd.Parameters.AddWithValue("@pinOffset", Block_Geometry.PinOffset);
                }
                engineconfig_save_cmd.Parameters.AddWithValue("@engDesc", Engine_Data.Description);
                engineconfig_save_cmd.Parameters.AddWithValue("@locationType", Engine_Data.Location);
                string[] project = Engine_Data.Project.Split(new char[] { ' ' }, 2);
                string code = project[0];
                string eng = project[1].Trim();
                engineconfig_save_cmd.Parameters.AddWithValue("@projectCode", code);
                engineconfig_save_cmd.Parameters.AddWithValue("@projectEng", eng);
                engineconfig_save_cmd.Parameters.AddWithValue("@engType", Engine_Data.Type);
                engineconfig_save_cmd.Parameters.AddWithValue("@userName", HttpContext.Session.GetString("username"));
                //oil query
                engineconfig_save_cmd.Parameters.AddWithValue("@oilQuantity", DBNull.Value);
                engineconfig_save_cmd.Parameters.AddWithValue("@oilMan", Oil_Data.Manufacturer);
                engineconfig_save_cmd.Parameters.AddWithValue("@oilRange", Oil_Data.Range);
                engineconfig_save_cmd.Parameters.AddWithValue("@oilGrade", Oil_Data.Grade);
                //coolant query
                engineconfig_save_cmd.Parameters.AddWithValue("@cltQuantity", DBNull.Value);
                engineconfig_save_cmd.Parameters.AddWithValue("@cltType", Coolant_Data.Type);
                engineconfig_save_cmd.Parameters.AddWithValue("@cltRatio", Coolant_Data.Ratio);
                //turbo query
                object obj = null;
                if (Boost_Required.Required == "FI")	//replace?
                {
                    for (int param_i = 1; param_i <= Boost_No.Number; param_i++)
                    {
                        switch (param_i)
                        {
                            case 1:
                                obj = Boost1;
                                break;
                            case 2:
                                obj = Boost2;
                                break;
                            case 3:
                                obj = Boost3;
                                break;
                            case 4:
                                obj = Boost4;
                                break;
                        }
                        object serial = obj.GetType().GetProperty("Serial").GetValue(obj, null);
                        object cust = obj.GetType().GetProperty("CustomerPartNo").GetValue(obj, null);
                        object boost = obj.GetType().GetProperty("Type").GetValue(obj, null);
                        object loc = obj.GetType().GetProperty("Location").GetValue(obj, null);
                        List<object> param_val = new List<object>
                        {
                            serial, cust, boost, loc
                        };
                        List<string> param_type = new List<string>
                        {
                            "@turbSn", "@customerPn", "@boostingType", "@turbLoc"
                        };
                        int i = 0;
                        foreach (object value in param_val) //use similar format to parameterize queries --> send a list of objects and a list of values?
                        {
                            if (value != null)
                            {
                                engineconfig_save_cmd.Parameters.AddWithValue(param_type[i] + param_i, value.ToString());   //add parameter with value and index
                            }
                            else
                            {
                                engineconfig_save_cmd.Parameters.AddWithValue(param_type[i] + param_i, DBNull.Value);   //null parameter
                            }
                            i++;
                        }
                    }
                }

                //execute query
                engineconfig_save_con.Open();
                engineconfig_save_cmd.ExecuteNonQuery();
                engineconfig_save_con.Close();
            }
        }
        public string DropDownHTML(string type, int boostno = 0)	//boostno only used for boostingtype --> optional input (0 is default value)
        {
            string selected_value = null;
            string table = null;
            string column_query = null;

            switch (type)
            {
                case "Location":
                    //get current value of dropdown from session storage --> if form is new then empty
                    selected_value = HttpContext.Session.GetString("engineconfig_location");
                    //read data from sql table
                    table = "locationType";
                    column_query = "locationType";
                    break;
                case "Project":
                    selected_value = HttpContext.Session.GetString("engineconfig_project");
                    table = "project";
                    column_query = "(projectCode + ' ' + engineType)";
                    break;
                case "EngineType":
                    selected_value = HttpContext.Session.GetString("engineconfig_enginetype");
                    table = "engType";
                    column_query = "engType";
                    break;
                case "BoostType":
                    selected_value = HttpContext.Session.GetString("engineconfig_boost" + boostno + "type");
                    table = "boostingType ORDER BY boostingTypeId ASC";
                    column_query = "boostingType";
                    break;
                case "OilManufacturer":
                    selected_value = HttpContext.Session.GetString("engineconfig_oilmanufacturer");
                    table = "oilType";
                    column_query = "DISTINCT oilManufacturer";
                    break;
                case "CoolantType":
                    selected_value = HttpContext.Session.GetString("engineconfig_clttype");
                    table = "coolantType";
                    column_query = "DISTINCT coolantType";
                    break;
                default:
                    return "";
            }
            using (SqlConnection engineconfig_dropdown_con = new SqlConnection())
            {
                engineconfig_dropdown_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                SqlCommand engineconfig_dropdown_cmd = new SqlCommand(
                    "SELECT " + column_query + " FROM " + table, engineconfig_dropdown_con);

                engineconfig_dropdown_con.Open();
                SqlDataReader engineconfig_dropdown_rdr = engineconfig_dropdown_cmd.ExecuteReader();

                //create string of sql data and html elements to make table
                string dropdown_html = null;
                while (engineconfig_dropdown_rdr.Read())
                {
                    dropdown_html += "<option";
                    //if value matches current value then add selected attribute
                    if (Convert.ToString(engineconfig_dropdown_rdr.GetValue(0)) == selected_value)
                    {
                        dropdown_html += " selected='selected'";
                    }
                    dropdown_html += " value='" + engineconfig_dropdown_rdr.GetValue(0) + "'>" +
                        engineconfig_dropdown_rdr.GetValue(0) + "</option>";
                }
                //close sql connection
                engineconfig_dropdown_rdr.Close();
                engineconfig_dropdown_con.Close();
                return dropdown_html;
            }
        }
        //function to update dropdown box options based on chosen value of previous dropdown --> called using js ajax request
        public JsonResult OnGetConditionalDD(string type, string condition1, string condition2, int boostno, int maxboost, bool loadbool)	//ajax request handlers need return type "jsonresult"
        {
            if (boostno > maxboost)
            {
                return new JsonResult("");
            }

            string column_string = null;
            string table = null;
            string join_string = null;
            string filter_string = null;
            string sort_string = null;
            string selected_value = null;

            //set up query
            switch (type)
            {
                case "oiltype":
                    column_string = "oilRange";
                    table = "oilType";
                    join_string = "";
                    filter_string = "oilManufacturer = @manufacturer";
                    sort_string = "oilRange ASC";
                    selected_value = HttpContext.Session.GetString("engineconfig_oiltype");
                    break;
                case "oilgrade":
                    column_string = "oilGrade";
                    table = "oilType";
                    join_string = "";
                    filter_string = "oilManufacturer = @manufacturer AND oilRange = @range";
                    sort_string = "oilGrade ASC";
                    selected_value = HttpContext.Session.GetString("engineconfig_oilgrade");
                    break;
                case "cltratio":
                    column_string = "coolantRatio";
                    table = "coolantType";
                    join_string = "";
                    filter_string = "coolantType = @clttype";
                    sort_string = "coolantRatio ASC";
                    selected_value = HttpContext.Session.GetString("engineconfig_cltratio");
                    break;
                case "boostcust":
                    column_string = "customerPn";
                    table = "(turbType AS a";
                    join_string = " INNER JOIN dbo.boostingType AS b ON a.boostingTypeId = b.boostingTypeId)";
                    filter_string = "boostingType = @boosttype";
                    sort_string = "customerPn ASC";
                    selected_value = HttpContext.Session.GetString("engineconfig_boost" + boostno + "cust");
                    break;
                case "boostsn":
                    //if turbo type is such that there are no matching serial numbers (remove as tables are populated further)
                    if ((condition1 == "E-Turbo" || condition1 == "E-SuperCharger" || condition1 == "Compound Turbo") && condition2 == null)
                    {
                        return new JsonResult("");
                    }
                    column_string = "turbSn";
                    table = "((turbo AS a";
                    join_string = " INNER JOIN dbo.turbType AS b ON a.turbTypeId = b.turbTypeId)" +
                        "INNER JOIN dbo.boostingType AS c ON b.boostingTypeId = c.boostingTypeId)";
                    filter_string = "boostingType = @boosttype AND customerPn = @boostcust";
                    sort_string = "1";
                    selected_value = HttpContext.Session.GetString("engineconfig_boost" + boostno + "sn");
                    break;
                default:
                    return new JsonResult("");
            }

            using (SqlConnection engineconfig_conditionaldropdown_con = new SqlConnection())
            {
                engineconfig_conditionaldropdown_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                SqlCommand engineconfig_conditionaldropdown_cmd = new SqlCommand(
                    "SELECT " + column_string + " FROM " + table + join_string + " WHERE " + filter_string + " ORDER BY " + sort_string,
                    engineconfig_conditionaldropdown_con);

                //add parameters
                switch (type)
                {
                    case "oiltype":
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@manufacturer", condition1);
                        break;
                    case "oilgrade":
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@manufacturer", condition1);
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@range", condition2);
                        break;
                    case "cltratio":
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@clttype", condition1);
                        break;
                    case "boostcust":
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@boosttype", condition1);
                        break;
                    case "boostsn":
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@boosttype", condition1);
                        engineconfig_conditionaldropdown_cmd.Parameters.AddWithValue("@boostcust", condition2);
                        break;
                }

                engineconfig_conditionaldropdown_con.Open();
                SqlDataReader engineconfig_conditionaldropdown_rdr = engineconfig_conditionaldropdown_cmd.ExecuteReader();

                //create string of sql data and html elements to make table
                string conditional_dropdown_html = null;
                while (engineconfig_conditionaldropdown_rdr.Read())
                {
                    conditional_dropdown_html += "<option";
                    //if value matches current value then add selected attribute
                    if (engineconfig_conditionaldropdown_rdr.GetValue(0).ToString() == selected_value)
                    {
                        conditional_dropdown_html += " selected='selected'";
                    }
                    conditional_dropdown_html += " value='" + engineconfig_conditionaldropdown_rdr.GetValue(0).ToString() + "'>" +
                        engineconfig_conditionaldropdown_rdr.GetValue(0).ToString() + "</option>";
                }
                //close sql connection
                engineconfig_conditionaldropdown_rdr.Close();
                engineconfig_conditionaldropdown_con.Close();
                //return string to js function --> js sets as dropdown html
                return new JsonResult(conditional_dropdown_html);
            }
        }
        public IActionResult OnPostSubmit()
        {
            //save data to sql db
            SaveData();

            //clear all session variables for this form
            HttpContext.Session.Remove("engineconfig_project");
            HttpContext.Session.Remove("engineconfig_location");
            HttpContext.Session.Remove("engineconfig_enginetype");
            HttpContext.Session.Remove("engineconfig_oilmanufacturer");
            HttpContext.Session.Remove("engineconfig_oiltype");
            HttpContext.Session.Remove("engineconfig_oilgrade");
            HttpContext.Session.Remove("engineconfig_clttype");
            HttpContext.Session.Remove("engineconfig_cltratio");
            for (int i = 1; i <= 4; i++)
            {
                HttpContext.Session.Remove("engineconfig_boost" + i + "type");
                HttpContext.Session.Remove("engineconfig_boost" + i + "cust");
                HttpContext.Session.Remove("engineconfig_boost" + i + "sn");
            }
            HttpContext.Session.Remove("engineconfig_boostno");

            //add values to session storage for "FormSubmit" success message then redirect
            HttpContext.Session.SetString("submit_service", "Eng. Config.");
            HttpContext.Session.SetString("submit_name", "Engine Configuration Form");
            HttpContext.Session.SetString("submit_heading", "Engine Number/Project:");
            HttpContext.Session.SetString("submit_title", Engine_Data.EngineNo + "/" + Engine_Data.Project);
            HttpContext.Session.SetString("submit_menu", "/Services/EngineConfiguration/EngineConfiguration_MainMenu");
            return new RedirectResult("/Services/FormSubmit");
        }
        public IActionResult OnPostBack()
        {
            //reset form type on going back to menu
            HttpContext.Session.SetBoolean("engineconfig_formtype", false);

            //clear session variables
            HttpContext.Session.Remove("engineconfig_project");
            HttpContext.Session.Remove("engineconfig_location");
            HttpContext.Session.Remove("engineconfig_enginetype");
            HttpContext.Session.Remove("engineconfig_oilmanufacturer");
            HttpContext.Session.Remove("engineconfig_oiltype");
            HttpContext.Session.Remove("engineconfig_oilgrade");
            HttpContext.Session.Remove("engineconfig_clttype");
            HttpContext.Session.Remove("engineconfig_cltratio");
            for (int i = 1; i <= 4; i++)
            {
                HttpContext.Session.Remove("engineconfig_boost" + i + "type");
                HttpContext.Session.Remove("engineconfig_boost" + i + "cust");
                HttpContext.Session.Remove("engineconfig_boost" + i + "sn");
            }
            HttpContext.Session.Remove("engineconfig_boostno");

            //redirect back to menu
            return new RedirectToPageResult("/Services/EngineConfiguration/EngineConfiguration_EnterMenu");
        }
    }
    //classes used for binding form data to server side --> for entering data into sql db
    public class EngineData //general engine data
    {
        [Required(ErrorMessage = "Engine Number Required!")]
        public string EngineNo { get; set; }

        [Required(ErrorMessage = "Engine Description Required!")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Project Code Required!")]
        public string Project { get; set; }

        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Engine Type Required!")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Cylinder Number Required!")]
        [Range(1, 12, ErrorMessage = "1 \u2264 Cylinder Number \u2264 12")]
        public int CylinderNo { get; set; }
    }
    public class OilData
    {
        [Required(ErrorMessage = "Oil Manufacturer Required!")]
        public string Manufacturer { get; set; }

        [Required(ErrorMessage = "Oil Range Required!")]
        public string Range { get; set; }

        [Required(ErrorMessage = "Oil Grade Required!")]
        public string Grade { get; set; }
    }
    public class CoolantData
    {
        [Required(ErrorMessage = "Coolant Type Required!")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Coolant Grade Required!")]
        public string Ratio { get; set; }
    }
    public class BlockGeometry
    {
        [RegularExpression(@"^\d+\.\d{1}$", ErrorMessage = "1 Decimal Place Required")]     //1 d.p.
        public decimal? Capacity { get; set; }           //entered by user from manufacturer data
                                                         //use ? to indicate value is nullable (data type double is not nullable by default)
                                                         //must be nullable data type otherwise will be regarded as required even if you don't want it to be

        [Required(ErrorMessage = "Bore Required!")]
        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]    //values to 2 d.p.
        public decimal Bore { get; set; }

        [Required(ErrorMessage = "Stroke Required!")]
        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
        public decimal Stroke { get; set; }

        [Required(ErrorMessage = "Crank Offset Required!")]
        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
        public decimal CrankOffset { get; set; }

        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
        [Required(ErrorMessage = "Rod Length Required!")]
        public decimal RodLength { get; set; }

        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
        public decimal? CRNominal { get; set; }

        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
        public decimal? CrankThrow { get; set; }

        [RegularExpression(@"^-?\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]  //allows -ve values
        public decimal? PinOffset { get; set; }
    }
    public class BoostRequired	//use to determine whether or not to save turbo data
    {
        [Required(ErrorMessage = "Select Aspiration!")]
        public string Required { get; set; }
    }
    public class BoostNo	//number of boost units --> used to determine number of entries to add/update in turbo data sql table
    {
        public int Number { get; set; }
    }
    public class BoostUnitData	//boost unit data --> one set per unit, need to bind 4 times
    {
        [Required(ErrorMessage = "Boost Unit Type Required!")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Part Number Required!")]	//will only look at either dropdown or text input for value --> one will always be disabled so no conflict
        public string CustomerPartNo { get; set; }

        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }

        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
}