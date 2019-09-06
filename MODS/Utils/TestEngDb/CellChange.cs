using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChange
    {
        public int CellChangelogId { get; set; }
        public int? CellChangePidid { get; set; }
        public int CellChangeControllerId { get; set; }

        public virtual CellChangeController CellChangeController { get; set; }
        public virtual CellChangePid CellChangePid { get; set; }
        public virtual CellChangelogV3 CellChangelog { get; set; }
    }
}
