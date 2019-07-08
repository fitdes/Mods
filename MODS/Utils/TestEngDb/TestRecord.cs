using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class TestRecord
    {
        public TestRecord()
        {
            EngHealth = new HashSet<EngHealth>();
            Oil = new HashSet<Oil>();
            OilMeas = new HashSet<OilMeas>();
        }

        public int TestRecordId { get; set; }
        public int EngId { get; set; }
        public string TestTitle { get; set; }
        public int TestNo { get; set; }
        public int WisNo { get; set; }
        public string TestRecordDesc { get; set; }
        public DateTime TestRecordUpdated { get; set; }
        public int EmployeeId { get; set; }
        public decimal CellHours { get; set; }
        public string EmsCalibration { get; set; }

        public virtual Employees Employee { get; set; }
        public virtual Eng Eng { get; set; }
        public virtual ICollection<EngHealth> EngHealth { get; set; }
        public virtual ICollection<Oil> Oil { get; set; }
        public virtual ICollection<OilMeas> OilMeas { get; set; }
    }
}
