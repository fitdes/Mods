using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.TestEngDbModels
{
    public class SpGetLiveDataChannel
    {
        public int liveDataID { get; }
        public DateTime Time { get; }
        public int locationTypeID { get; }
        public long TestNo { get; }
        public long LogNo { get; }
        public decimal Data { get; }
    }
}

