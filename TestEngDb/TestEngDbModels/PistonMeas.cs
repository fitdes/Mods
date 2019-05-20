using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class PistonMeas
    {
        public int PistonMeasId { get; set; }
        public int PistonId { get; set; }
        public decimal CreviceVol { get; set; }
        public decimal ButtGap { get; set; }
        public decimal CylVol { get; set; }
        public decimal RingGap { get; set; }
        public int CylNum { get; set; }
        public DateTime PistonMeasured { get; set; }

        public virtual Piston Piston { get; set; }
    }
}
