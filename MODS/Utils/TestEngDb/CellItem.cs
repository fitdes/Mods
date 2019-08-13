using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellItem
    {
        public CellItem()
        {
            CellChangelog = new HashSet<CellChangelog>();
        }

        public int CellItemId { get; set; }
        public string CellItem1 { get; set; }
        public int WorkTypeId { get; set; }

        public virtual WorkType WorkType { get; set; }
        public virtual ICollection<CellChangelog> CellChangelog { get; set; }
    }
}
