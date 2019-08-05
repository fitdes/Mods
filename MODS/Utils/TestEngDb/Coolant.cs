using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Coolant
    {
        public int CoolantId { get; set; }
        public int EngId { get; set; }
        public decimal? CoolantQuantity { get; set; }
        public int CoolantTypeId { get; set; }
        public DateTime CoolantUpdated { get; set; }

        public virtual CoolantType CoolantType { get; set; }
        public virtual Eng Eng { get; set; }
    }
}
