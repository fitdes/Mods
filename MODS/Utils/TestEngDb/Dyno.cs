using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Dyno
    {
        public int DynoId { get; set; }
        public int DynoTypeId { get; set; }
        public DateTime DynoUpdated { get; set; }
        public int LocationTypeId { get; set; }

        public virtual DynoTypeId DynoType { get; set; }
        public virtual LocationType LocationType { get; set; }
    }
}
