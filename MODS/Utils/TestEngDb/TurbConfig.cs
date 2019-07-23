using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class TurbConfig
    {
        public int TurbConfigId { get; set; }
        public int EngId { get; set; }
        public int? TurbId1 { get; set; }
        public string TurbLoc1 { get; set; }
        public int? TurbId2 { get; set; }
        public string TurbLoc2 { get; set; }
        public int? TurbId3 { get; set; }
        public string TurbLoc3 { get; set; }
        public int? TurbId4 { get; set; }
        public string TurbLoc4 { get; set; }
        public DateTime TurbConfigUpdated { get; set; }

        public virtual Eng Eng { get; set; }
        public virtual Turbo TurbId1Navigation { get; set; }
        public virtual Turbo TurbId2Navigation { get; set; }
        public virtual Turbo TurbId3Navigation { get; set; }
        public virtual Turbo TurbId4Navigation { get; set; }
    }
}
