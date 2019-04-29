using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class HeadConfig
    {
        public int HeadConfigId { get; set; }
        public int EngId { get; set; }
        public int? HeadId1 { get; set; }
        public string HeadLoc1 { get; set; }
        public int? HeadId2 { get; set; }
        public string HeadLoc2 { get; set; }
        public int? HeadId3 { get; set; }
        public string HeadLoc3 { get; set; }
        public int? HeadId4 { get; set; }
        public string HeadLoc4 { get; set; }
        public DateTime HeadConfigUpdated { get; set; }

        public virtual Eng Eng { get; set; }
        public virtual Head HeadId1Navigation { get; set; }
        public virtual Head HeadId2Navigation { get; set; }
        public virtual Head HeadId3Navigation { get; set; }
        public virtual Head HeadId4Navigation { get; set; }
    }
}
