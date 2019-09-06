using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CellChangePid
    {
        public CellChangePid()
        {
            CellChange = new HashSet<CellChange>();
        }

        public int CellChangePidid { get; set; }
        public decimal Proportional { get; set; }
        public decimal Integral { get; set; }
        public decimal Derivative { get; set; }
        public decimal? DerivativeT { get; set; }
        public decimal? XMin1 { get; set; }
        public decimal? XMax1 { get; set; }
        public decimal? YMin1 { get; set; }
        public decimal? YMax1 { get; set; }
        public decimal? XMin2 { get; set; }
        public decimal? XMax2 { get; set; }
        public decimal? YMin2 { get; set; }
        public decimal? YMax2 { get; set; }
        public int? PidPswitchId { get; set; }
        public int? PidDswitchId { get; set; }
        public int CellChangeId { get; set; }

        public virtual PidSwitch PidDswitch { get; set; }
        public virtual PidSwitch PidPswitch { get; set; }
        public virtual ICollection<CellChange> CellChange { get; set; }
    }
}
