using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class OilSampleBottles
    {
        public OilSampleBottles()
        {
            OilSample = new HashSet<OilSample>();
        }

        public int BottlesId { get; set; }
        public string BottlesCode { get; set; }
        public DateTime? ScanDateTime { get; set; }
        public DateTime? TestDateTime { get; set; }

        public virtual ICollection<OilSample> OilSample { get; set; }
    }
}
