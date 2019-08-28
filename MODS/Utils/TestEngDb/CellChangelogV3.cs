using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangelogV3
    {
        public int CellChangelogId { get; set; }
        public int LocationTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int CellWorkTypeId { get; set; }
        public int CellComponentId { get; set; }
        public int CellActivityId { get; set; }
        public string Description { get; set; }
        public int CellChangeId { get; set; }
        public DateTime Time { get; set; }

        public virtual CellActivity CellActivity { get; set; }
        public virtual CellChange CellChange { get; set; }
        public virtual CellComponentId CellComponent { get; set; }
        public virtual CellWorkType CellWorkType { get; set; }
        public virtual WorkType CellWorkTypeNavigation { get; set; }
        public virtual Employees Employee { get; set; }
        public virtual LocationType LocationType { get; set; }
    }
}
