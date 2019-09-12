using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangelogV3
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
        public virtual CellChangeChannels CellChangeChannels { get; set; }
        public virtual CellChangePid CellChangePid { get; set; }
        public virtual CellComponent CellComponent { get; set; }
        public virtual CellWorkType CellWorkType { get; set; }
        public virtual WorkType CellWorkTypeNavigation { get; set; }
        public virtual Employees Employee { get; set; }
        public virtual LocationType LocationType { get; set; }
    }
}
