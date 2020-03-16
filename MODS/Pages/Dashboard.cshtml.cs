using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.TestEngDb;
using MODS.Pages.Services.Charting;
using Newtonsoft.Json;




namespace MODS.Pages
{
    public class DashboardModel : PageModel
    {
        public JsonResult OnPostGetCellData()
        {
            List<DashboardCellOverview> resultList = new List<DashboardCellOverview>();
            using (TestEngContext context = new TestEngContext())
            {
                for (int cellNo = 1; cellNo < 13; cellNo++)
                {
                    DashboardCellOverview cellInfo = new DashboardCellOverview();
                    if (new int[] {1,2,3,4,5,7,8,9,10,11,12}.Contains(cellNo))
                    {
                        var lastDate = context.LiveData1
                                .Where(x => x.LocationTypeId == cellNo)
                                //.Where(x => context.LiveData1.OrderByDescending(y => y.LiveDataId).Select(y => y.Time).Contains(x.Time))
                                .OrderByDescending(x => x.LiveDataId)
                                .Select(x => x.Time)
                                .FirstOrDefault();

                        DateTime LDate = Convert.ToDateTime(lastDate);

                        var Speed = query("Eng_Speed", cellNo, context, LDate);
                        var Torque = query("Eng_TorqueObs", cellNo, context, LDate);
                        var clttemp = query("Eng_CltOutTemp", cellNo, context, LDate);

                        cellInfo.lastUpdated = LDate;
                        cellInfo.Speed = Speed;
                        cellInfo.Torque = Torque;
                        cellInfo.cltTemp = clttemp;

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

        private decimal query(string channel, int cell, TestEngContext context, DateTime thisDate)
        {
            int channelId = context.LiveDataChannelNames
                .Where(x => x.LiveDataChannelName == channel)   //7, 8 and 24
                .Select(x => x.LiveDataChannelId)
                .FirstOrDefault();

            var result = context.LiveData1
            .Where(x => x.LiveDataChannelId == channelId && x.LocationTypeId == cell && x.Time == thisDate)
            .Select(x => x.ChannelValue).FirstOrDefault();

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

            return Convert.ToDecimal(result);
        }

        public JsonResult OnPostGetServiceStatus()
        {
            using (TestEngContext context = new TestEngContext())
            {
                var result = context.Services.Select(a => a).ToList();
                return new JsonResult(JsonConvert.SerializeObject(result));
            }
        }
    }
}