using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class TankType
    {
        public TankType()
        {
            FuelTankLevels = new HashSet<FuelTankLevels>();
            FuelType = new HashSet<FuelType>();
            Tank = new HashSet<Tank>();
            TankMeas = new HashSet<TankMeas>();
        }

        public int TankTypeId { get; set; }
        public string TankType1 { get; set; }

        public virtual ICollection<FuelTankLevels> FuelTankLevels { get; set; }
        public virtual ICollection<FuelType> FuelType { get; set; }
        public virtual ICollection<Tank> Tank { get; set; }
        public virtual ICollection<TankMeas> TankMeas { get; set; }
    }
}
