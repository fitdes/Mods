using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Oil
    {
        public Oil()
        {
            OilMeas = new HashSet<OilMeas>();
        }

        public int OilId { get; set; }
        public int EngId { get; set; }
        public DateTime OilUpdated { get; set; }
        public decimal? OilAdded { get; set; }
        public decimal? OilRemoved { get; set; }
        public int OilTypeId { get; set; }
        public int? EmployeeId { get; set; }
        public int? OilTestNo { get; set; }
        public decimal? OilCellHours { get; set; }
        public int? TestRecordId { get; set; }

        public virtual Employees Employee { get; set; }
        public virtual Eng Eng { get; set; }
        public virtual OilType OilType { get; set; }
        public virtual TestRecord TestRecord { get; set; }
        public virtual ICollection<OilMeas> OilMeas { get; set; }
    }
}
