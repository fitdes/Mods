using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelNames
    {
        public ChannelNames()
        {
            CellChangeChannels = new HashSet<CellChangeChannels>();
        }

        public int ChannelNameId { get; set; }
        public string ChannelName { get; set; }
        public DateTime Updated { get; set; }

        public virtual ICollection<CellChangeChannels> CellChangeChannels { get; set; }
    }
}
