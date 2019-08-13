using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangelog
    {
        public int CellChangelogId { get; set; }
        public int LocationTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int WorkTypeId { get; set; }
        public int CellItemId { get; set; }
        public int CellActivityId { get; set; }
        public string Description { get; set; }
        public int? PidId { get; set; }
        public DateTime Time { get; set; }

        public virtual CellActivity CellActivity { get; set; }
        public virtual CellItem CellItem { get; set; }
        public virtual Employees Employee { get; set; }
        public virtual LocationType LocationType { get; set; }
        public virtual Pid Pid { get; set; }
        public virtual WorkType WorkType { get; set; }
    }
}
