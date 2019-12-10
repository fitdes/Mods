using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using MODS.Pages.Services.Charting;
using Newtonsoft.Json;




namespace MODS.Pages
{
    public class DashboardModel : PageModel
    {

        public JsonResult OnPostGetSpeedNow(int cell)
        {
            using (TestEngContext context = new TestEngContext())
            {
                DateTime now = DateTime.Now.AddMinutes(-1).AddSeconds(-DateTime.Now.Second);

                int engspeedchannelID = context.LiveDataChannelNames
                    .Where(x => x.LiveDataChannelName == "Eng_Speed")
                    .Select(x => x.LiveDataChannelId)
                    .FirstOrDefault();

                var SpeedTimeList = context.LiveData1
                    .Where(x => x.LocationTypeId == cell && x.LiveDataChannelId == engspeedchannelID)
                    .OrderByDescending(x => x.Time)
                    .Select(x=> new {
                        speed = x.ChannelValue,
                        x.Time
                    })
                    .FirstOrDefault();
                return new JsonResult(SpeedTimeList);
            }
            
        }

        public JsonResult OnPostGetData()
        {
            List<DashboardCellOverview> resultList = new List<DashboardCellOverview>();
            using (TestEngContext context = new TestEngContext())
            {
                for (int cellNo = 1; cellNo < 13; cellNo++)
                {
                    DashboardCellOverview cellInfo = new DashboardCellOverview();
                    if (new int[] {1,2,3,4,5,7,8,9,10,12}.Contains(cellNo))
                    {
                        var lastDate = context.LiveData1
                                .Where(x => x.LocationTypeId == cellNo && x.LiveDataChannelId == 7)
                                .OrderByDescending(x => x.LiveDataId)
                                .Select(x => x.Time)
                                .FirstOrDefault();

                        DateTime LDate = Convert.ToDateTime(lastDate);

                        var SpeedTime = query("Eng_Speed", cellNo, context, LDate);
                        var TorqueTime = query("Eng_TorqueObs", cellNo, context, LDate);
                        var clttempTime = query("Eng_CltOutTemp", cellNo, context, LDate);

                        cellInfo.lastUpdated = SpeedTime.lastUpdated;
                        cellInfo.Speed = SpeedTime.Value;
                        cellInfo.Torque = TorqueTime.Value;
                        cellInfo.cltTemp = clttempTime.Value;

                        var engqry = context.Eng
                            .Where(x => x.LocationTypeId == cellNo)
                            .Select(x => new
                            {
                                x.ProjectId,
                                x.EngNumb,
                                x.EngUpdated
                            }).LastOrDefault();

                        string projectqry = "UNKNOWN";

                        if (engqry != null)
                        {
                            projectqry = context.Project
                                .Where(x => x.ProjectId == engqry.ProjectId)
                                .Select(x => x.ProjectCode)
                                .FirstOrDefault();
                        }

                        string engNo = (engqry == null) ? "UNKNOWN" : engqry.EngNumb;

                        cellInfo.engNo = engNo;
                        cellInfo.Project = projectqry;
                    }
                    resultList.Add(cellInfo);
                }
            }
            return new JsonResult(JsonConvert.SerializeObject(resultList));
        }

        private ValueTimePair query(string channel, int cell, TestEngContext context, DateTime thisDate)
        {
            int channelId = context.LiveDataChannelNames
                .Where(x => x.LiveDataChannelName == channel)   //7, 8 and 24
                .Select(x => x.LiveDataChannelId)
                .FirstOrDefault();

            var result = context.LiveData1
            .Where(x => x.LiveDataChannelId == channelId && x.LocationTypeId == cell && x.Time == thisDate)
            .Select(x => new ValueTimePair
            {
                Value = Convert.ToDecimal(x.ChannelValue),
                lastUpdated = Convert.ToDateTime(x.Time)
            })
            .FirstOrDefault();

            //var result = context.LiveData1
            //.Where(x => x.LiveDataChannelId == channelId && x.LocationTypeId == cell)
            //.Select(x => new List<dynamic>
            //{
            //    x.ChannelValue,
            //    x.Time
            //})
            //.OrderByDescending(x => x[1]).FirstOrDefault();

            //var result = context.LiveData1
            //.Where(x => x.LiveDataId == context.LiveData1.Where(b => b.LiveDataChannelId == 7 && b.LocationTypeId == cell).Max(a => a.LiveDataId))
            ////.OrderByDescending(a => a.LiveDataId)
            //.Select(x => new ValueTimePair
            //{
            //    SpeedValue = Convert.ToDecimal(x.ChannelValue),
            //    TorqueValue = Convert.ToDecimal(x.ChannelValue),
            //    TempValue = Convert.ToDecimal(x.ChannelValue),
            //    lastUpdated = Convert.ToDateTime(x.Time)
            //})
            //.FirstOrDefault();

            //var result = from a in context.LiveData1
            //             where a.LiveDataChannelId == 7 || a.LiveDataChannelId == 8 || a.LiveDataChannelId == 24
            //             group a by a.LiveDataChannelId into grp
            //             select grp.OrderByDescending(a => a.LiveDataId).FirstOrDefault();

            //var result = context.LiveData1
            //             .Where(a =>  a.LiveDataChannelId == 7 || a.LiveDataChannelId == 8 || a.LiveDataChannelId == 24)
            //             .GroupBy(b =>  b.LocationTypeId)
            //             .Select(c => c.OrderByDescending(d => d.LiveDataId).FirstOrDefault())
            //             .ToList();

            //var result = context.LiveData1
            //    .Where(x => x.LiveDataId == context.LiveData1.Where(b => b.LiveDataChannelId == channelId && b.LocationTypeId == cell).Max(a => a.LiveDataId))
            //    .Select(x => new ValueTimePair 
            //    {
            //        SpeedValue = Convert.ToDecimal(x.ChannelValue),
            //        lastUpdated = Convert.ToDateTime(x.Time)
            //    }).FirstOrDefault();

            return result;
        }

        //public JsonResult OnPostReadLogFiles()
        //{
            
        //}
    }
}