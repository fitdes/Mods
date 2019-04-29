using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class TankType
    {
        public TankType()
        {
            Tank = new HashSet<Tank>();
            TankMeas = new HashSet<TankMeas>();
        }

        public int TankTypeId { get; set; }
        public string TankType1 { get; set; }

        public virtual ICollection<Tank> Tank { get; set; }
        public virtual ICollection<TankMeas> TankMeas { get; set; }
    }
}
