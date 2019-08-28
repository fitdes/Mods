using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class WorkType
    {
        public WorkType()
        {
            CellChangelog = new HashSet<CellChangelog>();
            CellChangelogV3 = new HashSet<CellChangelogV3>();
            CellItem = new HashSet<CellItem>();
        }

        public int WorkTypeId { get; set; }
        public string WorkType1 { get; set; }

        public virtual ICollection<CellChangelog> CellChangelog { get; set; }
        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
        public virtual ICollection<CellItem> CellItem { get; set; }
    }
}
