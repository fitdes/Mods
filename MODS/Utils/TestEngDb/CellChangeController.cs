using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangeController
    {
        public int CellChangeControllerId { get; set; }
        public int ChannelTypeId { get; set; }
        public int CellChangeId { get; set; }
        public int ChannelNameId { get; set; }

        public virtual CellChange CellChange { get; set; }
        public virtual ChannelName ChannelName { get; set; }
        public virtual ChannelTypeV2 ChannelType { get; set; }
    }
}
