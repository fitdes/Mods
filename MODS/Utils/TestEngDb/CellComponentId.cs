using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellComponentId
    {
        public CellComponentId()
        {
            CellChangelogV3 = new HashSet<CellChangelogV3>();
        }

        public int CellComponentId1 { get; set; }
        public string CellComponent { get; set; }
        public int CellWorkTypeId { get; set; }

        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
    }
}
