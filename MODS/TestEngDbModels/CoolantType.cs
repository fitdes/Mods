using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class CoolantType
    {
        public CoolantType()
        {
            Coolant = new HashSet<Coolant>();
        }

        public int CoolantTypeId { get; set; }
        public string CoolantType1 { get; set; }
        public string CoolantRatio { get; set; }
        public string ProductCode { get; set; }

        public virtual ICollection<Coolant> Coolant { get; set; }
    }
}
