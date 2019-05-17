using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class BoostingType
    {
        public BoostingType()
        {
            TurbType = new HashSet<TurbType>();
        }

        public int BoostingTypeId { get; set; }
        public string BoostingType1 { get; set; }

        public virtual ICollection<TurbType> TurbType { get; set; }
    }
}
