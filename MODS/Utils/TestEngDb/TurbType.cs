using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class TurbType
    {
        public TurbType()
        {
            Turbo = new HashSet<Turbo>();
        }

        public int TurbTypeId { get; set; }
        public int? ManufacturerId { get; set; }
        public string ManufacturerPn { get; set; }
        public string CustomerPn { get; set; }
        public int? BoostingTypeId { get; set; }

        public virtual BoostingType BoostingType { get; set; }
        public virtual Manufacturer Manufacturer { get; set; }
        public virtual ICollection<Turbo> Turbo { get; set; }
    }
}
