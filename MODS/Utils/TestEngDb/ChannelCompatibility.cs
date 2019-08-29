using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelCompatibility
    {
        public ChannelCompatibility()
        {
            Channels = new HashSet<Channels>();
        }

        public int ChannelCompatibilityId { get; set; }
        public short IsPuma { get; set; }
        public short IsCadet { get; set; }
        public short IsDsg { get; set; }

        public virtual ICollection<Channels> Channels { get; set; }
    }
}
