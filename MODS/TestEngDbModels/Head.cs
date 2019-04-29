using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class Head
    {
        public Head()
        {
            HeadConfigHeadId1Navigation = new HashSet<HeadConfig>();
            HeadConfigHeadId2Navigation = new HashSet<HeadConfig>();
            HeadConfigHeadId3Navigation = new HashSet<HeadConfig>();
            HeadConfigHeadId4Navigation = new HashSet<HeadConfig>();
            HeadMeas = new HashSet<HeadMeas>();
        }

        public int HeadId { get; set; }
        public string HeadSn { get; set; }
        public DateTime HeadAdded { get; set; }
        public int? HeadTypeId { get; set; }

        public virtual HeadType HeadType { get; set; }
        public virtual ICollection<HeadConfig> HeadConfigHeadId1Navigation { get; set; }
        public virtual ICollection<HeadConfig> HeadConfigHeadId2Navigation { get; set; }
        public virtual ICollection<HeadConfig> HeadConfigHeadId3Navigation { get; set; }
        public virtual ICollection<HeadConfig> HeadConfigHeadId4Navigation { get; set; }
        public virtual ICollection<HeadMeas> HeadMeas { get; set; }
    }
}
