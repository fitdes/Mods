using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class Turbo
    {
        public Turbo()
        {
            TurbConfigTurbId1Navigation = new HashSet<TurbConfig>();
            TurbConfigTurbId2Navigation = new HashSet<TurbConfig>();
            TurbConfigTurbId3Navigation = new HashSet<TurbConfig>();
            TurbConfigTurbId4Navigation = new HashSet<TurbConfig>();
        }

        public int TurbId { get; set; }
        public string TurbSn { get; set; }
        public byte[] CompMap { get; set; }
        public DateTime TurbAdded { get; set; }
        public int? TurbTypeId { get; set; }

        public virtual TurbType TurbType { get; set; }
        public virtual ICollection<TurbConfig> TurbConfigTurbId1Navigation { get; set; }
        public virtual ICollection<TurbConfig> TurbConfigTurbId2Navigation { get; set; }
        public virtual ICollection<TurbConfig> TurbConfigTurbId3Navigation { get; set; }
        public virtual ICollection<TurbConfig> TurbConfigTurbId4Navigation { get; set; }
    }
}
