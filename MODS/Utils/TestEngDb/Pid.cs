using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Pid
    {
        public Pid()
        {
            CellChangelog = new HashSet<CellChangelog>();
        }

        public int PidId { get; set; }
        public decimal? Proportional { get; set; }
        public decimal? Integral { get; set; }
        public decimal? Derivative { get; set; }

        public virtual ICollection<CellChangelog> CellChangelog { get; set; }
    }
}
