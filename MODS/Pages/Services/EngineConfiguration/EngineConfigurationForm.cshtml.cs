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

namespace MODS.Pages.Services.EngineConfiguration
{
	public class EngineConfigurationFormModel : PageModel
    {
        //bind form data to server-side properties --> "FormData" class must be defined for every page
        [BindProperty]
        public EngineData Engine_Data { get; set; }
        [BindProperty]
        public OilData Oil_Data { get; set; }
        [BindProperty]
        public CoolantData Coolant_Data { get; set; }
        [BindProperty]
        public BlockGeometry Block_Geometry { get; set; }
        [BindProperty]
        public TurboCount Turbo_Count { get; set; }
		[BindProperty]
		public List<TurboData> Turbo_Data { get; set; } = new List<TurboData>();	//create a list when binding multiple instances of the same object --> add new members to list when binding (on page)
		[BindProperty]
		public CamCount Cam_Count { get; set; }
		[BindProperty]
		public List<CamData> Cam_Data { get; set; } = new List<CamData>();
		[BindProperty]
		public HeadCount Head_Count { get; set; }
		[BindProperty]
		public List<HeadData> Head_Data { get; set; } = new List<HeadData>();
        [BindProperty]
        public InjConfigData Inj_ConfigData { get; set; }
        [BindProperty]
        public List<InjData> Inj_Data { get; set; } = new List<InjData>();
        [BindProperty]
        public List<PistonData> Piston_Data { get; set; } = new List<PistonData>(); //no Piston_Count class required --> always same as cylinder no

        //load data from sql db
        public (int boostNo, int camNo, int headNo, int injNo, int pistNo) LoadData()
        {
            //clear session variables first to avoid previous values being loaded into form
            ClearSession cs = new ClearSession();
            cs.Form("engineConfig");

            //use page url to determine form type and unique engine id
            string formType = RouteData.Values["text"].ToString();
            int engineId = Convert.ToInt32(RouteData.Values["id"]);

            if (formType == "new")	//exit if form is new --> no data to load
            {
                return (0, 0, 0, 0, 0);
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
                new SqlTable { Name = "eng", Alias = "a", Joins = new List<SqlJoin>
                {
                    new SqlJoin { Type = "INNER", Table = "locationType", AliasA = "a", AliasB = "b", ColumnA = "locationTypeId" },
                    new SqlJoin { Type = "INNER", Table = "project", AliasA = "a", AliasB = "c", ColumnA = "projectId" },
                    new SqlJoin { Type = "INNER", Table = "engType", AliasA = "a", AliasB = "d", ColumnA = "engTypeId" }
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
			string engQuery = sql.Select(engColumns) +      //SELECT these columns
                sql.From(engTables) +                       //FROM this table (joined to other tables as required)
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
                new SqlTable { Name = "oil", Alias = "a", Joins = new List<SqlJoin>
                {
                    new SqlJoin { Type = "INNER", Table = "oilType", AliasA = "a", AliasB = "b", ColumnA = "oilTypeId" }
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
                new SqlTable { Name = "coolant", Alias = "a", Joins = new List<SqlJoin>
                {
                    new SqlJoin { Type = "INNER", Table = "coolantType", AliasA = "a", AliasB = "b", ColumnA = "coolantTypeId" }
                }}
            };
			List<string> cltSessionVariables = new List<string>
			{
				"coolantType", "coolantRatio"
			};
            string cltQuery = sql.Select(cltColumns) +
                sql.From(cltTables) +
                sql.Where(commonFilters, null);

			//##### turbo query #####
			List<SqlColumn> turbColumns = new List<SqlColumn>();
			List<SqlTable> turbTables = new List<SqlTable>
			{
				new SqlTable { Name = "turbConfig", Alias = "a", Joins = new List<SqlJoin>() }
			};
			List<SqlSort> turbSort = new List<SqlSort>
			{
				new SqlSort { Type = "turbConfigUpdated", Order = "DESC" }
			};
			List<string> turbSessionVariables = new List<string>();
			char z = 'a'; //alias
			for (int i = 1; i <= 4; i++)
			{
				//alias
				string zz = z.ToString() + z.ToString();
				string zzz = z.ToString() + z.ToString() + z.ToString();
				string zzzz = z.ToString() + z.ToString() + z.ToString() + z.ToString();
				//columns
				turbColumns.AddRange(new List<SqlColumn>
				{
					new SqlColumn { Name = "boostingType", Join = zzzz },
					new SqlColumn { Name = "customerPn", Join = zzz },
					new SqlColumn { Name = "turbSn", Join = zz },
					new SqlColumn { Name = "turbLoc" + i }
				});
				//table joins
				turbTables[0].Joins.AddRange(new List<SqlJoin>
				{
					new SqlJoin { Type = "LEFT", Table = "turbo", AliasA = "a", AliasB = zz, ColumnA = "turbId" + i, ColumnB = "turbId" },
					new SqlJoin { Type = "LEFT", Table = "turbType", AliasA = zz, AliasB = zzz, ColumnA = "turbTypeId" },
					new SqlJoin { Type = "LEFT", Table = "boostingType", AliasA = zzz, AliasB = zzzz, ColumnA = "boostingTypeId" }
				});
				z++;    //increment alias
				//session variables
				turbSessionVariables.AddRange(new List<string>
				{
					"boostType" + i, "boostCust" + i, "boostSn" + i, "boostLoc" + i
				});
			}
			string turbQuery = sql.Select(turbColumns, "TOP 1") + 
				sql.From(turbTables) + 
				sql.Where(commonFilters) + 
				sql.Order(turbSort);

			//##### cam query #####
			List<SqlColumn> camColumns = new List<SqlColumn>();
			List<SqlTable> camTables = new List<SqlTable>
			{
				new SqlTable { Name = "camConfig", Alias = "a", Joins = new List<SqlJoin>() }
			};
			List<SqlSort> camSort = new List<SqlSort>
			{
				new SqlSort { Type = "camConfigUpdated", Order = "DESC" }
			};
			List<string> camSessionVariables = new List<string>();
			z = 'a';	//alias (instantiated above)
			for (int i = 1; i <= 4; i++)
			{
				string zz = z.ToString() + z.ToString();
				string zzz = z.ToString() + z.ToString() + z.ToString();
				camColumns.AddRange(new List<SqlColumn>
				{
					new SqlColumn { Name = "camType", Join = zzz },
					new SqlColumn { Name = "camSn", Join = zz },
					new SqlColumn { Name = "mop" + i },
					new SqlColumn { Name = "camLoc" + i }
				});
				camTables[0].Joins.AddRange(new List<SqlJoin>
				{
					new SqlJoin { Type = "LEFT", Table = "cam", AliasA = "a", AliasB = zz, ColumnA = "camId" + i, ColumnB = "camId" },
					new SqlJoin { Type = "LEFT", Table = "camType", AliasA = zz, AliasB = zzz, ColumnA = "camTypeId" }
				});
				z++;
				camSessionVariables.AddRange(new List<string>
				{
					"camType" + i, "camSn" + i, "camMop" + i, "camLoc" + i
				});
			}
			string camQuery = sql.Select(camColumns, "TOP 1") +
				sql.From(camTables) +
				sql.Where(commonFilters) +
				sql.Order(camSort);

			//##### head query #####
			List<SqlColumn> headColumns = new List<SqlColumn>();
			List<SqlTable> headTables = new List<SqlTable>
			{
				new SqlTable { Name = "headConfig", Alias = "a", Joins = new List<SqlJoin>() }
			};
			List<SqlSort> headSort = new List<SqlSort>
			{
				new SqlSort { Type = "headConfigUpdated", Order = "DESC" }
			};
			List<string> headSessionVariables = new List<string>();
			z = 'a';
			for (int i = 1; i <= 4; i++)
			{
				string zz = z.ToString() + z.ToString();
				headColumns.AddRange(new List<SqlColumn>
				{
					new SqlColumn { Name = "headSn", Join = zz },
					new SqlColumn { Name = "headLoc" + i }
				});
				headTables[0].Joins.AddRange(new List<SqlJoin>
				{
					new SqlJoin { Type = "LEFT", Table = "head", AliasA = "a", AliasB = zz, ColumnA = "headId" + i, ColumnB = "headId" },
				});
				z++;
				headSessionVariables.AddRange(new List<string>
				{
					"headSn" + i, "headLoc" + i
				});
			}
			string headQuery = sql.Select(headColumns, "TOP 1") +
				sql.From(headTables) +
				sql.Where(commonFilters) +
				sql.Order(headSort);

            //##### injector query #####
            List<SqlColumn> injColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "injType", Join = "aaa" }    //type of first injector only
            };
            List<SqlTable> injTables = new List<SqlTable>
            {
                new SqlTable { Name = "injConfig", Alias = "a", Joins = new List<SqlJoin>() }
            };
            List<SqlSort> injSort = new List<SqlSort>
            {
                new SqlSort { Type = "injConfigUpdated", Order = "DESC" }
            };
            List<string> injSessionVariables = new List<string>
            {
                "injType"
            };
            z = 'a';
            for (int i = 1; i <= 24; i++)
            {
                string zz = z.ToString() + z.ToString();
                injColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "injSn", Join = zz },
                    new SqlColumn { Name = "injLoc" + i }
                });
                injTables[0].Joins.AddRange(new List<SqlJoin>
                {
                    new SqlJoin { Type = "LEFT", Table = "inj", AliasA = "a", AliasB = zz, ColumnA = "injId" + i, ColumnB = "injId" },
                });
                if (i == 1) //get injector type of first injector to set dropdown
                {
                    injTables[0].Joins.Add(new SqlJoin { Type = "INNER", Table = "injType", AliasA = "aa", AliasB = "aaa", ColumnA = "injTypeId" });
                }
                z++;
                injSessionVariables.AddRange(new List<string>
                {
                    "injSn" + i, "injLoc" + i
                });
            }
            string injQuery = sql.Select(injColumns, "TOP 1") +
                sql.From(injTables) +
                sql.Where(commonFilters) +
                sql.Order(injSort);

            //##### piston query #####
            List<SqlColumn> pistColumns = new List<SqlColumn>();
            List<SqlTable> pistTables = new List<SqlTable>
            {
                new SqlTable { Name = "pistonConfig", Alias = "a", Joins = new List<SqlJoin>() }
            };
            List<SqlSort> pistSort = new List<SqlSort>
            {
                new SqlSort { Type = "pistonConfigUpdated", Order = "DESC" }
            };
            List<string> pistSessionVariables = new List<string>();
            z = 'a';
            for (int i = 1; i <= 12; i++)
            {
                string zz = z.ToString() + z.ToString();
                pistColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "pistonSn", Join = zz },
                    new SqlColumn { Name = "pistonLoc" + i }
                });
                pistTables[0].Joins.AddRange(new List<SqlJoin>
                {
                    new SqlJoin { Type = "LEFT", Table = "piston", AliasA = "a", AliasB = zz, ColumnA = "pistonId" + i, ColumnB = "pistonId" },
                });
                z++;
                pistSessionVariables.AddRange(new List<string>
                {
                    "pistSn" + i, "pistLoc" + i
                });
            }
            string pistQuery = sql.Select(pistColumns, "TOP 1") +
                sql.From(pistTables) +
                sql.Where(commonFilters) +
                sql.Order(pistSort);

            //now instantiate connection to sql db and execute the queries
            using (SqlConnection engineConfigLoadDataCon = new SqlConnection())
            {
                //configure connection to db
                sql.Connect(engineConfigLoadDataCon);
                //query engine table --> execute query and store data in session
				List<string> engList = sql.ExecuteList(engineConfigLoadDataCon, engQuery, engColumns, commonFilters, commonSessionArea, 
					engSessionVariables);	//make session area and session variables parameters null if not storing in session
				//oil
				List<string> oilList = sql.ExecuteList(engineConfigLoadDataCon, oilQuery, oilColumns, commonFilters, commonSessionArea, 
					oilSessionVariables);
				//coolant
				List<string> cltList = sql.ExecuteList(engineConfigLoadDataCon, cltQuery, cltColumns, commonFilters, commonSessionArea, 
					cltSessionVariables);
				//add lists together to form single engine data list
				engList.AddRange(oilList);
				engList.AddRange(cltList);
				//turbo query
				List<string> turbList = sql.ExecuteList(engineConfigLoadDataCon, turbQuery, turbColumns, commonFilters, commonSessionArea, 
					turbSessionVariables);
				//cam
				List<string> camList = sql.ExecuteList(engineConfigLoadDataCon, camQuery, camColumns, commonFilters, commonSessionArea,
					camSessionVariables);
				//head
				List<string> headList = sql.ExecuteList(engineConfigLoadDataCon, headQuery, headColumns, commonFilters, commonSessionArea,
					headSessionVariables);
                //injectors
                List<string> injList = sql.ExecuteList(engineConfigLoadDataCon, injQuery, injColumns, commonFilters, commonSessionArea,
                    injSessionVariables);
                //pistons
                List<string> pistList = sql.ExecuteList(engineConfigLoadDataCon, pistQuery, pistColumns, commonFilters, commonSessionArea,
                    pistSessionVariables);

                //get number of boost units
                int boostNo = 0;
				for (int i = 3; i <= turbList.Count; i += 4)	//iterate through list, starting from index 4, in steps of 4
				{
					if (i == 3)
					{
						if (turbList[i] == "Null Placeholder")  //check turbLoc1 --> if value = "Null Placeholder" --> engine has no turbos
						{
							boostNo = 0;
							break;
						}
					}
					if (!string.IsNullOrEmpty(turbList[i]))
					{
						boostNo++;
					}
				}

				//get number of cams
				int camNo = 0;
				for (int i = 3; i <= camList.Count; i += 4)
				{
					if (camList[i] != null)
					{
						camNo++;	//every engine should have a camConfig, so should be at least 1
					}
				}

				//get number of heads
				int headNo = 0;
				for (int i = 1; i <= headList.Count; i += 2)
				{
					if (headList[i] != null)
					{
						headNo++;
					}
				}

                //get number of injectors
                int injNo = 0;
                if (injList != null && injList.Count != 0)
                {
                    injList.RemoveAt(0); //remove injType from list --> already sent to session by sql execution function, not required in saving data
                }
                for (int i = 1; i <= injList.Count; i += 2)
                {
                    if (injList[i] != null)
                    {
                        injNo++;
                    }
                }

                //get number of pistons
                int pistNo = 0;
                for (int i = 1; i <= pistList.Count; i += 2)
                {
                    if (pistList[i] != null)
                    {
                        pistNo++;
                    }
                }

                //store variables in session
                HttpContext.Session.SetObject("engineConfig_engList", engList);
                HttpContext.Session.SetObject("engineConfig_turbList", turbList);
				HttpContext.Session.SetObject("engineConfig_camList", camList);
				HttpContext.Session.SetObject("engineConfig_headList", headList);
                HttpContext.Session.SetObject("engineConfig_injList", injList);
                HttpContext.Session.SetObject("engineConfig_pistList", pistList);

                return (boostNo, camNo, headNo, injNo, pistNo);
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
			List<string> camListLoad = new List<string>();
			List<string> headListLoad = new List<string>();
            List<string> injListLoad = new List<string>();
            List<string> pistListLoad = new List<string>();
            if (formType != "new")
			{
				engListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_engList");
				turbListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_turbList");
				camListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_camList");
				headListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_headList");
                injListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_injList");
                pistListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_pistList");
            }
			//get data from form into lists --> for comparison
			List<List<object>> objectLists = new List<List<object>>
			{
				new List<object>(),
				new List<object>(),
				new List<object>(),
				new List<object>(),
                new List<object>(),
                new List<object>()
			};
			objectLists[0].AddRange(new List<object>	//engine, oil, coolant data
			{
				Engine_Data, Block_Geometry, Oil_Data, Coolant_Data
			});
			for (int i = 0; i < Turbo_Count.Count; i++) //turbo data --> if count = 0 (no turbo) --> list empty
			{
				objectLists[1].Add(Turbo_Data[i]);
			}
			for (int i = 0; i < Cam_Count.Count; i++)	//cam data
			{
				objectLists[2].Add(Cam_Data[i]);
			}
			for (int i = 0; i < Head_Count.Count; i++)	//head data
			{
				objectLists[3].Add(Head_Data[i]);
			}
            int injNo = (Engine_Data.CylinderNo * Inj_ConfigData.PerCylinder);  //injector data
            for (int i = 0; i < injNo; i++) 
            {
                objectLists[4].Add(Inj_Data[i]);
            }
            int pistNo = Engine_Data.CylinderNo;
            for (int i = 0; i < pistNo; i++)
            {
                objectLists[5].Add(Piston_Data[i]);
            }
			List<List<string>> valueLists = new List<List<string>>
			{
				new List<string>(),
				new List<string>(),
				new List<string>(),
				new List<string>(),
                new List<string>(),
                new List<string>()
			};
			for (int i = 0; i < objectLists.Count; i++)
			{
				foreach (object obj in objectLists[i])
				{
					foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
					{
						if (prop.GetValue(obj) != null)
						{
							valueLists[i].Add(Convert.ToString(prop.GetValue(obj)));
						}
					}
				}
			}
            //now pass lists to comparison function and get tokens as output --> use to build query
            ListComparison lc = new ListComparison();
            bool engDataChanged = false;
            bool turbDataChanged = false;
			bool turbRemoved = false;   //for engine which previously had turbos and has now had them removed
			bool camDataChanged = false;
			bool headDataChanged = false;
            bool injDataChanged = false;
            bool pistDataChanged = false;

            engDataChanged = lc.Compare(engListLoad, valueLists[0]);
            turbDataChanged = lc.Compare(turbListLoad, valueLists[1]);
			if (valueLists[1].Count == 0 && turbListLoad.Count != 0)
			{
				turbRemoved = true;
			}
			camDataChanged = lc.Compare(camListLoad, valueLists[2]);
			headDataChanged = lc.Compare(headListLoad, valueLists[3]);
            injDataChanged = lc.Compare(injListLoad, valueLists[4]);
            pistDataChanged = lc.Compare(pistListLoad, valueLists[5]);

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
                new SqlFilter { Type = "userName", Join = "d", Value = HttpContext.Session.GetString("loginData_userName") }
            };
			//INSERT query
			string engInsert = SqlQueries.Declare_engId_engineConfig_new +		//declare table + variable to store engId value
				sql.Insert(engColumns, "eng") +                                 //insert into listed columns in eng table
				SqlQueries.Output_engId_engineConfig_new +                      //output new engId into variable
				sql.Select(engColumns) +                                        //select columns
				sql.From(engTables) +                                           //from tables
				sql.Where(engFilters) +                                         //where columns = parameters
				SqlQueries.End +												//semicolon
				SqlQueries.Select_engId_engineConfig_new;                       //select new engId into variable

			//make any changes to lists as required by each query here
			engColumns.Add(new SqlColumn { Name = "engEdited", Parameterized = true, Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });   //add extra columns for UPDATE query
            engFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });   //add extra filters for UPDATE query

			//UPDATE query
			string engUpdate = sql.Update(engColumns, "eng") +
				sql.From(engTables) +
				sql.Where(engFilters);

            //##### oil queries #####
            List<SqlColumn> oilColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "engId", FromVariable = "engId_new" },  //select engId from variable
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
            if ((formType == "upd" && !engDataChanged && turbDataChanged) ||    //"update" and updating turbo data only --> new turbConfig for old engId
				(formType == "edt"))											//"edit" --> editing existing turbConfig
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

            for (int i = 1; i <= Turbo_Count.Count; i++)  //for as many boost units as specified by user
            {
                string zz = z.ToString() + z.ToString();
                string zzz = z.ToString() + z.ToString() + z.ToString();
                turbColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "turbId" + i, JoinName = "turbId", Join = z.ToString() },  //different parameter name changes param name set in parameterization function
                    new SqlColumn { Name = "turbLoc" + i, Parameterized = true, Value = Turbo_Data[i - 1].Location }
                });
                turbTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "turbo", Alias = z.ToString(), Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "turbType", AliasA = z.ToString(), AliasB = zz, ColumnA = "turbTypeId" },    //join turbType to turbo
                        new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = zz, AliasB = zzz, ColumnA = "boostingTypeId" } //join boostingType to turbType
                    }}
                });
                turbFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "turbSn", ParameterName = "turbSn" + i, Join = z.ToString(), Value = Turbo_Data[i - 1].Serial },   //serial no from turbo table
                    new SqlFilter { Type = "customerPn", ParameterName = "customerPn" + i, Join = zz, Value = Turbo_Data[i - 1].CustomerPartNo },    //part no from turbType
                    new SqlFilter { Type = "boostingType", ParameterName = "boostingType" + i, Join = zzz, Value = Turbo_Data[i - 1].Type }    //boosting type from boostingType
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

			//##### cam queries #####
			List<SqlColumn> camColumns = new List<SqlColumn>();
			if ((formType == "upd" && !engDataChanged && camDataChanged) || (formType == "edt"))
			{
				camColumns.Add(new SqlColumn { Name = "engId", Parameterized = true, Value = engineId.ToString() });
			}
			else
			{
				camColumns.Add(new SqlColumn { Name = "engId", FromVariable = "engId_new" });
			}
			List<SqlTable> camTables = new List<SqlTable>();
			List<SqlFilter> camFilters = new List<SqlFilter>();
			z = 'a';  //reset alias character
			object camObj = null;
			for (int i = 1; i <= Cam_Count.Count; i++)
			{
				string zz = z.ToString() + z.ToString();
				string zzz = z.ToString() + z.ToString() + z.ToString();
				camObj = Cam_Data[i - 1];
				camColumns.AddRange(new List<SqlColumn>
				{
					new SqlColumn { Name = "camId" + i, JoinName = "camId", Join = z.ToString() },
					new SqlColumn { Name = "mop" + i, Parameterized = true, Value = Cam_Data[i - 1].MOP.ToString() },
					new SqlColumn { Name = "camLoc" + i, Parameterized = true, Value = Cam_Data[i - 1].Location },
				});
				camTables.AddRange(new List<SqlTable>
				{
					new SqlTable { Name = "cam", Alias = z.ToString(), Joins = new List<SqlJoin>
					{
						new SqlJoin { Type = "INNER", Table = "camType", AliasA = z.ToString(), AliasB = zz, ColumnA = "camTypeId" }
                    }}
				});
				camFilters.AddRange(new List<SqlFilter>
				{
					new SqlFilter { Type = "camSn", ParameterName = "camSn" + i, Join = z.ToString(), Value = Cam_Data[i - 1].Serial },
                    new SqlFilter { Type = "camType", ParameterName = "camType" + i, Join = zz, Value = Cam_Data[i - 1].Type }
                });
				z++;
			}
			//INSERT
			string camInsert = sql.Insert(camColumns, "camConfig") +
				sql.Select(camColumns) +
				sql.From(camTables) +
				sql.Where(camFilters) +
				SqlQueries.End;

			//update lists
			camColumns.RemoveAll(x => x.Name == "engId");
			camFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

			//UPDATE
			string camUpdate = sql.Update(camColumns, "camConfig") +
				sql.From(camTables) +
				sql.Where(camFilters) +
				SqlQueries.End;

			//##### head queries #####
			List<SqlColumn> headColumns = new List<SqlColumn>();
			if ((formType == "upd" && !engDataChanged && headDataChanged) || (formType == "edt"))
			{
				headColumns.Add(new SqlColumn { Name = "engId", Parameterized = true, Value = engineId.ToString() });
			}
			else
			{
				headColumns.Add(new SqlColumn { Name = "engId", FromVariable = "engId_new" });
			}
			List<SqlTable> headTables = new List<SqlTable>();
			List<SqlFilter> headFilters = new List<SqlFilter>();
			z = 'a';
			object headObj = null;
			for (int i = 1; i <= Head_Count.Count; i++)
			{
				string zz = z.ToString() + z.ToString();
				headObj = Head_Data[i - 1];
				headColumns.AddRange(new List<SqlColumn>
				{
					new SqlColumn { Name = "headId" + i, JoinName = "headId", Join = z.ToString() },
					new SqlColumn { Name = "headLoc" + i, Parameterized = true, Value = Head_Data[i - 1].Location }
				});
				headTables.AddRange(new List<SqlTable>
				{
					new SqlTable { Name = "head", Alias = z.ToString() }
				});
				headFilters.AddRange(new List<SqlFilter>
				{
					new SqlFilter { Type = "headSn", ParameterName = "headSn" + i, Join = z.ToString(), Value = Head_Data[i - 1].Serial }
				});
				z++;
			}
			//INSERT
			string headInsert = sql.Insert(headColumns, "headConfig") +
				sql.Select(headColumns) +
				sql.From(headTables) +
				sql.Where(headFilters) +
				SqlQueries.End;

			//update lists
			headColumns.RemoveAll(x => x.Name == "engId");
			headFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

			//UPDATE
			string headUpdate = sql.Update(headColumns, "headConfig") +
				sql.From(headTables) +
				sql.Where(headFilters) +
				SqlQueries.End;

            //##### injector queries #####
            List<SqlColumn> injColumns = new List<SqlColumn>();
            if ((formType == "upd" && !engDataChanged && injDataChanged) || (formType == "edt"))
            {
                injColumns.Add(new SqlColumn { Name = "engId", Parameterized = true, Value = engineId.ToString() });
            }
            else
            {
                injColumns.Add(new SqlColumn { Name = "engId", FromVariable = "engId_new" });
            }
            List<SqlTable> injTables = new List<SqlTable>();
            List<SqlFilter> injFilters = new List<SqlFilter>();
            z = 'a';
            object injObj = null;
            for (int i = 1; i <= injNo; i++)
            {
                string zz = z.ToString() + z.ToString();
                injObj = Inj_Data[i - 1];
                injColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "injId" + i, JoinName = "injId", Join = z.ToString() },
                    new SqlColumn { Name = "injLoc" + i, Parameterized = true, Value = Inj_Data[i - 1].Location }
                });
                injTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "inj", Alias = z.ToString(), Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "injType", AliasA = z.ToString(), AliasB = zz, ColumnA = "injTypeId" }
                    }}
                });
                injFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "injSn", ParameterName = "injSn" + i, Join = z.ToString(), Value = Inj_Data[i - 1].Serial },
                    new SqlFilter { Type = "injType", Join = zz, Value = Inj_ConfigData.Type }
                });
                z++;
            }
            //INSERT
            string injInsert = sql.Insert(injColumns, "injConfig") +
                sql.Select(injColumns) +
                sql.From(injTables) +
                sql.Where(injFilters) +
                SqlQueries.End;

            //update lists
            injColumns.RemoveAll(x => x.Name == "engId");
            injFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

            //UPDATE
            string injUpdate = sql.Update(injColumns, "injConfig") +
                sql.From(injTables) +
                sql.Where(injFilters) +
                SqlQueries.End;

            //##### piston queries #####
            List<SqlColumn> pistColumns = new List<SqlColumn>();
            if ((formType == "upd" && !engDataChanged && pistDataChanged) || (formType == "edt"))
            {
                pistColumns.Add(new SqlColumn { Name = "engId", Parameterized = true, Value = engineId.ToString() });
            }
            else
            {
                pistColumns.Add(new SqlColumn { Name = "engId", FromVariable = "engId_new" });
            }
            List<SqlTable> pistTables = new List<SqlTable>();
            List<SqlFilter> pistFilters = new List<SqlFilter>();
            z = 'a';
            object pistObj = null;
            for (int i = 1; i <= Engine_Data.CylinderNo; i++)
            {
                string zz = z.ToString() + z.ToString();
                pistObj = Piston_Data[i - 1];
                pistColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "pistonId" + i, JoinName = "pistonId", Join = z.ToString() },
                    new SqlColumn { Name = "pistonLoc" + i, Parameterized = true, Value = Piston_Data[i - 1].Location }
                });
                pistTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "piston", Alias = z.ToString() }
                });
                pistFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "pistonSn", ParameterName = "pistonSn" + i, Join = z.ToString(), Value = Piston_Data[i - 1].Serial }
                });
                z++;
            }
            //INSERT
            string pistInsert = sql.Insert(pistColumns, "pistonConfig") +
                sql.Select(pistColumns) +
                sql.From(pistTables) +
                sql.Where(pistFilters) +
                SqlQueries.End;

            //update lists
            pistColumns.RemoveAll(x => x.Name == "engId");
            pistFilters.Add(new SqlFilter { Type = "engId", Value = engineId.ToString() });

            //UPDATE
            string pistUpdate = sql.Update(pistColumns, "pistonConfig") +
                sql.From(pistTables) +
                sql.Where(pistFilters) +
                SqlQueries.End;

            //now build the query
            string eng = null;
			string oil = null;
			string clt = null;
			string turb = null;
			string turbNull = null; //for updating/editing turbConfig entries to have no turbo data in them
			string cam = null;
			string head = null;
            string inj = null;
            string pist = null;

            string query = null;

			switch (formType)
			{
				case "edt":	//use update queries if correcting errors ("edit")
					eng = engUpdate;
					oil = oilUpdate;
					clt = cltUpdate;
					turb = turbUpdate;
					turbNull = turbUpdateNull;
					cam = camUpdate;
					head = headUpdate;
                    inj = injUpdate;
                    pist = pistUpdate;
                    break;
				default:	//else insert new entries ("new"/"update")
					eng = engInsert;
					oil = oilInsert;
					clt = cltInsert;
					turb = turbInsert;
					turbNull = turbInsertNull;
					cam = camInsert;
					head = headInsert;
                    inj = injInsert;
                    pist = pistInsert;
                    break;
			}
			if (engDataChanged) //if engine data has changed
			{
				query = eng + oil + clt;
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
				if (valueLists[1].Count != 0 && formType == "upd" && engDataChanged)
				{ 
					query += turb;	//if "update" and turbos alraeady existed but haven't changed --> create a new turbConfig to match new engId (if new engId is created as engine data has changed) containing old data
				}
			}
			if (camDataChanged || (formType == "upd" && engDataChanged))
			{
				query += cam;	//create new camConfig either if cam data has changed, or if updating engine (always have cam data --> new config to match engId)
			}
			if (headDataChanged || (formType == "upd" && engDataChanged))
			{
				query += head;
			}
            if (injDataChanged || (formType == "upd" && engDataChanged))
            {
                query += inj;
            }
            if (pistDataChanged || (formType == "upd" && engDataChanged))
            {
                query += pist;
            }

            //query sql db
            using (SqlConnection engineConfigSaveDataCon = new SqlConnection())
            {
				sql.Connect(engineConfigSaveDataCon);

				engColumns.AddRange(oilColumns);
				engColumns.AddRange(cltColumns);
				engColumns.AddRange(turbColumns);
				engColumns.AddRange(turbNullColumns);
				engColumns.AddRange(camColumns);
				engColumns.AddRange(headColumns);
                engColumns.AddRange(injColumns);
                engColumns.AddRange(pistColumns);

                engFilters.AddRange(oilFilters);
				engFilters.AddRange(cltFilters);
				engFilters.AddRange(turbFilters);
				engFilters.AddRange(turbNullFilters);
				engFilters.AddRange(camFilters);
				engFilters.AddRange(headFilters);
                engFilters.AddRange(injFilters);
                engFilters.AddRange(pistFilters);

                if (query != null)
				{
					sql.ExecuteVoid(engineConfigSaveDataCon, query, engColumns, engFilters);
				}
				engineConfigSaveDataCon.Dispose();
			}
        }
        public string DropDownHTML(string type, int componentNo = 0, string condition1 = null, string condition2 = null)
        {
            string selectedValue = null;
			string selector = null;
			List<SqlColumn> columns = new List<SqlColumn>();
			List<SqlTable> tables = new List<SqlTable>();
			List<SqlFilter> filters = new List<SqlFilter>();
			List<SqlSort> sorts = new List<SqlSort>();

			switch (type)
            {
                case "location":
                    selectedValue = HttpContext.Session.GetString("engineConfig_location");
					columns.Add(new SqlColumn { Name = "locationType" });
					tables.Add(new SqlTable { Name = "locationType" });
                    break;
                case "project":
                    selectedValue = HttpContext.Session.GetString("engineConfig_project");
					columns.Add(new SqlColumn { Name = "(projectCode + ' ' + engineType)" });
					tables.Add(new SqlTable { Name = "project" });
                    break;
                case "engineType":
                    selectedValue = HttpContext.Session.GetString("engineConfig_engineType");
					columns.Add(new SqlColumn { Name = "engType" });
					tables.Add(new SqlTable { Name = "engType" });
                    break;
                case "boostingType":
                    selectedValue = HttpContext.Session.GetString("engineConfig_boostType" + componentNo);
					columns.Add(new SqlColumn { Name = "boostingType" });
					tables.Add(new SqlTable { Name = "boostingType" });
                    break;
                case "oilManufacturer":
                    selectedValue = HttpContext.Session.GetString("engineConfig_oilManufacturer");
					selector = "DISTINCT";
					columns.Add(new SqlColumn { Name = "oilManufacturer" });
					tables.Add(new SqlTable { Name = "oilType" });
                    break;
                case "coolantType":
                    selectedValue = HttpContext.Session.GetString("engineConfig_coolantType");
					selector = "DISTINCT";
					columns.Add(new SqlColumn { Name = "coolantType" });
					tables.Add(new SqlTable { Name = "coolantType" });
                    break;
				case "oiltype":
					selectedValue = HttpContext.Session.GetString("engineConfig_oilType");
					columns.Add(new SqlColumn { Name = "oilRange" });
					tables.Add(new SqlTable { Name = "oilType" });
					filters.Add(new SqlFilter { Type = "oilManufacturer", Value = condition1 });
					sorts.Add(new SqlSort { Type = "oilRange", Order = "ASC" });
					break;
				case "oilgrade":
					selectedValue = HttpContext.Session.GetString("engineConfig_oilGrade");
					columns.Add(new SqlColumn { Name = "oilGrade" });
					tables.Add(new SqlTable { Name = "oilType" });
					filters.AddRange(new List<SqlFilter> {
						new SqlFilter { Type = "oilManufacturer", Value = condition1 },
						new SqlFilter { Type = "oilRange", Value = condition2 },
					});
					sorts.Add(new SqlSort { Type = "oilGrade", Order = "ASC" });
					break;
				case "cltratio":
					selectedValue = HttpContext.Session.GetString("engineConfig_coolantRatio");
					columns.Add(new SqlColumn { Name = "coolantRatio" });
					tables.Add(new SqlTable { Name = "coolantType" });
					filters.Add(new SqlFilter { Type = "coolantType", Value = condition1 });
					sorts.Add(new SqlSort { Type = "coolantRatio", Order = "ASC" });
					break;
				case "boostcust":
					selectedValue = HttpContext.Session.GetString("engineConfig_boostCust" + componentNo);
					columns.Add(new SqlColumn { Name = "customerPn" });
					tables.Add(new SqlTable
					{
						Name = "turbType",
						Alias = "a",
						Joins = new List<SqlJoin>
					{
						new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = "a", AliasB = "b", ColumnA = "boostingTypeId" }
					}
					});
					filters.Add(new SqlFilter { Type = "boostingType", Value = condition1 });
					sorts.Add(new SqlSort { Type = "customerPn", Order = "ASC" });
					break;
				case "boostsn":
					selectedValue = HttpContext.Session.GetString("engineConfig_boostSn" + componentNo);
					columns.Add(new SqlColumn { Name = "turbSn" });
					tables.Add(new SqlTable
					{
						Name = "turbo",
						Alias = "a",
						Joins = new List<SqlJoin>
					{
						new SqlJoin { Type = "INNER", Table = "turbType", AliasA = "a", AliasB = "b", ColumnA = "turbTypeId" },
						new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = "b", AliasB = "c", ColumnA = "boostingTypeId" }
					}
					});
					filters.AddRange(new List<SqlFilter> {
						new SqlFilter { Type = "boostingType", Value = condition1 },
						new SqlFilter { Type = "customerPn", Value = condition2 },
					});
					break;
                case "camType":
                    selectedValue = HttpContext.Session.GetString("engineConfig_camType" + componentNo);
                    selector = "DISTINCT";
                    columns.Add(new SqlColumn { Name = "camType" });
                    tables.Add(new SqlTable { Name = "camType" });
                    sorts.Add(new SqlSort { Type = "camType", Order = "DESC" });    //intake first
                    break;
				case "camsn":
					selectedValue = HttpContext.Session.GetString("engineConfig_camSn" + componentNo);
					columns.Add(new SqlColumn { Name = "camSn" });
					tables.Add(new SqlTable { Name = "cam", Alias = "a", Joins = new List<SqlJoin>
					{
						new SqlJoin { Type = "INNER", Table = "camType", AliasA = "a", AliasB = "b", ColumnA = "camTypeId" }
					}
					});
					filters.Add(new SqlFilter { Type = "camType", Join = "b", Value = condition1 });
                    sorts.Add(new SqlSort { Type = "camAdded", Order = "DESC" });
                    break;
				case "headSn":
					selectedValue = HttpContext.Session.GetString("engineConfig_headSn" + componentNo);
					columns.Add(new SqlColumn { Name = "headSn" });
					tables.Add(new SqlTable { Name = "head" });
					sorts.Add(new SqlSort { Type = "headAdded", Order = "DESC" });
					break;
                case "injType":
                    selectedValue = HttpContext.Session.GetString("engineConfig_injType");
                    selector = "DISTINCT";
                    columns.Add(new SqlColumn { Name = "injType" });
                    tables.Add(new SqlTable { Name = "injType" });
                    sorts.Add(new SqlSort { Type = "injType", Order = "DESC" });    //PFI first
                    break;
                case "injsn":
                    selectedValue = HttpContext.Session.GetString("engineConfig_injSn" + componentNo);
                    columns.Add(new SqlColumn { Name = "injSn" });
                    tables.Add(new SqlTable
                    {
                        Name = "inj",
                        Alias = "a",
                        Joins = new List<SqlJoin>
                        {
                            new SqlJoin { Type = "INNER", Table = "injType", AliasA = "a", AliasB = "b", ColumnA = "injTypeId" }
                        }
                    });
                    filters.Add(new SqlFilter { Type = "injType", Join = "b", Value = condition1 });
                    sorts.Add(new SqlSort { Type = "injAdded", Order = "DESC" });
                    break;
                case "pistSn":
                    selectedValue = HttpContext.Session.GetString("engineConfig_pistSn" + componentNo);
                    columns.Add(new SqlColumn { Name = "pistonSn" });
                    tables.Add(new SqlTable { Name = "piston" });
                    sorts.Add(new SqlSort { Type = "pistonAdded", Order = "DESC" });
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
		//function to update dropdown box options based on chosen value of previous dropdown --> called using js ajax request
        public JsonResult OnPostConditionalDropDown(string type, string condition1, string condition2 = null, int componentNo = 0, 
			int maxComponentNo = 0)
        {
			if (componentNo > maxComponentNo)   //check
			{
				return new JsonResult("");
			}
			string dropdownHTML = DropDownHTML(type, componentNo, condition1, condition2);	//call dropdown function
			return new JsonResult(dropdownHTML);
        }
        public IActionResult OnPostSubmit()
        {
			if (ModelState.IsValid)
			{
				//save data to sql db
				SaveData();
				//clear all session variables for this form
				ClearSession cs = new ClearSession();
				cs.Form("engineConfig");
				//add values to session storage for "FormSubmit" success message
				HttpContext.Session.SetString("submit_service", "Eng. Config.");
				HttpContext.Session.SetString("submit_name", "Engine Configuration Form");
				HttpContext.Session.SetString("submit_heading", "Engine Number/Project:");
				HttpContext.Session.SetString("submit_title", Engine_Data.EngineNo + "/" + Engine_Data.Project);
				HttpContext.Session.SetString("submit_menu", "/Services/EngineConfiguration/EngineConfiguration_MainMenu");
				//redirect
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
        }
        public IActionResult OnPostBack()
		{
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
    public class TurboCount	//number of boost units --> used to determine number of entries to add/update in turbo data sql table
    {
        public int Count { get; set; }
    }
    public class TurboData	//boost unit data --> one set per unit, need to bind 4 times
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
	public class CamCount
	{
		public int Count { get; set; }
	}
	public class CamData
	{
		[Required(ErrorMessage = "Camshaft Type Required!")]
		public string Type { get; set; }
		[Required(ErrorMessage = "Serial Number Required!")]
		public string Serial { get; set; }
		[Required(ErrorMessage = "MOP Required!")]
		[RegularExpression(@"^\d+\.\d{1}$", ErrorMessage = "1 Decimal Place Required")]
		public decimal MOP { get; set; }
		[Required(ErrorMessage = "Location Required!")]
		public string Location { get; set; }
	}
	public class HeadCount
	{
		public int Count { get; set; }
	}
	public class HeadData
	{
		[Required(ErrorMessage = "Serial Number Required!")]
		public string Serial { get; set; }
		[Required(ErrorMessage = "Location Required!")]
		public string Location { get; set; }
	}
	public class InjConfigData
	{
        public string Type { get; set; }
        public int PerCylinder { get; set; }
	}
	public class InjData
	{
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
	public class PistonData
	{
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
}