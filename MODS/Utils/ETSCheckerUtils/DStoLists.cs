using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Text.RegularExpressions;

namespace MODS.Utils.ETSCheckerUtils
{
    public class DStoLists
    {
        public static List<string> readTimeline(DataSet ds)
        {
            DataTable dt = ExcelDataUtils.getSheetDT("Active Engines", ds);

            List<List<string>> timeline = new List<List<string>>();
            foreach (DataRow dr in dt.Rows)
            {
                List<object> objList = dr.ItemArray.ToList();
                List<string> strList = objList.Select(a => a.ToString()).ToList();
                timeline.Add(strList);
            }
            List<string> ETSlocs = new List<string>();
            for (int i = 0; i < timeline[0].Count(); i++)
            {
                string header = timeline[1][i].ToString();
                if (header == "ETS Path")
                {
                    for (int x = 2; x < 14; x++)
                    {
                        ETSlocs.Add(timeline[x][i]);
                    }
                    break;
                }
            }
            return ETSlocs;
        }

        public static List<List<string>> readETS(DataSet ds)
        {
            DataTable dt = ExcelDataUtils.getSheetDT("5. Test Channels Selected", ds);
            if (dt.TableName != "5. Test Channels Selected")
            {
                return new List<List<string>>();
            }

            List<List<string>> ets = new List<List<string>>();
            foreach (DataRow dr in dt.Rows)
            {
                List<object> objList = dr.ItemArray.ToList();
                List<string> strList = objList.Select(a => a.ToString()).ToList();
                ets.Add(strList);
            }

            List<string> usefulColumnNames = new List<string>()
            {
                "Channel Name",
                "Low Alarm",
                "Low Shutdown",
                "Low Shut Down Reaction",
                "High Alarm",
                "High Shutdown",
                "High Shut Down Reaction"
            };

            for (int i = 0; i < ets[0].Count(); i++)
            {
                string header = ets[0][i].ToString();
                if (usefulColumnNames.Contains(header))
                {

                }
                else
                {
                    for (int x = 0; x < ets.Count(); x++)
                    {
                        ets[x].RemoveAt(i);
                    }
                    i = i - 1;
                }
            }
            ets = ExcelDataUtils.deleteEmptyRows(ets, new List<int> { 1, 2, 4, 5 });
            return ets;
        }

        public static (List<List<string>>, List<List<string>>) readCurrentAlarms(DataTable dt, string cellLoc, bool isPuma)
        {
            if (dt.Rows.Count == 0)
            {
                return (new List<List<string>>(), new List<List<string>>());
            }

            List<List<string>> tempcurrentAlarms = new List<List<string>>();
            List<List<string>> currentAlarms = new List<List<string>>();
            List<List<string>> currentAlarmsCR = new List<List<string>>();
            foreach (DataRow dr in dt.Rows)
            {
                List<object> objList = dr.ItemArray.ToList();
                List<string> strList = objList.Select(x => x.ToString()).ToList();
                tempcurrentAlarms.Add(strList);
            }

            int a = 0;
            for (int i = 0; i < tempcurrentAlarms[0].Count(); i++)
            {
                if (tempcurrentAlarms[0][i] == "Ch No.")
                {
                    if (a == 0)
                    {
                        for (int x = 0; x < tempcurrentAlarms.Count(); x++)
                        {
                            currentAlarms.Add(tempcurrentAlarms[x].GetRange(i+1, 7));
                        }
                        a = 1;
                    }
                    else
                    {
                        for (int x = 0; x < tempcurrentAlarms.Count(); x++)
                        {
                            currentAlarmsCR.Add(tempcurrentAlarms[x].GetRange(i+1, 7));
                        }
                    }
                }
            }
            if (currentAlarms.Count() == 0)
            {
                currentAlarms = tempcurrentAlarms;
            }
            List<int> dataCols = new List<int>();
            if (isPuma)
            {
                dataCols.AddRange(new List<int> { 4, 5, 6, 7});
            }
            else
            {
                dataCols.AddRange(new List<int> { 2, 3, 4, 5 });
            }
            currentAlarms = ExcelDataUtils.deleteEmptyRows(currentAlarms, dataCols);
            currentAlarms = ExcelDataUtils.deleteEmptyRows(currentAlarms, new List<int> { 0 });
            currentAlarmsCR = ExcelDataUtils.deleteEmptyRows(currentAlarmsCR, dataCols);
            currentAlarmsCR = ExcelDataUtils.deleteEmptyRows(currentAlarmsCR, new List<int> { 0 });
            return (currentAlarms, currentAlarmsCR);
        }
    }
}
