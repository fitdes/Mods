using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelName
    {
        public ChannelName()
        {
            AveData = new HashSet<AveData>();
            CellChangeController = new HashSet<CellChangeController>();
        }

        public int ChannelNameId { get; set; }
        public string ChannelName1 { get; set; }
        public bool NormName { get; set; }
        public DateTime? ChannelNameUpdated { get; set; }

        public virtual ICollection<AveData> AveData { get; set; }
        public virtual ICollection<CellChangeController> CellChangeController { get; set; }
    }
}
