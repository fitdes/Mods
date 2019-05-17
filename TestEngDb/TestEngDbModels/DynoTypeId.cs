using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class DynoTypeId
    {
        public DynoTypeId()
        {
            Dyno = new HashSet<Dyno>();
        }

        public int DynoTypeId1 { get; set; }
        public string DynoSn { get; set; }
        public string DynoManufacturer { get; set; }
        public string DynoModel { get; set; }
        public string DynoType { get; set; }
        public int DynoMaxPower { get; set; }
        public int DynoMaxPowerSpeed { get; set; }
        public int DynoMaxSpeed { get; set; }

        public virtual ICollection<Dyno> Dyno { get; set; }
    }
}
