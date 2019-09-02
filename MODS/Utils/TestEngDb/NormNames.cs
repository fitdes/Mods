using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class NormNames
    {
        public NormNames()
        {
            ChannelName = new HashSet<ChannelName>();
        }

        public int NormNameId { get; set; }
        public string NormName { get; set; }

        public virtual ICollection<ChannelName> ChannelName { get; set; }
    }
}
