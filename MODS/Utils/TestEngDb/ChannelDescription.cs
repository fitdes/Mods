using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelDescription
    {
        public ChannelDescription()
        {
            CellChangeController = new HashSet<CellChangeController>();
        }

        public int ChannelDescriptionId { get; set; }
        public int ChannelNumber { get; set; }
        public int ChannelTypesId { get; set; }
        public int ChannelCompatibilityId { get; set; }

        public virtual ChannelCompatibility ChannelCompatibility { get; set; }
        public virtual ChannelTypes ChannelTypes { get; set; }
        public virtual ICollection<CellChangeController> CellChangeController { get; set; }
    }
}
