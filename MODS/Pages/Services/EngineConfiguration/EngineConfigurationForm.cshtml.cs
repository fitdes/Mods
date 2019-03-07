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
using System.Linq;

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
        public BoostUnitCount BoostUnit_Count { get; set; }
		//for multiple instances of the same model binding object
		[BindProperty]
		public List<BoostUnitData> BoostUnit_Data { get; set; } = new List<BoostUnitData>();

        //load data from sql db
        public int LoadData()
        {
            //clear session variables first to avoid previous values being loaded into form
            ClearSession cs = new ClearSession();
            cs.Form("engineConfig");

            //use page url to determine form type and unique engine id
            string formType = RouteData.Values["text"].ToString();
            int engineId = Convert.ToInt32(RouteData.Values["id"]);

            if (formType == "new")	//exit if form is new --> no data to load
            {
                return 0;
            }
            //otherwise load data from sql db

            SqlQueries sql = new SqlQueries();  //instantiate sql queries class

            //##### engine query #####
            //columns
            List<SqlColumn> engColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "engNumb" },
                new SqlColumn { Name = "engDesc" },
                new SqlColumn { Name = "(projectCode + ' ' + engineType)", Alias = "Project" },
                new SqlColumn { Name = "locationType" },
                new SqlColumn { Name = "engType" },
                new SqlColumn { Name = "cylNo" },
                new SqlColumn { Name = "capacity" },
                new SqlColumn { Name = "bore" },
                new SqlColumn { Name = "stroke" },
                new SqlColumn { Name = "crankOffset" },
                new SqlColumn { Name = "rodLength" },
                new SqlColumn { Name = "cr" },
                new SqlColumn { Name = "crankThrow" },
                new SqlColumn { Name = "pinOffset" }
            };
            //table and joins
            List<SqlTable> engTables = new List<SqlTable>
            {
                new SqlTable { Name = "eng", Alias = "a", InnerJoins = new List<SqlInnerJoin>
                {
                    new SqlInnerJoin { Table = "locationType", AliasA = "a", AliasB = "b", ColumnA = "locationTypeId" },
                    new SqlInnerJoin { Table = "project", AliasA = "a", AliasB = "c", ColumnA = "projectId" },
                    new SqlInnerJoin { Table = "engType", AliasA = "a", AliasB = "d", ColumnA = "engTypeId" }
                }}
            };
			//filters --> common to multiple queries hence name
			List<SqlFilter> commonFilters = new List<SqlFilter>
			{
				new SqlFilter { Type = "engId", Value = engineId.ToString() }
			};
			//list of session variables to store values into (sessionArea_sessionVariable) --> only required if storing to session
			string commonSessionArea = "engineConfig";    //common to all commands
			List<string> engSessionVariables = new List<string>	//can be different to column names (e.g. project), hence new list
			{
				"engineNumber", "description", "project", "location", "engineType", "cylinders", "capacity", "bore", "stroke", "crankOffset",
				"rodLength", "compressionRatio", "crankThrow", "pinOffset"
			};
			//building query
			string engQuery = sql.Select(engColumns) +    //SELECT these columns
                sql.From(engTables) +                      //FROM this table (joined to other tables as required)
                sql.Where(commonFilters, null);             //WHERE these filters

            //##### oil query #####
            List<SqlColumn> oilColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "oilManufacturer" },
                new SqlColumn { Name = "oilRange" },
                new SqlColumn { Name = "oilGrade" }
            };
            List<SqlTable> oilTables = new List<SqlTable>
            {
                new SqlTable { Name = "oil", Alias = "a", InnerJoins = new List<SqlInnerJoin>
                {
                    new SqlInnerJoin { Table = "oilType", AliasA = "a", AliasB = "b", ColumnA = "oilTypeId" }
                }}
            };
			List<string> oilSessionVariables = new List<string>
			{
				"oilManufacturer", "oilType", "oilGrade"
			};
            string oilQuery = sql.Select(oilColumns) +
                sql.From(oilTables) +
                sql.Where(commonFilters, null);

            //##### coolant query #####
            List<SqlColumn> cltColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "coolantType" },
                new SqlColumn { Name = "coolantRatio" }
            };
            List<SqlTable> cltTables = new List<SqlTable>
            {
                new SqlTable { Name = "coolant", Alias = "a", InnerJoins = new List<SqlInnerJoin>
                {
                    new SqlInnerJoin { Table = "coolantType", AliasA = "a", AliasB = "b", ColumnA = "coolantTypeId" }
                }}
            };
			List<string> cltSessionVariables = new List<string>
			{
				"coolantType", "coolantRatio"
			};
            string cltQuery = sql.Select(cltColumns) +
                sql.From(cltTables) +
                sql.Where(commonFilters, null);

            //##### turbo queries - location #####
            List<SqlColumn> turbLocColumns = new List<SqlColumn>();
            for (int i = 1; i <= 4; i++)
            {
                turbLocColumns.Add(new SqlColumn { Name = "turbLoc" + i });
            }
            List<SqlTable> turbLocTables = new List<SqlTable>
            {
                new SqlTable { Name = "turbConfig" }
            };
			List<string> turbLocSessionVariables = new List<string>
			{
				"boostLoc1", "boostLoc2", "boostLoc3", "boostLoc4"
			};
			List<SqlSort> turbLocSorts = new List<SqlSort>
			{
				new SqlSort { Type = "turbConfigUpdated", Order = "DESC" }
			};

			string turbLocQuery = sql.Select(turbLocColumns, "TOP 1") +
				sql.From(turbLocTables) +
				sql.Where(commonFilters, null) +
				sql.Order(turbLocSorts, null);

			//##### turbo queries - data #####
			List<SqlColumn> turbConfigColumns = new List<SqlColumn>();
            for (int i = 1; i <= 4; i++)
            {
                turbConfigColumns.Add(new SqlColumn { Name = "turbId" + i, ToVariable = "turbId" + i });    //@turbId_ = turbId_
            }
            List<SqlTable> turbConfigTables = new List<SqlTable>
            {
                new SqlTable { Name = "turbConfig" }
            };
			List<SqlSort> turbConfigSorts = new List<SqlSort>
			{
				new SqlSort { Type = "turbConfigUpdated", Order = "DESC" }
			};
            List<SqlColumn> turbDataColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "boostingType" },
                new SqlColumn { Name = "customerPn" },
                new SqlColumn { Name = "turbSn" }
            };
            List<SqlTable> turbDataTables = new List<SqlTable>
            {
                new SqlTable { Name = "turbo", Alias = "a", InnerJoins = new List<SqlInnerJoin>
                {
                    new SqlInnerJoin { Table = "turbType", AliasA = "a", AliasB = "b", ColumnA = "turbTypeId" },
                    new SqlInnerJoin { Table = "boostingType", AliasA = "b", AliasB = "c", ColumnA = "boostingTypeId" }
                }}
            };
            List<SqlFilter> turbDataFilters = new List<SqlFilter>();
            for (int i = 1; i <= 4; i++)
            {
                turbDataFilters.Add(new SqlFilter { Type = "turbId", Variable = "turbId" + i, Or = true }); //make equal to sql variable values
            }
			List<SqlSort> turbDataSorts = new List<SqlSort>
			{
				new SqlSort { Type = "turbAdded", Order = "ASC" }
			};
			List<string> turbDataSessionVariables = new List<string>();	//create list of variables (to be stored in session by query execution fn.) to store values
			for (int i = 1; i <= 4; i++)
			{
				turbDataSessionVariables.Add("boostType" + i);
				turbDataSessionVariables.Add("boostCust" + i);
				turbDataSessionVariables.Add("boostSn" + i);
			}
            string turbDataQuery = SqlQueries.Declare_turbId + //declare variables
                sql.Select(turbConfigColumns, "TOP 1") +   //select turbid values into variables
                sql.From(turbConfigTables) +               //from turbconfig table
                sql.Where(commonFilters, null) +                  //where engid matches form
                sql.Order(turbConfigSorts, null) +  //get most recent
                sql.Select(turbDataColumns) +              //now get turbo data
                sql.From(turbDataTables) +                 //from turbo table joined to turbType and boostingType
                sql.Where(turbDataFilters, null) +         //where turbId = variable values
                sql.Order(turbDataSorts, null);            //sort by most recent again

			//now instantiate connection to sql db and execute the queries
			using (SqlConnection engineConfigLoadDataCon = new SqlConnection())
            {
                //configure connection to db
                sql.Connect(engineConfigLoadDataCon);

                //query engine table --> execute query and store data in session
				List<SqlValue> engList = sql.ExecuteList(engineConfigLoadDataCon, engQuery, engColumns, commonFilters, commonSessionArea, 
					engSessionVariables);	//make session area and session variables parameters null if not storing in session

				//oil
				List<SqlValue> oilList = sql.ExecuteList(engineConfigLoadDataCon, oilQuery, oilColumns, commonFilters, commonSessionArea, 
					oilSessionVariables);

				//coolant
				List<SqlValue> cltList = sql.ExecuteList(engineConfigLoadDataCon, cltQuery, cltColumns, commonFilters, commonSessionArea, 
					cltSessionVariables);

				//add lists together to form single engine data list
				engList.AddRange(oilList);
				engList.AddRange(cltList);

				//turbo location
				List<SqlValue> turbLocList = sql.ExecuteList(engineConfigLoadDataCon, turbLocQuery, turbLocColumns, commonFilters, 
					commonSessionArea, turbLocSessionVariables);

				//turbo data
				List<SqlValue> turbList = sql.ExecuteList(engineConfigLoadDataCon, turbDataQuery, turbDataColumns, commonFilters, 
					commonSessionArea, turbDataSessionVariables);

				//add lists together --> interleave turbo data and location
				int locIndex = 0;
				int boostNo = 0;
				for (int i = 3; i <= turbList.Count; i += 4)
				{
					//increment boostNo if list elements are not null
					if (turbList[i - 1].Value != null)
					{
						boostNo++;
					}
					turbList.Insert(i, turbLocList[locIndex]);	//add location at every 4th position
					locIndex++;
				}

				//check turbLoc1 --> if value = "Null Placeholder" --> engine has no turbos
				if (turbLocList[0].Value == "Null Placeholder")
				{
					cs.FormArea("engineConfig", "boost");
					boostNo = 0;
				}

				//store lists in session (values only)
				List<string> engListValues = new List<string>();
				List<string> turbListValues = new List<string>();
				foreach (SqlValue val in engList)
				{
					engListValues.Add(val.Value);
				}
				foreach (SqlValue val in turbList)
				{
					turbListValues.Add(val.Value);
				}
                HttpContext.Session.SetObject("engineConfig_engList", engListValues);
                HttpContext.Session.SetObject("engineConfig_turbList", turbListValues);

                return boostNo;	//turbDataRowNo = number of boost units
            }
        }
        //save data to sql db
        public void SaveData()
        {
            //page data
            string formType = RouteData.Values["text"].ToString();
            int engineId = Convert.ToInt32(RouteData.Values["id"]);

            //get data from initial load from session --> for comparison
            List<string> engListLoad = new List<string>();
            List<string> turbListLoad = new List<string>();
			if (formType != "new")
			{
				engListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_engList");
				turbListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_turbList");
			}

            //get entered values --> engine data
            List<string> engListCurrent = new List<string>();
            List<object> engObject = new List<object>
            {
                Engine_Data, Block_Geometry, Oil_Data, Coolant_Data
            };
            foreach (object obj in engObject)
            {
                foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    engListCurrent.Add(Convert.ToString(prop.GetValue(obj)));
                }
            }
            //turbo data
            List<string> turbListCurrent = new List<string>();
			List<object> turbObject = new List<object>();
			for (int i = 0; i < BoostUnit_Count.Count; i++)
			{
				turbObject.Add(BoostUnit_Data[i]);
			}
            foreach (object obj in turbObject)
            {
                foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (prop.GetValue(obj) != null) //inputs not nullable so if value is null it's because the turbo doesn't exist on the form
                    {
                        turbListCurrent.Add(Convert.ToString(prop.GetValue(obj)));
                    }
                }
            }
            //now pass lists to comparison function and get tokens as output --> use to build query
            ListComparison lc = new ListComparison();
            bool engDataChanged = false;
            bool turbDataChanged = false;
			bool turbRemoved = false;	//for engine which previously had turbos and has now had them removed
            engDataChanged = lc.Compare(engListLoad, engListCurrent);
            turbDataChanged = lc.Compare(turbListLoad, turbListCurrent);
			if (turbListCurrent.Count == 0 && turbListLoad.Count != 0)
			{
				turbRemoved = true;
			}

            //create building blocks of sql queries
            SqlQueries sql = new SqlQueries();

            //##### eng insert and update queries #####
            //columns
            List<SqlColumn> engColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "locationTypeId", Join = "a" },
                new SqlColumn { Name = "engNumb", Parameterized = true, Value = Engine_Data.EngineNo }, //add value if column has parameter
                new SqlColumn { Name = "projectId", Join = "b" },
                new SqlColumn { Name = "engTypeId", Join = "c" },
                new SqlColumn { Name = "capacity", Parameterized = true, Value = Block_Geometry.Capacity.ToString() },
                new SqlColumn { Name = "cylNo", Parameterized = true, Value = Engine_Data.CylinderNo.ToString() },
                new SqlColumn { Name = "employeeId", Join = "d" },
                new SqlColumn { Name = "bore", Parameterized = true, Value = Block_Geometry.Bore.ToString() },
                new SqlColumn { Name = "stroke", Parameterized = true, Value = Block_Geometry.Stroke.ToString() },
                new SqlColumn { Name = "crankOffset", Parameterized = true, Value = Block_Geometry.CrankOffset.ToString() },
                new SqlColumn { Name = "rodLength", Parameterized = true, Value = Block_Geometry.RodLength.ToString() },
                new SqlColumn { Name = "cr", Parameterized = true, Value = Block_Geometry.CRNominal.ToString() },
                new SqlColumn { Name = "crankThrow", Parameterized = true, Value = Block_Geometry.CrankThrow.ToString() },
                new SqlColumn { Name = "pinOffset", Parameterized = true, Value = Block_Geometry.PinOffset.ToString() },
                new SqlColumn { Name = "engDesc", Parameterized = true, Value = Engine_Data.Description }
            };
            //table
            List<SqlTable> engTables = new List<SqlTable>
            {
                new SqlTable { Name = "locationType", Alias = "a" },
                new SqlTable { Name = "project", Alias = "b" },
                new SqlTable { Name = "engType", Alias = "c" },
                new SqlTable { Name = "employees", Alias = "d" }
            };
            //projectCode value --> special case in parameter fn. eventually
            string[] project = Engine_Data.Project.Split(new char[] { ' ' }, 2);
            string projectCode = project[0];
            string engineType = project[1].Trim();
            //filters
            List<SqlFilter> engFilters = new List<SqlFilter>
            {
                new SqlFilter { Type = "locationType", Join = "a", Value = Engine_Data.Location }, //add value to filters if used in UPDATE or INSERT statements
                new SqlFilter { Type = "projectCode", Join = "b", Value = projectCode},
                new SqlFilter { Type = "engineType", Join = "b", Value = engineType },
                new SqlFilter { Type = "engType", Join = "c", Value = Engine_Data.Type },
                new SqlFilter { Type = "userName", Join = "d", Value = HttpContext.Session.GetString("username") }
            };
            //INSERT query
            string engInsert = SqlQueries.Declare_engId +      //declare table + variable to store engId value
                sql.Insert(engColumns, "eng") +                //insert into listed columns in eng table
                SqlQueries.Output_engId +                       //output new engId into variable
                sql.Select(engColumns) +                       //select columns
                sql.From(engTables) +                          //from tables
                sql.Where(engFilters) +                        //where columns = parameters
                SqlQueries.End +                                //semicolon
                SqlQueries.Select_engId;                        //select new engId into variable

            //make any changes to lists as required by each query here
            engColumns.Add(new SqlColumn { Name = "engEdited", Parameterized = true, Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });   //add extra columns for UPDATE query
            engFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });   //add extra filters for UPDATE query

            //UPDATE query
            string engUpdate = sql.Update(engColumns, "eng") +
                sql.From(engTables) +
                sql.Where(engFilters) +
                SqlQueries.End;

            //##### oil queries #####
            List<SqlColumn> oilColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "engId", FromVariable = "engId_new" },  //select engId from variable
                new SqlColumn { Name = "oilQuantity", Parameterized = true, Value = null },    //no field for oil/coolant quantity yet
                new SqlColumn { Name = "oilTypeId", Join = "a" }
            };
            List<SqlTable> oilTables = new List<SqlTable>
            {
                new SqlTable { Name = "oilType", Alias = "a" }
            };
            List<SqlFilter> oilFilters = new List<SqlFilter>
            {
                new SqlFilter { Type = "oilManufacturer", Join = "a", Value = Oil_Data.Manufacturer },
                new SqlFilter { Type = "oilRange", Join = "a", Value = Oil_Data.Range },
                new SqlFilter { Type = "oilGrade", Join = "a", Value = Oil_Data.Grade }
            };
            string oilInsert = sql.Insert(oilColumns, "oil") +
                sql.Select(oilColumns) +
                sql.From(oilTables) +
                sql.Where(oilFilters) +
                SqlQueries.End;

            //make changes to lists as required
            oilColumns.RemoveAll(x => x.Name == "engId");  //remove engId from column list --> not inserting anymore
            oilFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

            string oilUpdate = sql.Update(oilColumns, "oil") +
                sql.From(oilTables) +
                sql.Where(oilFilters) +
                SqlQueries.End;

            //##### coolant queries #####
            List<SqlColumn> cltColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "engId", FromVariable = "engId_new" },
                new SqlColumn { Name = "coolantQuantity", Parameterized = true, Value = null },
                new SqlColumn { Name = "coolantTypeId", Join = "a" }
            };
            List<SqlTable> cltTables = new List<SqlTable>
            {
                new SqlTable { Name = "coolantType", Alias = "a" }
            };
            List<SqlFilter> cltFilters = new List<SqlFilter>
            {
                new SqlFilter { Type = "coolantType", Join = "a", Value = Coolant_Data.Type },
                new SqlFilter { Type = "coolantRatio", Join = "a", Value = Coolant_Data.Ratio }
            };
            string cltInsert = sql.Insert(cltColumns, "coolant") +
                sql.Select(cltColumns) +
                sql.From(cltTables) +
                sql.Where(cltFilters) +
                SqlQueries.End;

            cltColumns.RemoveAll(x => x.Name == "engId");
            cltFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

            string cltUpdate = sql.Update(cltColumns, "coolant") +
                sql.From(cltTables) +
                sql.Where(cltFilters) +
                SqlQueries.End;

            //##### turbo queries #####
            List<SqlColumn> turbColumns = new List<SqlColumn>();
            if ((formType == "upd" && !engDataChanged && turbDataChanged) ||    //"update" --> updating turbo data only --> new turbConfig for old engId
				(formType == "edt"))											//"edit" --> editing engine to have turbos where it didn't previously
			{
                turbColumns.Add(new SqlColumn { Name = "engId", Parameterized = true, Value = engineId.ToString() });    //engId value from url
            }
            else
            {
                turbColumns.Add(new SqlColumn { Name = "engId", FromVariable = "engId_new" });    //engId from sql variable
            }
            List<SqlTable> turbTables = new List<SqlTable>();
            List<SqlFilter> turbFilters = new List<SqlFilter>();
            char z = 'a';  //use a character as alias --> can increment in loop
            object boostObj = null;    //for form data objects

            for (int i = 1; i <= BoostUnit_Count.Count; i++)  //for as many boost units as specified by user
            {
                string zz = z.ToString() + z.ToString();
                string zzz = z.ToString() + z.ToString() + z.ToString();
				boostObj = BoostUnit_Data[i - 1];
                turbColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "turbId" + i, JoinName = "turbId", Join = z.ToString() },  //different parameter name changes param name set in parameterization function
                    new SqlColumn { Name = "turbLoc" + i, Parameterized = true, Value = boostObj.GetType().GetProperty("Location").GetValue(boostObj, null).ToString() }
                });
                turbTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "turbo", Alias = z.ToString(), InnerJoins = new List<SqlInnerJoin>
                    {
                        new SqlInnerJoin { Table = "turbType", AliasA = z.ToString(), AliasB = zz, ColumnA = "turbTypeId" },    //join turbType to turbo
                        new SqlInnerJoin { Table = "boostingType", AliasA = zz, AliasB = zzz, ColumnA = "boostingTypeId" } //join boostingType to turbType
                    }}
                });
                turbFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "turbSn", ParameterName = "turbSn" + i, Join = z.ToString(), Value = boostObj.GetType().GetProperty("Serial").GetValue(boostObj, null).ToString() },   //serial no from turbo table
                    new SqlFilter { Type = "customerPn", ParameterName = "customerPn" + i, Join = zz, Value = boostObj.GetType().GetProperty("CustomerPartNo").GetValue(boostObj, null).ToString() },    //part no from turbType
                    new SqlFilter { Type = "boostingType", ParameterName = "boostingType" + i, Join = zzz, Value = boostObj.GetType().GetProperty("Type").GetValue(boostObj, null).ToString() }    //boosting type from boostingType
                });
                z++;    //increment character index a --> b --> c etc.
            }
            //build queries
            //INSERT
            string turbInsert = sql.Insert(turbColumns, "turbConfig") +
                sql.Select(turbColumns) +
                sql.From(turbTables) +
                sql.Where(turbFilters) +
                SqlQueries.End;

            //change lists
            turbColumns.RemoveAll(x => x.Name == "engId");
            turbFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

            //UPDATE
            string turbUpdate = sql.Update(turbColumns, "turbConfig") +
                sql.From(turbTables) +
                sql.Where(turbFilters) +
                SqlQueries.End;

			//##### turbNull queries #####
			//if engine previously had turbos --> user has now edited/updated to not have turbos
			List<SqlColumn> turbNullColumns = new List<SqlColumn>
			{
				new SqlColumn { Name = "turbId1", Parameterized = true, Value = "31" },
				new SqlColumn { Name = "turbLoc1", Parameterized = true, Value = "Null Placeholder" }
			};
			for (int i = 2; i <= 4; i++)
			{
				turbNullColumns.Add(new SqlColumn { Name = "turbId" + i, Parameterized = true, Value = null });
				turbNullColumns.Add(new SqlColumn { Name = "turbLoc" + i, Parameterized = true, Value = null });
			}
			if (formType == "upd" && !engDataChanged && turbDataChanged)
			{
				turbNullColumns.Add(new SqlColumn { Name = "engId", Parameterized = true, Value = engineId.ToString() });
			}
			else
			{
				turbNullColumns.Add(new SqlColumn { Name = "engId", FromVariable = "engId_new" });
			}
			//no tables required --> specific values given, not taken from other tables
			List<SqlFilter> turbNullFilters = new List<SqlFilter>();

			//INSERT
			string turbInsertNull = sql.Insert(turbNullColumns, "turbConfig") +
				sql.Select(turbNullColumns);

			turbNullColumns.RemoveAll(x => x.Name == "engId");
			turbNullFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

			//UPDATE
			string turbUpdateNull = sql.Update(turbNullColumns, "turbConfig") +
				sql.Where(turbNullFilters);

			//now build the query
			string eng = null;
			string oil = null;
			string clt = null;
			string turb = null;
			string turbNull = null;	//for updating/editing turbConfig entries to have no turbo data in them
			string query = null;

			switch (formType)
			{
				case "edt":	//use update queries if correcting errors ("edit")
					eng = engUpdate;
					oil = oilUpdate;
					clt = cltUpdate;
					turb = turbUpdate;
					turbNull = turbUpdateNull;
					break;
				default:	//else insert new entries ("new"/"update")
					eng = engInsert;
					oil = oilInsert;
					clt = cltInsert;
					turb = turbInsert;
					turbNull = turbInsertNull;
					break;
			}
			if (engDataChanged) //if engine data has changed
			{
				query += eng + oil + clt;	
			}
			if (turbDataChanged)	//if turbo data has changed
			{
				if (turbRemoved)	//if turbos have been removed
				{
					query += turbNull;
				}
				else
				{
					if (turbListLoad.Count != 0)	//if engine previously had turbos
					{
						query += turb;	//insert new or update existing turbConfig based on form type
					}
					else
					{
						query += turbInsert;	//if it didn't --> need to insert new turbConfig irrespective of form type
					}
				}
			}
			else
			{
				if (turbListCurrent.Count != 0 && formType == "upd")
				{ 
					query += turb;	//if turbos do exist but haven't changed from load (turbDataChanged = false)
									//if "new" --> no turbConfig required
									//if "update" --> create a new turbConfig to match new engId containing old data
									//if "edit" --> engId has not changed so no new turbConfig requierd
				}
			}

            //query sql db
            using (SqlConnection engineConfigSaveDataCon = new SqlConnection())
            {
				sql.Connect(engineConfigSaveDataCon);

				List<SqlColumn> allColumns = engColumns.Concat(oilColumns).Concat(cltColumns).Concat(turbColumns).Concat(turbNullColumns).ToList();
				List<SqlFilter> allFilters = engFilters.Concat(oilFilters).Concat(cltFilters).Concat(turbFilters).Concat(turbNullFilters).ToList();
				sql.ExecuteVoid(engineConfigSaveDataCon, query, allColumns, allFilters);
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
                    selected_value = HttpContext.Session.GetString("engineConfig_location");
                    //read data from sql table
                    table = "locationType";
                    column_query = "locationType";
                    break;
                case "Project":
                    selected_value = HttpContext.Session.GetString("engineConfig_project");
                    table = "project";
                    column_query = "(projectCode + ' ' + engineType)";
                    break;
                case "EngineType":
                    selected_value = HttpContext.Session.GetString("engineConfig_engineType");
                    table = "engType";
                    column_query = "engType";
                    break;
                case "BoostType":
                    selected_value = HttpContext.Session.GetString("engineConfig_boostType" + boostno);
                    table = "boostingType ORDER BY boostingTypeId ASC";
                    column_query = "boostingType";
                    break;
                case "OilManufacturer":
                    selected_value = HttpContext.Session.GetString("engineConfig_oilManufacturer");
                    table = "oilType";
                    column_query = "DISTINCT oilManufacturer";
                    break;
                case "CoolantType":
                    selected_value = HttpContext.Session.GetString("engineConfig_cltType");
                    table = "coolantType";
                    column_query = "DISTINCT coolantType";
                    break;
                default:
                    return "";
            }
            using (SqlConnection engineConfig_dropdown_con = new SqlConnection())
            {
                engineConfig_dropdown_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                SqlCommand engineConfig_dropdown_cmd = new SqlCommand(
                    "SELECT " + column_query + " FROM " + table, engineConfig_dropdown_con);

                engineConfig_dropdown_con.Open();
                SqlDataReader engineConfig_dropdown_rdr = engineConfig_dropdown_cmd.ExecuteReader();

                //create string of sql data and html elements to make table
                string dropdown_html = null;
                while (engineConfig_dropdown_rdr.Read())
                {
                    dropdown_html += "<option";
                    //if value matches current value then add selected attribute
                    if (Convert.ToString(engineConfig_dropdown_rdr.GetValue(0)) == selected_value)
                    {
                        dropdown_html += " selected='selected'";
                    }
                    dropdown_html += " value='" + engineConfig_dropdown_rdr.GetValue(0) + "'>" +
                        engineConfig_dropdown_rdr.GetValue(0) + "</option>";
                }
                //close sql connection
                engineConfig_dropdown_rdr.Close();
                engineConfig_dropdown_con.Close();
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
                    selected_value = HttpContext.Session.GetString("engineConfig_oilType");
                    break;
                case "oilgrade":
                    column_string = "oilGrade";
                    table = "oilType";
                    join_string = "";
                    filter_string = "oilManufacturer = @manufacturer AND oilRange = @range";
                    sort_string = "oilGrade ASC";
                    selected_value = HttpContext.Session.GetString("engineConfig_oilGrade");
                    break;
                case "cltratio":
                    column_string = "coolantRatio";
                    table = "coolantType";
                    join_string = "";
                    filter_string = "coolantType = @clttype";
                    sort_string = "coolantRatio ASC";
                    selected_value = HttpContext.Session.GetString("engineConfig_cltRatio");
                    break;
                case "boostcust":
                    column_string = "customerPn";
                    table = "(turbType AS a";
                    join_string = " INNER JOIN dbo.boostingType AS b ON a.boostingTypeId = b.boostingTypeId)";
                    filter_string = "boostingType = @boosttype";
                    sort_string = "customerPn ASC";
                    selected_value = HttpContext.Session.GetString("engineConfig_boostCust" + boostno);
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
                    selected_value = HttpContext.Session.GetString("engineConfig_boostSn" + boostno);
                    break;
                default:
                    return new JsonResult("");
            }

            using (SqlConnection engineConfig_conditionaldropdown_con = new SqlConnection())
            {
                engineConfig_conditionaldropdown_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
                    "user id=" + SqlInfo.UserID + ";" +
                    "password=" + SqlInfo.PassWord + ";" +
                    "database=" + SqlInfo.DataBase + ";" +
                    "Connect Timeout=10;");

                SqlCommand engineConfig_conditionaldropdown_cmd = new SqlCommand(
                    "SELECT " + column_string + " FROM " + table + join_string + " WHERE " + filter_string + " ORDER BY " + sort_string,
                    engineConfig_conditionaldropdown_con);

                //add parameters
                switch (type)
                {
                    case "oiltype":
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@manufacturer", condition1);
                        break;
                    case "oilgrade":
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@manufacturer", condition1);
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@range", condition2);
                        break;
                    case "cltratio":
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@clttype", condition1);
                        break;
                    case "boostcust":
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@boosttype", condition1);
                        break;
                    case "boostsn":
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@boosttype", condition1);
                        engineConfig_conditionaldropdown_cmd.Parameters.AddWithValue("@boostcust", condition2);
                        break;
                }

                engineConfig_conditionaldropdown_con.Open();
                SqlDataReader engineConfig_conditionaldropdown_rdr = engineConfig_conditionaldropdown_cmd.ExecuteReader();

                //create string of sql data and html elements to make table
                string conditional_dropdown_html = null;
                while (engineConfig_conditionaldropdown_rdr.Read())
                {
                    conditional_dropdown_html += "<option";
                    //if value matches current value then add selected attribute
                    if (engineConfig_conditionaldropdown_rdr.GetValue(0).ToString() == selected_value)
                    {
                        conditional_dropdown_html += " selected='selected'";
                    }
                    conditional_dropdown_html += " value='" + engineConfig_conditionaldropdown_rdr.GetValue(0).ToString() + "'>" +
                        engineConfig_conditionaldropdown_rdr.GetValue(0).ToString() + "</option>";
                }
                //close sql connection
                engineConfig_conditionaldropdown_rdr.Close();
                engineConfig_conditionaldropdown_con.Close();
                //return string to js function --> js sets as dropdown html
                return new JsonResult(conditional_dropdown_html);
            }
        }
        public IActionResult OnPostSubmit()
        {
			//save data to sql db
			SaveData();

            //clear all session variables for this form
            ClearSession cs = new ClearSession();
            cs.Form("engineConfig");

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
            HttpContext.Session.SetBoolean("engineConfig_formtype", false);

            //clear session variables
            ClearSession cs = new ClearSession();
            cs.Form("engineConfig");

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
        [RegularExpression(@"^\d+\.\d{1}$", ErrorMessage = "1 Decimal Place Required")]     //1 d.p. --> calculated automatically, can also be entered by user
        public decimal Capacity { get; set; }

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
    public class BoostUnitCount	//number of boost units --> used to determine number of entries to add/update in turbo data sql table
    {
        public int Count { get; set; }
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
	public class InjectorCount
	{
		public int Number { get; set; }
	}
	public class InjectorData
	{

	}
}