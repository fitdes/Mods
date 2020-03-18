using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MODS.Utils.SessionUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.IO;
using ExcelDataReader;
using System.Data;
using MODS.Utils.ETSCheckerUtils;
using Newtonsoft.Json;
using Microsoft.Extensions.FileProviders;
using System.Text.RegularExpressions;
using UtilitiesExtensionsLib.Extensions;
using System.Text;
using MODS.Utils.HomeUtils;

namespace MODS.Pages
{
    public class HomeModel : PageModel
    {
        public JsonResult OnPostBuildHTML(string accessLevel)
        {
            //accessLevel = "Technician";
            int tilesPerRow = 3;
            Dictionary<string, homeData> dict = new Dictionary<string, homeData>
            {                               //Use underscore for new line
                {"proj", new homeData{name = "Projects", link = "/Services/Projects/Projects_Menu", imageLink = "images/mahle_mediabase/cropped_640x360/enginecover_cropped_640x360.jpg" } },
                {"comp", new homeData{name = "Engine_Components", link = "/Services/EngineComponents/EngineComponents_Menu", imageLink = "images/mahle_mediabase/cropped_640x360/pistonrod_cropped_640x360.jpg"} },
                {"fuel", new homeData{name = "Fuel", link = "/Services/FuelData/FuelData_MainMenu", imageLink = "images/web_sources/fuel_cropped_640x360.jpg"} },
                {"charts", new homeData{name = "Data Charts", link = "/Services/Charting/Dash", imageLink = "images/web_sources/blur-chart-check-up-640x.jpg"} },
                {"testrecord", new homeData{name = "Engine_Test Record", link = "/Services/EngineTestRecord/EngineTestRecordForm", imageLink = "images/mahle_mediabase/cropped_640x360/engine2_cropped_640x360.jpg"} },
                {"addusers", new homeData{name = "Add Users", link = "/LoginLogout/NewUser", imageLink = "images/mahle_mediabase/cropped_640x360/rdec_cropped_640x360_2.jpg"} },
                {"changelogs", new homeData{name = "Test Cell_Changelogs", link = "/Services/TestCellRecord/TestCellRecordForm_MainMenu", imageLink = "images/web_sources/cables-connection-data-640x.jpg"} },
                {"resplot", new homeData{name = "Residency_Plots", link = "/Services/Charting/ResidencyPlot", imageLink = "images/web_sources/originals/heatMap2.png"} },
                {"alarms", new homeData{name = "Test Cell_Alarms Checker", link = "/Services/ETSChecker/ETSChecker", imageLink = "images/web_sources/alarms_cropped_640x360.jpg"} },
                {"oil", new homeData{name = "Oil Samples", link = "/Services/OilSample/QuickOilInfo", imageLink = "images/web_sources/originals/two-test-tubes-small.jpg"} }
                //Add new tiles here
            };

            List<homeData> homeList = new List<homeData>();
            switch (accessLevel)
            {
                case "TestEngineer":
                    homeList.Add(dict["proj"]);
                    homeList.Add(dict["comp"]);
                    homeList.Add(dict["fuel"]);
                    homeList.Add(dict["charts"]);
                    //homeList.Add(dict["testrecord"]);
                    homeList.Add(dict["addusers"]);
                    homeList.Add(dict["changelogs"]);
                    homeList.Add(dict["resplot"]);
                    homeList.Add(dict["alarms"]);
                    homeList.Add(dict["oil"]);
                    break;
                case "Engineer":
                    homeList.Add(dict["proj"]);
                    homeList.Add(dict["comp"]);
                    homeList.Add(dict["fuel"]);
                    homeList.Add(dict["charts"]);
                    homeList.Add(dict["testrecord"]);
                    homeList.Add(dict["resplot"]);
                    break;
                case "Technician":
                    homeList.Add(dict["fuel"]);
                    homeList.Add(dict["charts"]);
                    homeList.Add(dict["testrecord"]);
                    homeList.Add(dict["changelogs"]);
                    break;
                case "Manager":
                    homeList.Add(dict["charts"]);
                    break;
                default:
                    break;
            }
            return new JsonResult(buildMenu.buildTileMenu(homeList, tilesPerRow));
        }
    }
}