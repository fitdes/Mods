using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelTypes
    {
        public ChannelTypes()
        {
            ChannelDescription = new HashSet<ChannelDescription>();
        }

        public int ChannelTypesId { get; set; }
        public string ChannelTypes1 { get; set; }
        public short? InputOutput { get; set; }

        public virtual ICollection<ChannelDescription> ChannelDescription { get; set; }
    }
}
