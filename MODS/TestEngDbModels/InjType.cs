using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class InjType
    {
        public InjType()
        {
            Inj = new HashSet<Inj>();
        }

        public int InjTypeId { get; set; }
        public string InjType1 { get; set; }
        public int? ManufacturerId { get; set; }
        public string InjPartNo { get; set; }
        public int? NozzelCnt { get; set; }
        public decimal? QStatRefPress { get; set; }
        public decimal? MaxPress { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }
        public virtual ICollection<Inj> Inj { get; set; }
    }
}
