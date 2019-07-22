using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class AveData
    {
        public int AveDataId { get; set; }
        public int ChannelNameId { get; set; }
        public int AveFileId { get; set; }
        public decimal AveData1 { get; set; }
        public DateTime AveDate { get; set; }
        public TimeSpan AveTime { get; set; }

        public virtual AveFile AveFile { get; set; }
        public virtual ChannelName ChannelName { get; set; }
    }
}
