using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.ETSCheckerUtils
{
    public class comparedAlarmsData
    {
        public string Channel_Name { get; set; }
        public string Low_Shutdown_ETS { get; set; }
        public string Low_Shutdown_Current { get; set; }       //Low Shutdown
        public string Low_Alarm_ETS { get; set; }
        public string Low_Alarm_Current { get; set; }       //Low Alarm
        public string Low_Reaction_ETS { get; set; }
        public string Low_Reaction_Current { get; set; }
        public string High_Alarm_ETS { get; set; }
        public string High_Alarm_Current { get; set; }       //High Alarm
        public string High_Shutdown_ETS { get; set; }
        public string High_Shutdown_Current { get; set; }       //High Shutdown
        public string High_Reaction_ETS { get; set; }
        public string High_Reaction_Current { get; set; }
        public bool sameLA { get; set; }
        public bool sameLS { get; set; }
        public bool sameHA { get; set; }
        public bool sameHS { get; set; }
    }

    public class extraAlarmsData
    {
        public string Channel_Name { get; set; }
        public string Low_Shutdown { get; set; } = string.Empty;
        public string Low_Alarm { get; set; } = string.Empty;
        public string High_Alarm { get; set; } = string.Empty;
        public string High_Shutdown { get; set; } = string.Empty;
        public string Low_Shutdown_Cold_Run { get; set; } = string.Empty;
        public string Low_Alarm_Cold_Run { get; set; } = string.Empty;
        public string High_Alarm_Cold_Run { get; set; } = string.Empty;
        public string High_Shutdown_Cold_Run { get; set; } = string.Empty;
        public string Low_Shutdown_Reaction { get; set; }
        public string High_Shutdown_Reaction { get; set; }

    }
}
