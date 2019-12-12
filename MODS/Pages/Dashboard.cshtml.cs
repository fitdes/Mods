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
            using (TestEngContext context = new TestEngContext())
            {
                List<DashboardCellOverview> resultList = new List<DashboardCellOverview>();

                for (int cellNo = 1; cellNo < 13; cellNo++)
                {
                    DashboardCellOverview cellInfo = new DashboardCellOverview();

                    var qryresult = query(cellNo);
                    //var TorqueTime = query("Eng_TorqueObs", cellNo);
                    //var clttempTime = query("Eng_CltOutTemp", cellNo);

                    cellInfo.lastUpdated = qryresult.lastUpdated;
                    cellInfo.Speed = qryresult.SpeedValue;
                    cellInfo.Torque = qryresult.TorqueValue;
                    cellInfo.cltTemp = qryresult.TempValue;
                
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
                    resultList.Add(cellInfo);
                }
                return new JsonResult(JsonConvert.SerializeObject( resultList ));
            }

        }

        private ValueTimePair query (int cell)
        {
            using (TestEngContext context = new TestEngContext())
            {
                //ValueTimePair result = new ValueTimePair();
                if (cell != 6)
                {
                    //int channelId = context.LiveDataChannelNames
                    //    .Where(x => x.LiveDataChannelName == channel)   //7, 8 and 24
                    //    .Select(x => x.LiveDataChannelId)
                    //    .FirstOrDefault();

                    //var result = context.LiveData1
                    //.Where(x => x.LiveDataChannelId == channelId && x.LocationTypeId == cell)
                    //.Select(x => new List<dynamic>
                    //{
                    //    x.ChannelValue,
                    //    x.Time
                    //})
                    //.OrderByDescending(x => x[1]).FirstOrDefault();

                    var result = context.LiveData1
                    .Where(x => x.LiveDataChannelId == 7 && x.LocationTypeId == cell)
                    .OrderByDescending(a => a.LiveDataId)
                    .Select(x => new ValueTimePair
                    {
                        SpeedValue = Convert.ToDecimal(x.ChannelValue),
                        TorqueValue = Convert.ToDecimal(x.ChannelValue),
                        TempValue = Convert.ToDecimal(x.ChannelValue),
                        lastUpdated = Convert.ToDateTime(x.Time)
                    })
                    .FirstOrDefault();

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
                    //    .Where(x => x.LiveDataChannelId == channelId && x.LocationTypeId == cell && x.Time == context.LiveData1.Where(z => z.LocationTypeId == cell).Max(y => y.Time))
                    //    .Select(x => new List<dynamic>
                    //    {
                    //        x.ChannelValue,
                    //        x.Time
                    //    }).FirstOrDefault();
                }
                return new ValueTimePair();
            }
        }

        //public JsonResult OnPostReadLogFiles()
        //{
            
        //}
    }
}