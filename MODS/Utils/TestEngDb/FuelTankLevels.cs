using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class FuelTankLevels
    {
        public int FuelTankLevelsId { get; set; }
        public int? TankTypeId { get; set; }
        public DateTime? FuelTankDate { get; set; }
        public int? FuelTankChannelsId { get; set; }
        public decimal? FuelTankValue { get; set; }

        public virtual FuelTankChannels FuelTankChannels { get; set; }
        public virtual TankType TankType { get; set; }
    }
}
