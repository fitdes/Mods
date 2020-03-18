using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.HomeUtils;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_MainMenuModel : PageModel
    {
        public JsonResult OnPostBuildHTML(string accessLevel)
        {
            int tilesPerRow = 3;
            Dictionary<string, homeData> dict = new Dictionary<string, homeData>
            {
                {"newReport", new homeData{name = "Upload New_Fuel Report", link = "/Services/FuelData/FuelData_EnterForm", imageLink = "/images/web_sources/oil_drill_640x360.jpg" } },
                {"viewReport", new homeData{name = "View Existing_Fuel Reports", link = "/Services/FuelData/FuelData_FuelSelector", imageLink = "/images/web_sources/modern-petrol-station.jpg" } },
                {"viewLegReport", new homeData{name = "View Legacy_Fuel Reports", link = "/Services/FuelData/FuelData_FuelSelectorLegacy", imageLink = "/images/web_sources/abandoned-pump.jpg" } },
                {"fuelLevels", new homeData{name = "Fuel Tank Levels", link = "/Services/FuelLevelCharts/Fuel_Levels", imageLink = "/images/web_sources/fuelLevel_cropped.jpg" } }
            };
            List<homeData> menuList = new List<homeData>
            {
                dict["newReport"],
                dict["viewReport"],
                dict["viewLegReport"],
                dict["fuelLevels"]
            };

            return new JsonResult(buildMenu.buildTileMenu(menuList, tilesPerRow));
        }
    }
}