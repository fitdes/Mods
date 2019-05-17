using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class Manufacturer
    {
        public Manufacturer()
        {
            HeadType = new HashSet<HeadType>();
            InjType = new HashSet<InjType>();
            PistonType = new HashSet<PistonType>();
            TurbType = new HashSet<TurbType>();
        }

        public int ManufacturerId { get; set; }
        public string Manufacturer1 { get; set; }

        public virtual ICollection<HeadType> HeadType { get; set; }
        public virtual ICollection<InjType> InjType { get; set; }
        public virtual ICollection<PistonType> PistonType { get; set; }
        public virtual ICollection<TurbType> TurbType { get; set; }
    }
}
