using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class OilSample
    {
        public int OilSampleId { get; set; }
        public int OilMeasId { get; set; }
        public int ElementsId { get; set; }
        public decimal OilsampleValue { get; set; }

        public virtual OilSampleElements Elements { get; set; }
        public virtual OilMeas OilMeas { get; set; }
    }
}
