using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class OilMeas
    {
        public int OilMeasId { get; set; }
        public int OilId { get; set; }
        public DateTime OilMeasUpdated { get; set; }
        public string OilMeasType { get; set; }
        public int OilMeasNo { get; set; }
        public decimal? OilMeasTimeTaken { get; set; }
        public decimal OilMeasCellHours { get; set; }
        public int OilMeasTestNo { get; set; }
        public int EmployeeId { get; set; }
        public int TestRecordId { get; set; }
        public decimal? Ag { get; set; }
        public decimal? Al { get; set; }
        public decimal? B { get; set; }
        public decimal? Ba { get; set; }
        public decimal? Ca { get; set; }
        public decimal? Cr { get; set; }
        public decimal? Cu { get; set; }
        public decimal? Fe { get; set; }
        public decimal? K { get; set; }
        public decimal? Li { get; set; }
        public decimal? Mg { get; set; }
        public decimal? Mn { get; set; }
        public decimal? Mo { get; set; }
        public decimal? Na { get; set; }
        public decimal? Ni { get; set; }
        public decimal? P { get; set; }
        public decimal? Pb { get; set; }
        public decimal? Sb { get; set; }
        public decimal? Si { get; set; }
        public decimal? Sn { get; set; }
        public decimal? Ti { get; set; }
        public decimal? V { get; set; }
        public decimal? Zn { get; set; }
        public decimal? H { get; set; }
        public decimal? C { get; set; }

        public virtual Employees Employee { get; set; }
        public virtual Oil Oil { get; set; }
        public virtual TestRecord TestRecord { get; set; }
    }
}
