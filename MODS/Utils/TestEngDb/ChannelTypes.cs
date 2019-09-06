using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelTypes
    {
        public ChannelTypes()
        {
            CellChangeChannels = new HashSet<CellChangeChannels>();
        }

        public int ChannelTypesId { get; set; }
        public string ChannelTypes1 { get; set; }
        public short? InputOutput { get; set; }

        public virtual ICollection<CellChangeChannels> CellChangeChannels { get; set; }
    }
}
