using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangeChannels
    {
        public CellChangeChannels()
        {
            CellChangelogV3 = new HashSet<CellChangelogV3>();
        }

        public int CellChangeChannelsId { get; set; }
        public int? ChannelNumber { get; set; }
        public int? ChannelTypesId { get; set; }
        public int? ChannelCompatibilityId { get; set; }
        public int? ChannelNameId { get; set; }
        public int? NormNameId { get; set; }
        public DateTime? Updated { get; set; }

        public virtual ChannelCompatibility ChannelCompatibility { get; set; }
        public virtual ChannelNames ChannelName { get; set; }
        public virtual ChannelTypes ChannelTypes { get; set; }
        public virtual NormNames NormName { get; set; }
        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
    }
}
