using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class NormNames
    {
        public NormNames()
        {
            CellChangeChannels = new HashSet<CellChangeChannels>();
        }

        public int NormNameId { get; set; }
        public string NormName { get; set; }
        public DateTime? Updated { get; set; }

        public virtual ICollection<CellChangeChannels> CellChangeChannels { get; set; }
    }
}
