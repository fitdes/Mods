using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MODS.Utils.HomeUtils
{
    public class buildMenu
    {
        public static string buildTileMenu(List<homeData> tileList, int tilesPerRow = 3)
        {
            int numItems = tileList.Count();
            List<int> numRowsandTiles = new List<int>();
            while (true)
            {
                if (numItems >= tilesPerRow)
                {
                    numRowsandTiles.Add(tilesPerRow);
                }
                else if (numItems <= 0)
                {
                    break;
                }
                else
                {
                    numRowsandTiles.Add(numItems);
                }
                numItems = numItems - tilesPerRow;
            }

            string html = "<div class='tileMenuDiv'>";
            int labelCount = 0;
            int imageCount = 0;
            foreach (int numTiles in numRowsandTiles)
            {
                html += $"<div class='tileMenuRowDiv columns{numTiles}'>";

                html += "<div class='tileMenuLinkContainer'>";
                for (int i = 0; i < numTiles; i++)
                {
                    string numLines = (Regex.Matches(tileList[labelCount].name, "_").Count() + 1).ToString();
                    string label = Regex.Replace(tileList[labelCount].name, "_", "<br>");
                    html += $"<a class='tileMenuLink textRows{numLines}' href='{tileList[labelCount].link}'>{label}</a>";
                    labelCount++;
                }
                html += "</div>";


                html += "<div class='tileMenuImageContainer'>";
                for (int x = 0; x < numTiles; x++)
                {
                    html += "<div class='tileMenuImageDiv'>";
                    html += $"<img src='{tileList[imageCount].imageLink}' style='filter: blur(0.5px); transform: scale(1.005)' />";
                    html += "</div>";
                    imageCount++;
                }
                html += "</div>";

                html += "</div>";
            }
            html += "</div>";
            return html;
        }
    }
}
