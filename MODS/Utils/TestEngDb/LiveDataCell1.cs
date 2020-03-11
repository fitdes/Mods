using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class LiveDataCell1
    {
        public int LiveDataId { get; set; }
        public DateTime? Time { get; set; }
        public int? TestNo { get; set; }
        public int? LogNo { get; set; }
        public int? EngId { get; set; }
        public int? LiveDataChannelId { get; set; }
        public decimal? ChannelValue { get; set; }
    }
}
