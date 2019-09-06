using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelName
    {
        public ChannelName()
        {
            CellChangeChannels = new HashSet<CellChangeChannels>();
        }

        public int ChannelNameId { get; set; }
        public string ChannelName1 { get; set; }
        public int? NormNameId { get; set; }
        public DateTime ChannelNameUpdated { get; set; }

        public virtual NormNames NormName { get; set; }
        public virtual ICollection<CellChangeChannels> CellChangeChannels { get; set; }
    }
}
