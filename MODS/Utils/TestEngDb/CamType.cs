using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class CamType
    {
        public CamType()
        {
            Cam = new HashSet<Cam>();
        }

        public int CamTypeId { get; set; }
        public decimal? CamDuration { get; set; }
        public decimal? CamMaxLift { get; set; }
        public byte[] CamProfile { get; set; }
        public string CamProfileName { get; set; }
        public string CamType1 { get; set; }
        public string CamPartNo { get; set; }
        public string CamTypeDesc { get; set; }

        public virtual ICollection<Cam> Cam { get; set; }
    }
}
