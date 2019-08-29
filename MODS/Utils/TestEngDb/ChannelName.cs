using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ChannelName
    {
        public ChannelName()
        {
            AveData = new HashSet<AveData>();
            Channels = new HashSet<Channels>();
        }

        public int ChannelNameId { get; set; }
        public string ChannelName1 { get; set; }
        public bool NormName { get; set; }
        public DateTime? ChannelNameUpdated { get; set; }

        public virtual ICollection<AveData> AveData { get; set; }
        public virtual ICollection<Channels> Channels { get; set; }
    }
}
