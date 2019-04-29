using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class Inj
    {
        public Inj()
        {
            InjConfigInjId10Navigation = new HashSet<InjConfig>();
            InjConfigInjId11Navigation = new HashSet<InjConfig>();
            InjConfigInjId12Navigation = new HashSet<InjConfig>();
            InjConfigInjId1Navigation = new HashSet<InjConfig>();
            InjConfigInjId2Navigation = new HashSet<InjConfig>();
            InjConfigInjId3Navigation = new HashSet<InjConfig>();
            InjConfigInjId4Navigation = new HashSet<InjConfig>();
            InjConfigInjId5Navigation = new HashSet<InjConfig>();
            InjConfigInjId6Navigation = new HashSet<InjConfig>();
            InjConfigInjId7Navigation = new HashSet<InjConfig>();
            InjConfigInjId8Navigation = new HashSet<InjConfig>();
            InjConfigInjId9Navigation = new HashSet<InjConfig>();
        }

        public int InjId { get; set; }
        public string InjSn { get; set; }
        public int InjTypeId { get; set; }
        public DateTime InjAdded { get; set; }

        public virtual InjType InjType { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId10Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId11Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId12Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId1Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId2Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId3Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId4Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId5Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId6Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId7Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId8Navigation { get; set; }
        public virtual ICollection<InjConfig> InjConfigInjId9Navigation { get; set; }
    }
}
