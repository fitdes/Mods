using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.ETSCheckerUtils
{
    public class comparedAlarmsData
    {
        public string Channel_Name { get; set; }
        public string Low_Alarm_ETS { get; set; }
        public string Low_Alarm_Current { get; set; }       //Low Alarm
        public string Low_Shutdown_ETS { get; set; }
        public string Low_Shutdown_Current { get; set; }       //Low Shutdown
        public string High_Alarm_ETS { get; set; }
        public string High_Alarm_Current { get; set; }       //High Alarm
        public string High_Shutdown_ETS { get; set; }
        public string High_Shutdown_Current { get; set; }       //High Shutdown
        public bool sameLA { get; set; }
        public bool sameLS { get; set; }
        public bool sameHA { get; set; }
        public bool sameHS { get; set; }
    }
}
