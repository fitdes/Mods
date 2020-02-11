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
        public static (List<comparedAlarmsData>, List<extraAlarmsData>) compare(List<List<string>> currentAlarms, List<List<string>> currentAlarmsCR, List<List<string>> ETS, bool isPuma)
        {
            List<List<string>> tempAlarms = new List<List<string>>(currentAlarms);
            tempAlarms.RemoveAt(0);
            int LAIndex = 6;        //Low Alarms Row Index
            int LSIndex = 7;        //Low Shutdown Row Index
            int HAIndex = 5;        //High Alarms Row Index
            int HSIndex = 4;        //High Shutdown Row Index
            int HRIndex = 1;        //High Reaction Row Index
            int LRIndex = 2;        //Low Reaction Row Index
            for (int z = 0; z < currentAlarms[0].Count(); z++)
            {
                switch (currentAlarms[0][z])                    //Finds the indexes of the alarms and shutdown values in the normal table
                {
                    case "Low Alarm":
                    case "Lower Warn":
                        LAIndex = z;
                        break;
                    case "Low SD":
                    case "Lower Alarm":
                        LSIndex = z;
                        break;
                    case "Hi Alarm":
                    case "Upper Warn":
                        HAIndex = z;
                        break;
                    case "Hi SD":
                    case "Upper Alarm":
                        HSIndex = z;
                        break;
                    default:
                        break;
                }
            }

            List<List<string>> tempAlarmsCR = new List<List<string>>(currentAlarmsCR);
            int LAIndexCR = 3;
            int LSIndexCR = 2;
            int HAIndexCR = 4;
            int HSIndexCR = 5;
            if (currentAlarmsCR.Count() > 0)
            {
                tempAlarmsCR.RemoveAt(0);
                for (int z = 0; z < currentAlarmsCR[0].Count(); z++)
                {
                    switch (currentAlarmsCR[0][z])                      //Finds the indexes of the alarms and shutdown values in the cold run table
                    {                                                   //Almost certainly the same as above but just in case
                        case "Low Alarm":
                        case "Lower Warn":
                            LAIndexCR = z;
                            break;
                        case "Low SD":
                        case "Lower Alarm":
                            LSIndexCR = z;
                            break;
                        case "Hi Alarm":
                        case "Upper Warn":
                            HAIndexCR = z;
                            break;
                        case "Hi SD":
                        case "Upper Alarm":
                            HSIndexCR = z;
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                currentAlarmsCR = new List<List<string>>(currentAlarms);
                LAIndexCR = LAIndex;
                LSIndexCR = LSIndex;
                HAIndexCR = HAIndex;
                HSIndexCR = HSIndex;
            }
            
            

            List<comparedAlarmsData> comparedData = new List<comparedAlarmsData>();
            for (int i = 1; i < ETS.Count(); i++) 
            {                                                               //Loops through each channel in the ETS
                string channelName = ETS[i][0];                             //Gets the channel name
                comparedAlarmsData comparedRowData = new comparedAlarmsData();
                comparedRowData.Low_Alarm_Current = string.Empty;
                comparedRowData.Low_Shutdown_Current = string.Empty;
                comparedRowData.High_Alarm_Current = string.Empty;
                comparedRowData.High_Shutdown_Current = string.Empty;
                comparedRowData.Low_Reaction_ETS = string.Empty;
                comparedRowData.High_Reaction_ETS = string.Empty;

                comparedRowData.Channel_Name = channelName;
                for (int x = 1; x < ETS[i].Count(); x++)
                {
                    switch (ETS[0][x])                              //Goes through the ETS row getting the relevant values under the relevant headers
                    {
                        case "Low Alarm":
                            comparedRowData.Low_Alarm_ETS = ETS[i][x];
                            break;
                        case "Low Shutdown":
                            comparedRowData.Low_Shutdown_ETS = ETS[i][x];
                            break;
                        case "High Alarm":
                            comparedRowData.High_Alarm_ETS = ETS[i][x];
                            break;
                        case "High Shutdown":
                            comparedRowData.High_Shutdown_ETS = ETS[i][x];
                            break;
                        case "Low Shut Down Reaction":
                            comparedRowData.Low_Reaction_ETS = ETS[i][x];
                            break;
                        case "High Shut Down Reaction":
                            comparedRowData.High_Reaction_ETS = ETS[i][x];
                            break;
                        default:
                            break;
                    }
                }
                List<List<string>> lowAlarms = new List<List<string>>();
                int lowLAIndex = 0;
                int lowLSIndex = 0;
                if (Regex.Match(comparedRowData.Low_Reaction_ETS, @"(?i)(cold run|coldrun)").Success)
                {
                    lowAlarms = currentAlarmsCR;
                    lowLAIndex = LAIndexCR;
                    lowLSIndex = LSIndexCR;
                }
                else
                {
                    lowAlarms = currentAlarms;
                    lowLAIndex = LAIndex;
                    lowLSIndex = LSIndex;
                }
                //lowAlarms = Regex.Match(lowReaction, @"(?i)(cold run|coldrun)").Success ? currentAlarmsCR : currentAlarms;          //If ETS says this channel does cold run on LOW shutdown 
                //int lowLAIndex = Regex.Match(lowReaction, @"(?i)(cold run|coldrun)").Success ? LAIndexCR : LAIndex;                 //then set alarm table for low values as cold run table, otherwise normal table,
                //int lowLSIndex = Regex.Match(lowReaction, @"(?i)(cold run|coldrun)").Success ? LSIndexCR : LSIndex;                 //and indexes for low values as cold run indexes

                List<List<string>> highAlarms = new List<List<string>>();
                int highHAIndex = 0;
                int highHSIndex = 0;
                if (Regex.Match(comparedRowData.High_Reaction_ETS, @"(?i)(cold run|coldrun)").Success)
                {
                    highAlarms = currentAlarmsCR;
                    highHAIndex = HAIndexCR;
                    highHSIndex = HSIndexCR;
                }
                else
                {
                    highAlarms = currentAlarms;
                    highHAIndex = HAIndex;
                    highHSIndex = HSIndex;
                }

                //highAlarms = Regex.Match(highReaction, @"(?i)(cold run|coldrun)").Success ? currentAlarmsCR : currentAlarms;        //IF ETS says this channel does cold run on HIGH shutdown
                //int highHAIndex = Regex.Match(lowReaction, @"(?i)(cold run|coldrun)").Success ? HAIndexCR : HAIndex;                //then set alarm table for high values as cold run table, otherwise normal table, 
                //int highHSIndex = Regex.Match(lowReaction, @"(?i)(cold run|coldrun)").Success ? HSIndexCR : HSIndex;                //and indexes for high values as cold run indexes

                var lowAlarmRow = lowAlarms.Where(x => Regex.Match(channelName, $@"((?i){x[0].Replace(@"\", @"\\")})").Success).FirstOrDefault();        //Finds row in low alarm table set above with ETS channel name
                if (lowAlarmRow != null)
                {
                    comparedRowData.Low_Alarm_Current = lowAlarmRow[lowLAIndex];            //If row exists then save values using the low indexes set above
                    comparedRowData.Low_Shutdown_Current = lowAlarmRow[lowLSIndex];
                }

                var highAlarmRow = highAlarms.Where(x => Regex.Match(channelName, $@"((?i){x[0].Replace(@"\", @"\\")})").Success).FirstOrDefault();      //Finds row in high alarm table set above with ETS channel name
                if (highAlarmRow != null)
                {
                    comparedRowData.High_Alarm_Current = highAlarmRow[highHAIndex];          //If row exists then save values using the high indexes set above
                    comparedRowData.High_Shutdown_Current = highAlarmRow[highHSIndex];
                }
                

                if (lowAlarmRow != null || highAlarmRow != null)
                {
                    tempAlarms.RemoveAll(x => Regex.Match(channelName, $@"((?i){x[0].Replace(@"\", @"\\")})").Success);
                    tempAlarmsCR.RemoveAll(x => Regex.Match(channelName, $@"((?i){x[0].Replace(@"\", @"\\")})").Success);

                    comparedRowData.Low_Reaction_Current = isPuma ? ExcelDataUtils.decodeReaction(lowAlarmRow[LRIndex]) : "CADET";
                    comparedRowData.High_Reaction_Current = isPuma ? ExcelDataUtils.decodeReaction(highAlarmRow[HRIndex]) : "CADET";
                }

                //for (int y = 0; y < lowAlarms.Count(); y++)
                //{
                //    if (Regex.Match(lowAlarms[y][1], $@"((?i){channelName})").Success)
                //    {
                //        for (int z = 0; z < lowAlarms[y].Count(); z++)
                //        {
                //            switch (lowAlarms[0][z])
                //            {
                //                case "Low Alarm":
                //                    comparedRowData.currentLA = lowAlarms[y][z];
                //                    break;
                //                case "Low SD":
                //                    comparedRowData.currentLS = lowAlarms[y][z];
                //                    break;
                //                //case "Hi Alarm":
                //                //    comparedRowData.currentHA = currentAlarms[y][z];
                //                //    break;
                //                //case "Hi SD":
                //                //    comparedRowData.currentHS = currentAlarms[y][z];
                //                //    break;
                //                default:
                //                    break;
                //            }
                //        }
                //    }
                //}

                //for (int y = 0; y < highAlarms.Count(); y++)
                //{
                //    if (Regex.Match(highAlarms[y][1], $@"((?i){channelName})").Success)
                //    {
                //        for (int z = 0; z < highAlarms[y].Count(); z++)
                //        {
                //            switch (highAlarms[0][z])
                //            {
                //                //case "Low Alarm":
                //                //    comparedRowData.currentLA = currentAlarms[y][z];
                //                //    break;
                //                //case "Low SD":
                //                //    comparedRowData.currentLS = currentAlarms[y][z];
                //                //    break;
                //                case "Hi Alarm":
                //                    comparedRowData.currentHA = highAlarms[y][z];
                //                    break;
                //                case "Hi SD":
                //                    comparedRowData.currentHS = highAlarms[y][z];
                //                    break;
                //                default:
                //                    break;
                //            }
                //        }
                //    }
                //}

                comparedRowData.sameLA = (comparedRowData.Low_Alarm_Current == comparedRowData.Low_Alarm_ETS);
                comparedRowData.sameLS = (comparedRowData.Low_Shutdown_Current == comparedRowData.Low_Shutdown_ETS);
                comparedRowData.sameHA = (comparedRowData.High_Alarm_Current == comparedRowData.High_Alarm_ETS);
                comparedRowData.sameHS = (comparedRowData.High_Shutdown_Current == comparedRowData.High_Shutdown_ETS);

                comparedData.Add(comparedRowData);
            }

            List<extraAlarmsData> extraData = new List<extraAlarmsData>();
            foreach (var list in tempAlarms)
            {
                if (list[0] != "")
                {
                    extraAlarmsData extraRowData = new extraAlarmsData
                    {
                        Channel_Name = list[0],
                        Low_Alarm = list[LAIndex],
                        Low_Shutdown = list[LSIndex],
                        High_Alarm = list[HAIndex],
                        High_Shutdown = list[HSIndex]
                    };
                    extraData.Add(extraRowData);
                }
            }
            foreach (var list in tempAlarmsCR)
            {
                var obj = extraData.Where(x => x.Channel_Name == list[0]).FirstOrDefault();
                if(obj != null)
                {
                    obj.Low_Alarm_CR = list[LAIndexCR];
                    obj.Low_Shutdown_CR = list[LSIndexCR];
                    obj.High_Alarm_CR = list[HAIndexCR];
                    obj.High_Shutdown_CR = list[HSIndexCR];
                }
                else
                {
                    if (list[0] != "")
                    {
                        extraAlarmsData extraRowData = new extraAlarmsData
                        {
                            Channel_Name = list[0],
                            Low_Alarm_CR = list[LAIndexCR],
                            Low_Shutdown_CR = list[LSIndexCR],
                            High_Alarm_CR = list[HAIndexCR],
                            High_Shutdown_CR = list[HSIndexCR]
                        };
                        extraData.Add(extraRowData);
                    }
                }
            }
            return (comparedData, extraData);
        }
    }
}
