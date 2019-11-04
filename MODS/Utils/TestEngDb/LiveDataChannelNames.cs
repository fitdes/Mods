using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class LiveDataChannelNames
    {
        public LiveDataChannelNames()
        {
            LiveData1 = new HashSet<LiveData1>();
        }

        public int LiveDataChannelId { get; set; }
        public string LiveDataChannelName { get; set; }

        public virtual ICollection<LiveData1> LiveData1 { get; set; }
    }
}
