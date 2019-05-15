using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using MODS.Tools;
using MODS.TestEngDbModels;
using System.Linq;
using Microsoft.EntityFrameworkCore;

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
        public HeadCount Head_Count { get; set; }
        [BindProperty]
        public List<HeadData> Head_Data { get; set; } = new List<HeadData>();
        [BindProperty]
        public CamCount Cam_Count { get; set; }
        [BindProperty]
        public List<CamData> Cam_Data { get; set; } = new List<CamData>();
        [BindProperty]
        public List<PistonData> Piston_Data { get; set; } = new List<PistonData>(); //no Piston_Count class required --> always same as cylinder no
        [BindProperty]
        public InjConfigData Injector_ConfigData { get; set; }
        [BindProperty]
        public List<InjData> Injector_Data { get; set; } = new List<InjData>();
        [BindProperty]
        public BoostCount Boost_Count { get; set; }
        [BindProperty]
        public List<BoostData> Boost_Data { get; set; } = new List<BoostData>();    //create a list when binding multiple instances of the same object --> add new members to list when binding (on page)

        //load data from sql db
        public (int turbNo, int camNo, int headNo, int injNo, int pistNo) LoadData()
        {
            //clear session variables first to avoid previous values being loaded into form
            ClearSession.Form("engineConfig");
            //use page url to determine form type and unique engine id
            string formType = RouteData.Values["text"].ToString();
            int formEngId = Convert.ToInt32(RouteData.Values["id"]);
            //initialize variables for return
            int turbNo = 0, pistonNo = 0, injNo = 0, headNo = 0, camNo = 0;
            List<Turbo> turbList = new List<Turbo>();
            List<Piston> pistonList = new List<Piston>();
            List<Inj> injList = new List<Inj>();
            List<Head> headList = new List<Head>();
            List<Cam> camList = new List<Cam>();
            if (formType != "new")  //exit if form is new --> no data to load
            {
                using (var context = new TestEngContext())
                {
                    //engine data
                    var eng = context.Eng.Where(x => x.EngId == formEngId)
                        .Include(x => x.LocationType)
                        .Include(x => x.Project)
                        .Include(x => x.EngType)
                        .Single();
                    ECFEngSession.Eng(eng);	//store values to display on form, and id for comparison later
                    //oil data
                    var oil = context.Oil.Where(x => x.EngId == formEngId)
                        .Include(x => x.OilType).SingleOrDefault();
					if (oil != null)
						ECFOilSession.Oil(oil);
                    //coolant data
                    var coolant = context.Coolant.Where(x => x.EngId == formEngId)
                        .Include(x => x.CoolantType).SingleOrDefault();
					if (coolant != null)
						ECFCoolantSession.Coolant(coolant);
					//turbo data
                    var turbConfig = context.TurbConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.TurbConfigUpdated).FirstOrDefault();
					if (turbConfig != null)
						(turbNo, turbList) = ECFTurbSession.Turbo(turbConfig);
                    //camshaft data
                    var camConfig = context.CamConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.CamConfigUpdated).FirstOrDefault();
					if (camConfig != null)
						(camNo, camList) = ECFCamSession.Cam(camConfig);
                    //cylinder head data
                    var headConfig = context.HeadConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.HeadConfigUpdated).FirstOrDefault();
					if (headConfig != null)
						(headNo, headList) = ECFHeadSession.Head(headConfig);
                    //injector data
                    var injConfig = context.InjConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.InjConfigUpdated).FirstOrDefault();
					if (injConfig != null)
						(injNo, injList) = ECFInjSession.Inj(injConfig);
                    //piston data
                    var pistonConfig = context.PistonConfig.Where(x => x.EngId == formEngId).OrderByDescending(x => x.PistonConfigUpdated).FirstOrDefault();
					if (pistonConfig != null)
						(pistonNo, pistonList) = ECFPistonSession.Piston(pistonConfig);
                }
            }
            return (turbNo, camNo, headNo, injNo, pistonNo);
        }
        //save data to sql db
        public void SaveData()
        {
			//get data off of form
			//compare to old data
			//insert/update db
			//save changes

			//page data
			string formType = RouteData.Values["text"].ToString();
			int engineId = Convert.ToInt32(RouteData.Values["id"]);

			//get id's from session then get data from db
			int engId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_engineId"));
			int oilId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_oilId"));
			int coolantId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_coolantId"));
			int turbConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_turbConfigId"));
			int camConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_camConfigId"));
			int headConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_headConfigId"));
			int injConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_injConfigId"));
			int pistonConfigId = Convert.ToInt32(HttpContext.Session.GetInt32("engineConfig_pistonConfigId"));

			using (TestEngContext context = new TestEngContext())
			{
				if (formType != "new")
				{
					//get loaded data for comparison
					var eng = engId != 0 ? context.Eng.Where(x => x.EngId == engId).Single() : null;
					var oil = oilId != 0 ? context.Oil.Where(x => x.OilId == oilId).Single() : null;
					var coolant = coolantId != 0 ? context.Coolant.Where(x => x.CoolantId == coolantId).Single() : null;
					List<Turbo> turbListLoad = ECFGetComponents.GetTurbos(turbConfigId, context);
					List<Cam> camListLoad = ECFGetComponents.GetCams(camConfigId, context);
					List<Head> headListLoad = ECFGetComponents.GetHeads(headConfigId, context);
					List<Inj> injListLoad = ECFGetComponents.GetInjs(injConfigId, context);
					List<Piston> pistonListLoad = ECFGetComponents.GetPistons(pistonConfigId, context);
					//compare data
				}
				//insert new records or update existing records based on comparison (or all new if new engine)
			}

            /*//page data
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
                turbListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_boostList");
                camListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_camList");
                headListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_headList");
                injListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_injectorList");
                pistListLoad = HttpContext.Session.GetObject<List<string>>("engineConfig_pistonList");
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
            for (int i = 0; i < Boost_Count.Count; i++) //turbo data --> if count = 0 (no turbo) --> list empty
            {
                objectLists[1].Add(Boost_Data[i]);
            }
            for (int i = 0; i < Cam_Count.Count; i++)   //cam data
            {
                objectLists[2].Add(Cam_Data[i]);
            }
            for (int i = 0; i < Head_Count.Count; i++)  //head data
            {
                objectLists[3].Add(Head_Data[i]);
            }
            int injNo = (Engine_Data.CylinderNo * Injector_ConfigData.PerCylinder);  //injector data
            for (int i = 0; i < injNo; i++)
            {
                objectLists[4].Add(Injector_Data[i]);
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
            string engInsert = SqlQueries.Declare_engId_engineConfig_new +      //declare table + variable to store engId value
                sql.Insert(engColumns, "eng") +                                 //insert into listed columns in eng table
                SqlQueries.Output_engId_engineConfig_new +                      //output new engId into variable
                sql.Select(engColumns) +                                        //select columns
                sql.From(engTables) +                                           //from tables
                sql.Where(engFilters) +                                         //where columns = parameters
                SqlQueries.End +                                                //semicolon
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
                (formType == "edt"))                                            //"edit" --> editing existing turbConfig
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

            for (int i = 1; i <= Boost_Count.Count; i++)  //for as many boost units as specified by user
            {
                string zz = z.ToString() + z.ToString();
                string zzz = z.ToString() + z.ToString() + z.ToString();
                string zzzz = z.ToString() + z.ToString() + z.ToString() + z.ToString();
                turbColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "turbId" + i, JoinName = "turbId", Join = z.ToString() },  //different parameter name changes param name set in parameterization function
					new SqlColumn { Name = "turbLoc" + i, Parameterized = true, Value = Boost_Data[i - 1].Location }
                });
                turbTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "turbo", Alias = z.ToString(), Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "turbType", AliasA = z.ToString(), AliasB = zz, ColumnA = "turbTypeId" },    //join turbType to turbo
						new SqlJoin { Type = "INNER", Table = "boostingType", AliasA = zz, AliasB = zzz, ColumnA = "boostingTypeId" }, //join boostingType to turbType
						new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = zz, AliasB = zzzz, ColumnA = "manufacturerId" }
                    } }
                });
                turbFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "turbSn", ParameterName = "turbSn" + i, Join = z.ToString(), Value = Boost_Data[i - 1].Serial },   //serial no from turbo table
					new SqlFilter { Type = "customerPn", ParameterName = "customerPn" + i, Join = zz, Value = Boost_Data[i - 1].CustomerPartNo },    //part no from turbType
					new SqlFilter { Type = "boostingType", ParameterName = "boostingType" + i, Join = zzz, Value = Boost_Data[i - 1].Type },    //boosting type from boostingType
					new SqlFilter { Type = "manufacturer", ParameterName = "boostManufacturer" + i, Join = zzzz, Value = Boost_Data[i - 1].Manufacturer }    //manufacturer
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
                    new SqlFilter { Type = "camType", ParameterName = "camType" + i, Join = zz, Value = Cam_Data[i - 1].Type },
                    new SqlFilter { Type = "camPartNo", ParameterName = "camPartNo" + i, Join = zz, Value = Cam_Data[i - 1].PartNo }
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
                string zzz = z.ToString() + z.ToString() + z.ToString();
                headObj = Head_Data[i - 1];
                headColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "headId" + i, JoinName = "headId", Join = z.ToString() },
                    new SqlColumn { Name = "headLoc" + i, Parameterized = true, Value = Head_Data[i - 1].Location }
                });
                headTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "head", Alias = z.ToString(), Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "headType", AliasA = z.ToString(), AliasB = zz, ColumnA = "headTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = zz, AliasB = zzz, ColumnA = "manufacturerId" }
                    }}
                });
                headFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "manufacturer", ParameterName = "headManufacturer" + i, Join = zzz, Value = Head_Data[i - 1].Manufacturer },
                    new SqlFilter { Type = "headPartNo", ParameterName = "headPartNo" + i, Join = zz, Value = Head_Data[i - 1].PartNo },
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
                string zzz = z.ToString() + z.ToString() + z.ToString();
                injObj = Injector_Data[i - 1];
                injColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "injId" + i, JoinName = "injId", Join = z.ToString() },
                    new SqlColumn { Name = "injLoc" + i, Parameterized = true, Value = Injector_Data[i - 1].Location }
                });
                injTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "inj", Alias = z.ToString(), Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "injType", AliasA = z.ToString(), AliasB = zz, ColumnA = "injTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = zz, AliasB = zzz, ColumnA = "manufacturerId" }
                    }}
                });
                injFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "injType", Join = zz, Value = Injector_ConfigData.Type },
                    new SqlFilter { Type = "manufacturer", ParameterName = "injManufacturer" + i, Join = zzz, Value = Injector_Data[i - 1].Manufacturer },
                    new SqlFilter { Type = "injPartNo", ParameterName = "injPartNo" + i, Join = zz, Value = Injector_Data[i - 1].PartNo },
                    new SqlFilter { Type = "injSn", ParameterName = "injSn" + i, Join = z.ToString(), Value = Injector_Data[i - 1].Serial }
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
                string zzz = z.ToString() + z.ToString() + z.ToString();
                pistObj = Piston_Data[i - 1];
                pistColumns.AddRange(new List<SqlColumn>
                {
                    new SqlColumn { Name = "pistonId" + i, JoinName = "pistonId", Join = z.ToString() },
                    new SqlColumn { Name = "pistonLoc" + i, Parameterized = true, Value = Piston_Data[i - 1].Location }
                });
                pistTables.AddRange(new List<SqlTable>
                {
                    new SqlTable { Name = "piston", Alias = z.ToString(), Joins = new List<SqlJoin>
                    {
                        new SqlJoin { Type = "INNER", Table = "pistonType", AliasA = z.ToString(), AliasB = zz, ColumnA = "pistonTypeId" },
                        new SqlJoin { Type = "INNER", Table = "manufacturer", AliasA = zz, AliasB = zzz, ColumnA = "manufacturerId" }
                    }}
                });
                pistFilters.AddRange(new List<SqlFilter>
                {
                    new SqlFilter { Type = "manufacturer", ParameterName = "pistonManufacturer" + i, Join = zzz, Value = Piston_Data[i - 1].Manufacturer },
                    new SqlFilter { Type = "pistonPartNo", ParameterName = "pistonPartNo" + i, Join = zz, Value = Piston_Data[i - 1].PartNo },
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
                case "edt": //use update queries if correcting errors ("edit")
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
                default:    //else insert new entries ("new"/"update")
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
            if (turbDataChanged)    //if turbo data has changed
            {
                if (turbRemoved)    //if turbos have been removed
                {
                    query += turbNull;
                }
                else
                {
                    if (turbListLoad.Count != 0)    //if engine previously had turbos
                    {
                        query += turb;  //insert new or update existing turbConfig based on form type
                    }
                    else
                    {
                        query += turbInsert;    //if it didn't --> need to insert new turbConfig irrespective of form type
                    }
                }
            }
            else
            {
                if (valueLists[1].Count != 0 && formType == "upd" && engDataChanged)
                {
                    query += turb;  //if "update" and turbos alraeady existed but haven't changed --> create a new turbConfig to match new engId (if new engId is created as engine data has changed) containing old data
                }
            }
            if (camDataChanged || (formType == "upd" && engDataChanged))
            {
                query += cam;   //create new camConfig either if cam data has changed, or if updating engine (always have cam data --> new config to match engId)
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
            }*/
        }
        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, componentNo: componentNo);
        }
        //function to update dropdown box options based on chosen value of previous dropdown --> called using js ajax request
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }
        public JsonResult OnPostAJAXRedirect(string type)
        {
            HttpContext.Session.SetBoolean("newComponent_subForm", true);
            return new JsonResult("Success!");
        }
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data to sql db
                SaveData();
                //clear all session variables for this form
                ClearSession.Form("engineConfig");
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
            ClearSession.Form("engineConfig");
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
    public class HeadCount
    {
        public int Count { get; set; }
    }
    public class HeadData
    {
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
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
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "MOP Required!")]
        [RegularExpression(@"^\d+\.\d{1}$", ErrorMessage = "1 Decimal Place Required")]
        public decimal MOP { get; set; }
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
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
    public class PistonData
    {
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]
        public string PartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
    public class BoostCount //number of boost units --> used to determine number of entries to add/update in turbo data sql table
    {
        public int Count { get; set; }
    }
    public class BoostData  //boost unit data --> one set per unit, need to bind 4 times
    {
        [Required(ErrorMessage = "Boost Unit Type Required!")]
        public string Type { get; set; }
        [Required(ErrorMessage = "Manufacturer Required!")]
        public string Manufacturer { get; set; }
        [Required(ErrorMessage = "Part Number Required!")]  //will only look at either dropdown or text input for value --> one will always be disabled so no conflict
        public string CustomerPartNo { get; set; }
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Location Required!")]
        public string Location { get; set; }
    }
}