using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class IoChannels
    {
        public int IoChannelsId { get; set; }
        public int IoChannels1 { get; set; }
        public int ChannelTypeId { get; set; }

        public virtual ChannelType ChannelType { get; set; }
    }
}
