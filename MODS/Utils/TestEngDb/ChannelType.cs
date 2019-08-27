using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelType
    {
        public ChannelType()
        {
            IoChannels = new HashSet<IoChannels>();
        }

        public int ChannelTypeId { get; set; }
        public string ChannelType1 { get; set; }

        public virtual ICollection<IoChannels> IoChannels { get; set; }
    }
}
