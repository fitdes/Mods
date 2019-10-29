using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class LiveData1
    {
        public int LiveDataId { get; set; }
        public DateTime? Time { get; set; }
        public int? LocationTypeId { get; set; }
        public int? TestNo { get; set; }
        public int? LogNo { get; set; }
        public int? LiveDataChannelId { get; set; }
        public decimal? ChannelValue { get; set; }

        public virtual LiveDataChannelNames LiveDataChannel { get; set; }
        public virtual LocationType LocationType { get; set; }
    }
}
