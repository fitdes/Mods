using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.IO;
using ExcelDataReader;
using MODS.Utils.ETSCheckerUtils;
using Microsoft.Extensions.FileProviders;

namespace MODS.Utils.ETSCheckerUtils
{
    public class CompareAlarms
    {
        public static List<comparedAlarmsData> compare(List<List<string>> currentAlarms, List<List<string>> ETS)
        {
            List<comparedAlarmsData> comparedData = new List<comparedAlarmsData>();
            for (int i = 1; i < ETS.Count(); i++)
            {
                string channelName = ETS[i][0];
                comparedAlarmsData comparedRowData = new comparedAlarmsData();
                comparedRowData.currentLA = string.Empty;
                comparedRowData.currentLS = string.Empty;
                comparedRowData.currentHA = string.Empty;
                comparedRowData.currentHS = string.Empty;

                comparedRowData.channelname = channelName;
                for (int x = 1; x < ETS[i].Count(); x++)
                {
                    switch (ETS[0][x])
                    {
                        case "Low Alarm":
                            comparedRowData.ETSLA = ETS[i][x];
                            break;
                        case "Low Shutdown":
                            comparedRowData.ETSLS = ETS[i][x];
                            break;
                        case "High Alarm":
                            comparedRowData.ETSHA = ETS[i][x];
                            break;
                        case "High Shutdown":
                            comparedRowData.ETSHS = ETS[i][x];
                            break;
                        default:
                            break;
                    }
                }
                for (int y = 0; y < currentAlarms.Count(); y++)
                {
                    if (Regex.Match(currentAlarms[y][1], $@"((?i){channelName})").Success)
                    {
                        for (int z = 0; z < currentAlarms[y].Count(); z++)
                        {
                            switch (currentAlarms[0][z])
                            {
                                case "Low Alarm":
                                    comparedRowData.currentLA = currentAlarms[y][z];
                                    break;
                                case "Low SD":
                                    comparedRowData.currentLS = currentAlarms[y][z];
                                    break;
                                case "Hi Alarm":
                                    comparedRowData.currentHA = currentAlarms[y][z];
                                    break;
                                case "Hi SD":
                                    comparedRowData.currentHS = currentAlarms[y][z];
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }

                comparedRowData.sameLA = (comparedRowData.currentLA == comparedRowData.ETSLA);
                comparedRowData.sameLS = (comparedRowData.currentLS == comparedRowData.ETSLS);
                comparedRowData.sameHA = (comparedRowData.currentHA == comparedRowData.ETSHA);
                comparedRowData.sameHS = (comparedRowData.currentHS == comparedRowData.ETSHS);

                comparedData.Add(comparedRowData);
            }
            return comparedData;
        }
    }
}
