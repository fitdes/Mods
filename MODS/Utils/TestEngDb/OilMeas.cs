using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class OilMeas
    {
        public OilMeas()
        {
            OilSample = new HashSet<OilSample>();
        }

        public int OilMeasId { get; set; }
        public int OilId { get; set; }
        public DateTime OilSampleTaken { get; set; }
        public string OilMeasType { get; set; }
        public string OilBottleCode { get; set; }
        public DateTime? OilSampleAnalysed { get; set; }
        public decimal OilMeasCellHours { get; set; }
        public int OilMeasTestNo { get; set; }
        public int EmployeeId { get; set; }
        public int TestRecordId { get; set; }

        public virtual Oil Oil { get; set; }
        public virtual TestRecord TestRecord { get; set; }
        public virtual ICollection<OilSample> OilSample { get; set; }
    }
}
