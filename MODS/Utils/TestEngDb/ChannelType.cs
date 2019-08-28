using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelType
    {
        public ChannelType()
        {
            CellChangeController = new HashSet<CellChangeController>();
        }

        public int ChannelTypeId { get; set; }
        public string ChannelType1 { get; set; }
        public int ChannelNumber { get; set; }
        public int ChannelTypesId { get; set; }
        public int ChannelCompatibilityId { get; set; }

        public virtual ChannelCompatibility ChannelCompatibility { get; set; }
        public virtual ChannelTypes ChannelTypes { get; set; }
        public virtual ICollection<CellChangeController> CellChangeController { get; set; }
    }
}
