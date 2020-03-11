using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class WisVariation
    {
        public int WisVariationId { get; set; }
        public int ChannelNameId { get; set; }
        public int WisId { get; set; }
        public decimal ChannelValue { get; set; }
        public int ChannelGlobalLocal { get; set; }
    }
}
