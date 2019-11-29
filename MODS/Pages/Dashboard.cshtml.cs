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

        public JsonResult OnPostGetSpeeds()
        {
            using (TestEngContext context = new TestEngContext())
            {
                int engspeedchannelID = context.LiveDataChannelNames
                    .Where(x => x.LiveDataChannelName == "Eng_Speed")
                    .Select(x => x.LiveDataChannelId)
                    .FirstOrDefault();
                int engtorquechannelID = context.LiveDataChannelNames
                    .Where(x => x.LiveDataChannelName == "Eng_TorqueObs")
                    .Select(x => x.LiveDataChannelId)
                    .FirstOrDefault();
                int coolantchannelID = context.LiveDataChannelNames
                    .Where(x => x.LiveDataChannelName == "Eng_CltOutTemp")
                    .Select(x => x.LiveDataChannelId)
                    .FirstOrDefault();

                var SpeedTimeList = context.LiveData1
                    .Where(x => x.LiveDataChannelId == engspeedchannelID)
                    .GroupBy(x => x.LocationTypeId)
                    .Select(x => x.OrderByDescending(y => y.Time).FirstOrDefault())
                    .Select(x => new
                    {
                        x.ChannelValue,
                        x.Time
                    })
                    .ToList();

                var torqueTimeList = context.LiveData1
                    .Where(x => x.LiveDataChannelId == engtorquechannelID)
                    .GroupBy(x => x.LocationTypeId)
                    .Select(x => x.OrderByDescending(y => y.Time).FirstOrDefault())
                    .Select(x => new
                    {
                        x.ChannelValue,
                        x.Time
                    })
                    .ToList();

                var clttempTimeList = context.LiveData1
                    .Where(x => x.LiveDataChannelId == coolantchannelID)
                    .GroupBy(x => x.LocationTypeId)
                    .Select(x => x.OrderByDescending(y => y.Time).FirstOrDefault())
                    .Select(x => new
                    {
                        x.ChannelValue,
                        x.Time
                    })
                    .ToList();
                return new JsonResult(JsonConvert.SerializeObject(new List<object> { SpeedTimeList, torqueTimeList, clttempTimeList }));
            }

        }
    }
}