using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelTypes
    {
        public ChannelTypes()
        {
            ChannelTypeV2 = new HashSet<ChannelTypeV2>();
        }

        public int ChannelTypesId { get; set; }
        public string ChannelTypes1 { get; set; }
        public short? InputOutput { get; set; }

        public virtual ICollection<ChannelTypeV2> ChannelTypeV2 { get; set; }
    }
}
