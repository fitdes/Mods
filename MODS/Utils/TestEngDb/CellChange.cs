using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChange
    {
        public CellChange()
        {
            CellChangeController = new HashSet<CellChangeController>();
            CellChangePid = new HashSet<CellChangePid>();
            CellChangelogV3 = new HashSet<CellChangelogV3>();
        }

        public int CellChangeId { get; set; }
        public int CellChangeTypeId { get; set; }

        public virtual CellChangeType CellChangeType { get; set; }
        public virtual ICollection<CellChangeController> CellChangeController { get; set; }
        public virtual ICollection<CellChangePid> CellChangePid { get; set; }
        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
    }
}
