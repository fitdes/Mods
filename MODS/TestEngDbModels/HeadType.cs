using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class HeadType
    {
        public HeadType()
        {
            Head = new HashSet<Head>();
        }

        public int HeadTypeId { get; set; }
        public string HeadPartNo { get; set; }
        public int ManufacturerId { get; set; }
        public string HeadTypeDesc { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }
        public virtual ICollection<Head> Head { get; set; }
    }
}
