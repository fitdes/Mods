using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.ETSCheckerUtils
{
    public class comparedAlarmsData
    {
        public string channelname { get; set; }
        public string currentLA { get; set; }       //Low Alarm
        public string currentLS { get; set; }       //Low Shutdown
        public string currentHA { get; set; }       //High Alarm
        public string currentHS { get; set; }       //High Shutdown
        public string ETSLA { get; set; }
        public string ETSLS { get; set; }
        public string ETSHA { get; set; }
        public string ETSHS { get; set; }
        public bool sameLA { get; set; }
        public bool sameLS { get; set; }
        public bool sameHA { get; set; }
        public bool sameHS { get; set; }
    }
}
