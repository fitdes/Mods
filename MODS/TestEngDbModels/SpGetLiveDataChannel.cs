using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.TestEngDbModels
{
    public class SpGetLiveDataChannel
    {
        public int liveDataID { get; set; }
        public string Channel { get; set; }
        public DateTime Time { get; set; }
        public int locationTypeID { get; set; }
        public long TestNo { get; set; }
        public long LogNo { get; set; }
        public decimal Data { get; set; }
    }
}

