using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellActivity
    {
        public CellActivity()
        {
            CellChangelog = new HashSet<CellChangelog>();
            CellChangelogV3 = new HashSet<CellChangelogV3>();
        }

        public int CellActivityId { get; set; }
        public string CellActivity1 { get; set; }

        public virtual ICollection<CellChangelog> CellChangelog { get; set; }
        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
    }
}
