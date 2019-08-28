using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellWorkType
    {
        public CellWorkType()
        {
            CellChangelogV3 = new HashSet<CellChangelogV3>();
        }

        public int CellWorkTypeId { get; set; }
        public string CellWorkType1 { get; set; }

        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
    }
}
