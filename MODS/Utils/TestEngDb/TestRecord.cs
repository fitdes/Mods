using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class TestRecord
    {
        public TestRecord()
        {
            EngHealth = new HashSet<EngHealth>();
        }

        public int TestRecordId { get; set; }
        public int EngId { get; set; }
        public int TestNo { get; set; }
        public int WisNo { get; set; }
        public decimal? ProbeTdc { get; set; }
        public string TestRecordDesc { get; set; }
        public DateTime TestRecordUpdate { get; set; }

        public virtual Eng Eng { get; set; }
        public virtual ICollection<EngHealth> EngHealth { get; set; }
    }
}
