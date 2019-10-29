using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CamConfig
    {
        public int CamConfigId { get; set; }
        public int EngId { get; set; }
        public int? CamId1 { get; set; }
        public string CamLoc1 { get; set; }
        public decimal? Mop1 { get; set; }
        public int? CamId2 { get; set; }
        public string CamLoc2 { get; set; }
        public decimal? Mop2 { get; set; }
        public int? CamId3 { get; set; }
        public string CamLoc3 { get; set; }
        public decimal? Mop3 { get; set; }
        public int? CamId4 { get; set; }
        public string CamLoc4 { get; set; }
        public decimal? Mop4 { get; set; }
        public DateTime CamConfigUpdated { get; set; }

        public virtual Cam CamId1Navigation { get; set; }
        public virtual Cam CamId2Navigation { get; set; }
        public virtual Cam CamId3Navigation { get; set; }
        public virtual Cam CamId4Navigation { get; set; }
        public virtual Eng Eng { get; set; }
    }
}
