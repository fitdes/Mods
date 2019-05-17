using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TestEngDb
{
    public class SpGetLiveDataChannel
    {
        public string Channel { get; set; }
        public int liveDataID { get; set; }
        public DateTime Time { get; set; }
        public long TestNo { get; set; }
        public long LogNo { get; set; }
        public int locationTypeID { get; set; }
        public double Data { get; set; }
    }
}

