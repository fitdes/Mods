using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class EngType
    {
        public EngType()
        {
            Eng = new HashSet<Eng>();
        }

        public int EngTypeId { get; set; }
        public string EngType1 { get; set; }

        public virtual ICollection<Eng> Eng { get; set; }
    }
}
