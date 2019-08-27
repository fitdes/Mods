using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangeType
    {
        public CellChangeType()
        {
            CellChange = new HashSet<CellChange>();
        }

        public int CellChangeTypeId { get; set; }
        public string CellChangeType1 { get; set; }

        public virtual ICollection<CellChange> CellChange { get; set; }
    }
}
