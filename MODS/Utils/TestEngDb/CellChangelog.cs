using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangelog
    {
        public int CellChangelogId { get; set; }
        public int? LocationTypeId { get; set; }
        public int? EmployeeId { get; set; }
        public int? CellWorkTypeId { get; set; }
        public int? CellComponentId { get; set; }
        public int? CellActivityId { get; set; }
        public string Description { get; set; }
        public int? CellChangePidid { get; set; }
        public int? CellChangeChannelsId { get; set; }
        public DateTime? Time { get; set; }

        public virtual CellActivity CellActivity { get; set; }
        public virtual Pid CellChangePid { get; set; }
        public virtual CellItem CellComponent { get; set; }
        public virtual WorkType CellWorkType { get; set; }
        public virtual Employees Employee { get; set; }
        public virtual LocationType LocationType { get; set; }
    }
}
