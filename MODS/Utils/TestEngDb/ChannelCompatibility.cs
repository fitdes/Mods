using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelCompatibility
    {
        public ChannelCompatibility()
        {
            ChannelTypeV2 = new HashSet<ChannelTypeV2>();
        }

        public int ChannelCompatibilityId { get; set; }
        public short IsPuma { get; set; }
        public short IsCadet { get; set; }
        public short IsDsg { get; set; }

        public virtual ICollection<ChannelTypeV2> ChannelTypeV2 { get; set; }
    }
}
