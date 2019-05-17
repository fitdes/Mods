using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class PistonType
    {
        public PistonType()
        {
            Piston = new HashSet<Piston>();
        }

        public int PistonTypeId { get; set; }
        public string PistonPartNo { get; set; }
        public int ManufacturerId { get; set; }
        public string PistonTypeDesc { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }
        public virtual ICollection<Piston> Piston { get; set; }
    }
}
