using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class Piston
    {
        public Piston()
        {
            PistonConfigPistonId10Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId11Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId12Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId1Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId2Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId3Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId4Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId5Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId6Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId7Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId8Navigation = new HashSet<PistonConfig>();
            PistonConfigPistonId9Navigation = new HashSet<PistonConfig>();
            PistonMeas = new HashSet<PistonMeas>();
        }

        public int PistonId { get; set; }
        public string PistonSn { get; set; }
        public DateTime PistonAdded { get; set; }
        public int? PistonTypeId { get; set; }

        public virtual PistonType PistonType { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId10Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId11Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId12Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId1Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId2Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId3Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId4Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId5Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId6Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId7Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId8Navigation { get; set; }
        public virtual ICollection<PistonConfig> PistonConfigPistonId9Navigation { get; set; }
        public virtual ICollection<PistonMeas> PistonMeas { get; set; }
    }
}
