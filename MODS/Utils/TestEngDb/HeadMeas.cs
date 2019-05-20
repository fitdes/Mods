using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class HeadMeas
    {
        public int HeadMeasId { get; set; }
        public int HeadId { get; set; }
        public decimal ChamberVol1 { get; set; }
        public decimal? ChamberVol2 { get; set; }
        public decimal? ChamberVol3 { get; set; }
        public decimal? ChamberVol4 { get; set; }
        public decimal? ChamberVol5 { get; set; }
        public decimal? ChamberVol6 { get; set; }
        public decimal? ChamberVol7 { get; set; }
        public decimal? ChamberVol8 { get; set; }
        public decimal? ChamberVol9 { get; set; }
        public decimal? ChamberVol10 { get; set; }
        public decimal? ChamberVol11 { get; set; }
        public decimal? ChamberVol12 { get; set; }
        public DateTime HeadMeasAdded { get; set; }

        public virtual Head Head { get; set; }
    }
}
