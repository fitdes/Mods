using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Cam
    {
        public Cam()
        {
            CamConfigCamId1Navigation = new HashSet<CamConfig>();
            CamConfigCamId2Navigation = new HashSet<CamConfig>();
            CamConfigCamId3Navigation = new HashSet<CamConfig>();
            CamConfigCamId4Navigation = new HashSet<CamConfig>();
        }

        public int CamId { get; set; }
        public string CamSn { get; set; }
        public int CamTypeId { get; set; }
        public DateTime CamAdded { get; set; }

        public virtual CamType CamType { get; set; }
        public virtual ICollection<CamConfig> CamConfigCamId1Navigation { get; set; }
        public virtual ICollection<CamConfig> CamConfigCamId2Navigation { get; set; }
        public virtual ICollection<CamConfig> CamConfigCamId3Navigation { get; set; }
        public virtual ICollection<CamConfig> CamConfigCamId4Navigation { get; set; }
    }
}
