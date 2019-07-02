using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class OilType
    {
        public OilType()
        {
            Oil = new HashSet<Oil>();
        }

        public int OilTypeId { get; set; }
        public string OilManufacturer { get; set; }
        public string OilRange { get; set; }
        public string OilGrade { get; set; }
        public byte[] DataSheet { get; set; }
        public string DataSheetName { get; set; }

        public virtual ICollection<Oil> Oil { get; set; }
    }
}
