using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class Tank
    {
        public int TankId { get; set; }
        public int LocationTypeId { get; set; }
        public DateTime FuelUpdated { get; set; }
        public int? TankTypeId { get; set; }

        public virtual LocationType LocationType { get; set; }
        public virtual TankType TankType { get; set; }
    }
}
