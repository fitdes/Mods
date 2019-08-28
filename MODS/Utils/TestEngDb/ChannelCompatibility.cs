using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelCompatibility
    {
        public ChannelCompatibility()
        {
            ChannelDescription = new HashSet<ChannelDescription>();
        }

        public int ChannelCompatibilityId { get; set; }
        public short IsPuma { get; set; }
        public short IsCadet { get; set; }
        public short IsDsg { get; set; }

        public virtual ICollection<ChannelDescription> ChannelDescription { get; set; }
    }
}
