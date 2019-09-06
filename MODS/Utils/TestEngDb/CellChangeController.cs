using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangeController
    {
        public CellChangeController()
        {
            CellChange = new HashSet<CellChange>();
        }

        public int CellChangeControllerId { get; set; }
        public int ChannelsId { get; set; }
        public int CellChangeId { get; set; }

        public virtual Channels Channels { get; set; }
        public virtual ICollection<CellChange> CellChange { get; set; }
    }
}
