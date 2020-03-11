using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class FuelTankChannels
    {
        public FuelTankChannels()
        {
            FuelTankLevels = new HashSet<FuelTankLevels>();
        }

        public int FuelTankChannelsId { get; set; }
        public string FuelTankChannelsName { get; set; }

        public virtual ICollection<FuelTankLevels> FuelTankLevels { get; set; }
    }
}
