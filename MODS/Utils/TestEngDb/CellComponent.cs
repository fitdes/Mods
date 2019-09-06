using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellComponent
    {
        public CellComponent()
        {
            CellChangelogV3 = new HashSet<CellChangelogV3>();
        }

        public int CellComponentId { get; set; }
        public string CellComponent1 { get; set; }
        public int CellWorkTypeId { get; set; }

        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
    }
}
