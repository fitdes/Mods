using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class OilSampleElements
    {
        public OilSampleElements()
        {
            OilSample = new HashSet<OilSample>();
        }

        public int ElementsId { get; set; }
        public string ElementsName { get; set; }

        public virtual ICollection<OilSample> OilSample { get; set; }
    }
}
